// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Formatting;
using Microsoft.CodeAnalysis.Simplification;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Maple.Results.Analyzers.CodeFixes;

/// <summary>
///     Turns a call of a synchronous method into an awaited call of its asynchronous form: <c>result.Then(…)</c> becomes
///     <c>await result.ThenAsync(…)</c>, in parentheses where the call is part of a larger expression, and the function that contains the
///     call becomes <see langword="async" /> when it is not yet.
/// </summary>
/// <remarks>
///     <para>
///         It follows the code fixes of Microsoft for the same change (VSTHRD103 of the threading analyzers, and the asynchronous assertions
///         of MSTest): the name is replaced and the call is awaited in one step; a method, a local function or an anonymous function that
///         returns a task and is not asynchronous gets the <see langword="async" /> modifier, and its <see langword="return" /> statements
///         await the task that they returned.
///     </para>
///     <para>
///         The call is not awaited, and only renamed by the caller, where an <see langword="await" /> is not possible or would change the
///         signature of the containing member: after a null-conditional access, inside a <see langword="lock" />, <see langword="unsafe" />
///         or <see langword="fixed" /> statement, a query or a catch filter, in an expression tree, and in a member that does not return a
///         task.
///     </para>
/// </remarks>
internal sealed class AwaitedCall
{
    #region fields

    private readonly SyntaxNode? _function;
    private readonly bool _functionReturnsValue;
    private readonly InvocationExpressionSyntax _invocation;

    #endregion

    #region constructors

    private AwaitedCall(InvocationExpressionSyntax invocation, SyntaxNode? function, bool functionReturnsValue)
    {
        _invocation = invocation;
        _function = function;
        _functionReturnsValue = functionReturnsValue;
    }

    #endregion

    /// <summary>
    ///     Returns the <paramref name="root" /> with the call renamed to <paramref name="newName" /> and awaited.
    /// </summary>
    public SyntaxNode Apply(SyntaxNode root, string newName)
    {
        var nodes = _function is null
            ? new SyntaxNode[] { _invocation }
            : new[] { _invocation, _function };

        // The call is inside the function, so it is replaced first, and the function is rewritten with the awaited call in it.
        return root.ReplaceNodes(
            nodes,
            (original, rewritten) => original == _invocation
                ? Await((InvocationExpressionSyntax)rewritten, newName)
                : MakeAsync(rewritten, _functionReturnsValue));
    }

    /// <summary>
    ///     Returns how to await the call that the <paramref name="name" /> names, or <see langword="null" /> if it cannot be awaited where it
    ///     is.
    /// </summary>
    public static AwaitedCall? TryCreate(SimpleNameSyntax name, SemanticModel model, CancellationToken cancellationToken)
    {
        // result.Then(…) or Then(…); after a null-conditional access (result?.Then(…)) the task could be null.
        ExpressionSyntax callee = name.Parent is MemberAccessExpressionSyntax access
            && access.Name == name
                ? access
                : name;

        if (callee.Parent is not InvocationExpressionSyntax invocation
            || invocation.Expression != callee)
        {
            return null;
        }

        // The first thing around the call that decides whether an await is possible (AwaitContext, shared with MR0006).
        var container = AwaitContext.Container(invocation);

        switch (container)
        {
            // A lambda converted to an expression tree cannot be async (CS1989), so the call is only renamed there.
            case AnonymousFunctionExpressionSyntax lambda when model.GetTypeInfo(lambda, cancellationToken).ConvertedType is { TypeKind: TypeKind.Delegate }:
                var isAsyncLambda = lambda.AsyncKeyword.IsKind(SyntaxKind.AsyncKeyword);
                var lambdaSymbol = model.GetSymbolInfo(lambda, cancellationToken).Symbol as IMethodSymbol;

                return Create(invocation, lambda, isAsyncLambda, lambdaSymbol, model, cancellationToken);

            case LocalFunctionStatementSyntax localFunction:
                var isAsyncLocalFunction = localFunction.Modifiers.Any(SyntaxKind.AsyncKeyword);
                var localFunctionSymbol = model.GetDeclaredSymbol(localFunction, cancellationToken);

                return Create(invocation, localFunction, isAsyncLocalFunction, localFunctionSymbol, model, cancellationToken);

            case MethodDeclarationSyntax method:
                var isAsyncMethod = method.Modifiers.Any(SyntaxKind.AsyncKeyword);
                var methodSymbol = model.GetDeclaredSymbol(method, cancellationToken);

                return Create(invocation, method, isAsyncMethod, methodSymbol, model, cancellationToken);

            // Top-level statements can await.
            case GlobalStatementSyntax:
                return new AwaitedCall(invocation, function: null, functionReturnsValue: false);

            // A lock, unsafe or fixed statement, a query, a catch filter; a lambda converted to an expression tree; a constructor, an
            // accessor, an operator, an initializer.
            default:
                return null;
        }
    }

    #region helper methods

    private static AwaitedCall? Create(InvocationExpressionSyntax invocation, SyntaxNode function, bool isAsync, IMethodSymbol? symbol,
        SemanticModel model, CancellationToken cancellationToken)
    {
        // An await is not allowed in an unsafe context: an unsafe member or type, whose functions are unsafe too.
        if (AwaitContext.IsUnsafe(function))
            return null;

        if (isAsync)
            return new AwaitedCall(invocation, function: null, functionReturnsValue: false);

        // Making the function asynchronous keeps its signature only when it returns a task already.
        if (symbol?.ReturnType is not INamedTypeSymbol
            {
                Name: "Task" or "ValueTask",
                ContainingNamespace: { Name: "Tasks", ContainingNamespace: { Name: "Threading", ContainingNamespace.Name: "System" } }
            } taskType)
        {
            return null;
        }

        // An async function takes no ref, out or in parameter, and no parameter of a ref struct (e.g., Span<T>).
        var hasByReferenceParameter = symbol.Parameters.Any(static parameter => parameter.RefKind != RefKind.None
            || parameter.Type.IsRefLikeType);

        if (hasByReferenceParameter
            || !CanAwaitReturnedTasks(function, model, cancellationToken))
        {
            return null;
        }

        return new AwaitedCall(invocation, function, taskType.IsGenericType);
    }

    // Whether every task that the function returns can be awaited: none is returned inside a lock, unsafe or fixed statement, and none is
    // a Task that can be null (null or default, also as an operand), on which an await would throw.
    private static bool CanAwaitReturnedTasks(SyntaxNode function, SemanticModel model, CancellationToken cancellationToken)
    {
        var expressionBody = function switch
        {
            AnonymousFunctionExpressionSyntax lambda => lambda.ExpressionBody,
            LocalFunctionStatementSyntax localFunction => localFunction.ExpressionBody?.Expression,
            _ => ((MethodDeclarationSyntax)function).ExpressionBody?.Expression
        };

        if (expressionBody is not null)
            return !CanBeNullTask(expressionBody, model, cancellationToken);

        var returnStatements = function
            .DescendantNodes(node => node == function
                || !IsFunction(node))
            .OfType<ReturnStatementSyntax>();

        foreach (var statement in returnStatements)
        {
            if (statement.Expression is not { } returned)
                continue;

            var isInsideUnawaitableStatement = statement.Ancestors()
                .TakeWhile(ancestor => ancestor != function)
                .Any(ancestor => ancestor is LockStatementSyntax or UnsafeStatementSyntax or FixedStatementSyntax);

            if (isInsideUnawaitableStatement
                || CanBeNullTask(returned, model, cancellationToken))
            {
                return false;
            }
        }

        return true;
    }

    // Whether the expression is a Task that is null, or has an operand that is one and that it can return.
    private static bool CanBeNullTask(ExpressionSyntax returned, SemanticModel model, CancellationToken cancellationToken)
    {
        return WithoutSuppression(returned) switch
        {
            ParenthesizedExpressionSyntax parenthesized => CanBeNullTask(parenthesized.Expression, model, cancellationToken),
            ConditionalExpressionSyntax conditional => CanBeNullTask(conditional.WhenTrue, model, cancellationToken)
                || CanBeNullTask(conditional.WhenFalse, model, cancellationToken),
            BinaryExpressionSyntax { RawKind: (int)SyntaxKind.CoalesceExpression } coalesce => CanBeNullTask(coalesce.Right, model, cancellationToken),
            SwitchExpressionSyntax switchExpression => switchExpression.Arms.Any(arm => CanBeNullTask(arm.Expression, model, cancellationToken)),
            _ => IsNullTask(returned, model, cancellationToken)
        };
    }

    private static SyntaxToken AsyncKeyword(SyntaxTriviaList leadingTrivia)
    {
        var space = SyntaxFactory.TriviaList(SyntaxFactory.Space);

        return SyntaxFactory.Token(leadingTrivia, SyntaxKind.AsyncKeyword, space);
    }

    private static ExpressionSyntax Await(ExpressionSyntax expression)
    {
        var leadingTrivia = expression.GetLeadingTrivia();
        var trailingTrivia = expression.GetTrailingTrivia();
        var space = SyntaxFactory.TriviaList(SyntaxFactory.Space);
        var keyword = SyntaxFactory.Token(leadingTrivia, SyntaxKind.AwaitKeyword, space);

        // An await binds tighter than the operator of these expressions: without parentheses, it would apply only to the first operand.
        var needsParentheses = expression is AssignmentExpressionSyntax
            or BinaryExpressionSyntax
            or ConditionalExpressionSyntax
            or SwitchExpressionSyntax;

        var expressionWithoutTrivia = expression.WithoutTrivia();
        var operand = needsParentheses
            ? SyntaxFactory.ParenthesizedExpression(expressionWithoutTrivia).WithTrailingTrivia(trailingTrivia)
            : expression.WithoutLeadingTrivia();

        return SyntaxFactory.AwaitExpression(keyword, operand);
    }

    private ExpressionSyntax Await(InvocationExpressionSyntax invocation, string newName)
    {
        var name = invocation.Expression is MemberAccessExpressionSyntax access
            ? access.Name
            : (SimpleNameSyntax)invocation.Expression;

        var newIdentifier = SyntaxFactory.Identifier(newName).WithTriviaFrom(name.Identifier);
        var renamed = invocation.ReplaceToken(name.Identifier, newIdentifier);
        var awaited = Await(renamed);
        var leadingTrivia = awaited.GetLeadingTrivia();
        var awaitedWithoutLeadingTrivia = awaited.WithoutLeadingTrivia();

        // As a statement of its own the await needs no parentheses; elsewhere the simplifier removes those that are not needed.
        return _invocation.Parent is ExpressionStatementSyntax
            ? awaited
            : SyntaxFactory.ParenthesizedExpression(awaitedWithoutLeadingTrivia)
                .WithLeadingTrivia(leadingTrivia)
                .WithAdditionalAnnotations(Simplifier.Annotation);
    }

    private static SyntaxNode MakeAsync(SyntaxNode function, bool returnsValue)
    {
        switch (function)
        {
            case AnonymousFunctionExpressionSyntax lambda:
                var lambdaBody = lambda.Block is null
                    ? (CSharpSyntaxNode)AwaitReturned(lambda.ExpressionBody!, returnsValue)
                    : ReturnRewriter.Rewrite(lambda.Block, returnsValue);

                var lambdaTrivia = lambda.GetLeadingTrivia();
                var lambdaKeyword = AsyncKeyword(lambdaTrivia);

                return lambda
                    .WithoutLeadingTrivia()
                    .WithBody(lambdaBody)
                    .WithAsyncKeyword(lambdaKeyword)
                    .WithAdditionalAnnotations(Formatter.Annotation);

            case LocalFunctionStatementSyntax localFunction:
                var localFunctionBody = localFunction.Body is null
                    ? null
                    : ReturnRewriter.Rewrite(localFunction.Body, returnsValue);

                var localFunctionExpression = AwaitReturned(localFunction.ExpressionBody, returnsValue);
                var localFunctionModifiers = WithAsync(localFunction.Modifiers, localFunction.ReturnType, out var localFunctionReturnType);

                return localFunction
                    .WithBody(localFunctionBody)
                    .WithExpressionBody(localFunctionExpression)
                    .WithReturnType(localFunctionReturnType)
                    .WithModifiers(localFunctionModifiers)
                    .WithAdditionalAnnotations(Formatter.Annotation);

            default:
                var method = (MethodDeclarationSyntax)function;
                var methodBody = method.Body is null
                    ? null
                    : ReturnRewriter.Rewrite(method.Body, returnsValue);

                var methodExpression = AwaitReturned(method.ExpressionBody, returnsValue);
                var methodModifiers = WithAsync(method.Modifiers, method.ReturnType, out var methodReturnType);

                return method
                    .WithBody(methodBody)
                    .WithExpressionBody(methodExpression)
                    .WithReturnType(methodReturnType)
                    .WithModifiers(methodModifiers)
                    .WithAdditionalAnnotations(Formatter.Annotation);
        }
    }

    private static ArrowExpressionClauseSyntax? AwaitReturned(ArrowExpressionClauseSyntax? expressionBody, bool returnsValue)
    {
        if (expressionBody is null)
            return null;

        var awaited = AwaitReturned(expressionBody.Expression, returnsValue);

        return expressionBody.WithExpression(awaited);
    }

    // What an asynchronous function returns in place of the task that the synchronous one returned: the awaited task, or the value itself
    // for Task.FromResult(value) and ValueTask.FromResult(value). A method of another type with that name is awaited.
    private static ExpressionSyntax AwaitReturned(ExpressionSyntax returned, bool returnsValue)
    {
        // The default of a ValueTask<TValue> holds the default of the value, which an async function returns as it is: return default;.
        if (returnsValue
            && IsDefault(returned))
        {
            return SyntaxFactory.LiteralExpression(SyntaxKind.DefaultLiteralExpression).WithTriviaFrom(returned);
        }

        var isFromResult = returnsValue
            && returned is InvocationExpressionSyntax
            {
                Expression: MemberAccessExpressionSyntax { Name.Identifier.ValueText: "FromResult" } method,
                ArgumentList.Arguments.Count: 1
            }
            && IsTaskType(method.Expression);

        return isFromResult
            ? ((InvocationExpressionSyntax)returned).ArgumentList.Arguments[0].Expression.WithTriviaFrom(returned)
            : Await(returned);
    }

    // A task that is complete already, which an async function leaves out instead of awaiting it: Task.CompletedTask, ValueTask.CompletedTask,
    // or the default of a ValueTask. (A default that is a Task is null, and the function is then not made async: see CanBeNullTask.)
    private static bool IsCompletedTask(ExpressionSyntax returned)
    {
        var isCompletedTaskProperty = WithoutSuppression(returned) is MemberAccessExpressionSyntax { Name.Identifier.ValueText: "CompletedTask" } property
            && IsTaskType(property.Expression);

        return isCompletedTaskProperty
            || IsDefault(returned);
    }

    // A default literal or expression (default, default(ValueTask)), also with the null-forgiving operator.
    private static bool IsDefault(ExpressionSyntax returned)
        => WithoutSuppression(returned) is LiteralExpressionSyntax { RawKind: (int)SyntaxKind.DefaultLiteralExpression } or DefaultExpressionSyntax;

    private static bool IsFunction(SyntaxNode node)
        => node is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax;

    // A Task that is null: null, or the default of a reference type, also with the null-forgiving operator.
    private static bool IsNullTask(ExpressionSyntax returned, SemanticModel model, CancellationToken cancellationToken)
    {
        var value = WithoutSuppression(returned);

        return value.IsKind(SyntaxKind.NullLiteralExpression)
            || (IsDefault(value) && model.GetTypeInfo(value, cancellationToken).ConvertedType is { IsReferenceType: true });
    }

    // Task or ValueTask, also with the whole namespace. The nodes are rewritten already, so there is no symbol to ask for; a type that is
    // named in another way (e.g., with an alias) is not recognized, and its task is awaited, which is always right.
    private static bool IsTaskType(ExpressionSyntax expression)
    {
        return expression switch
        {
            IdentifierNameSyntax { Identifier.ValueText: "Task" or "ValueTask" } => true,
            MemberAccessExpressionSyntax { Name.Identifier.ValueText: "Task" or "ValueTask" } qualified
                => qualified.Expression.ToString() is "System.Threading.Tasks" or "global::System.Threading.Tasks",
            _ => false
        };
    }

    private static ExpressionSyntax WithoutSuppression(ExpressionSyntax expression)
        => expression is PostfixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.SuppressNullableWarningExpression } suppressed
            ? suppressed.Operand
            : expression;

    // The async modifier goes after the other modifiers but before partial; without modifiers it takes the place, and the leading trivia,
    // of the return type.
    private static SyntaxTokenList WithAsync(SyntaxTokenList modifiers, TypeSyntax returnType, out TypeSyntax newReturnType)
    {
        newReturnType = returnType;

        if (modifiers.Count == 0)
        {
            newReturnType = returnType.WithoutLeadingTrivia();
            var leadingTrivia = returnType.GetLeadingTrivia();
            var firstKeyword = AsyncKeyword(leadingTrivia);

            return modifiers.Add(firstKeyword);
        }

        var index = modifiers.IndexOf(SyntaxKind.PartialKeyword);
        var keyword = AsyncKeyword(SyntaxTriviaList.Empty);

        return index < 0
            ? modifiers.Add(keyword)
            : modifiers.Insert(index, keyword);
    }

    #endregion

    #region nested types

    /// <summary>
    ///     Rewrites the <see langword="return" /> statements of a function that returned a task and becomes asynchronous: with a value,
    ///     <c>return task;</c> becomes <c>return await task;</c>; without one it becomes <c>await task; return;</c>, and the
    ///     <see langword="return" /> is left out at the end of the function. Nested functions are not touched.
    /// </summary>
    private sealed class ReturnRewriter : CSharpSyntaxRewriter
    {
        #region fields

        private readonly BlockSyntax _body;
        private readonly bool _returnsValue;

        #endregion

        #region constructors

        private ReturnRewriter(BlockSyntax body, bool returnsValue)
        {
            _body = body;
            _returnsValue = returnsValue;
        }

        #endregion

        public static BlockSyntax Rewrite(BlockSyntax body, bool returnsValue)
            => (BlockSyntax)new ReturnRewriter(body, returnsValue).Visit(body);

        public override SyntaxNode VisitAnonymousMethodExpression(AnonymousMethodExpressionSyntax node)
            => node;

        public override SyntaxNode? VisitBlock(BlockSyntax node)
        {
            if (_returnsValue)
                return base.VisitBlock(node);

            var statements = new List<StatementSyntax>(node.Statements.Count + 1);

            for (var index = 0; index < node.Statements.Count; index++)
            {
                var statement = node.Statements[index];

                if (statement is ReturnStatementSyntax { Expression: { } returned } returnStatement)
                {
                    var isLastOfTheFunction = node == _body
                        && index == node.Statements.Count - 1;

                    // A completed task is left out: at the end of the function nothing is left, unless a comment is kept with "return;".
                    if (!IsCompletedTask(returned))
                    {
                        var awaitStatements = AwaitThenReturn(returnStatement, returned, isLastOfTheFunction);
                        statements.AddRange(awaitStatements);
                    }
                    else if (!isLastOfTheFunction
                             || HasComment(returnStatement))
                    {
                        var emptyReturn = WithoutExpression(returnStatement);
                        statements.Add(emptyReturn);
                    }
                }
                else
                {
                    var rewritten = (StatementSyntax)Visit(statement);
                    statements.Add(rewritten);
                }
            }

            var newStatements = SyntaxFactory.List(statements);

            return node.WithStatements(newStatements);
        }

        public override SyntaxNode VisitLocalFunctionStatement(LocalFunctionStatementSyntax node)
            => node;

        public override SyntaxNode VisitParenthesizedLambdaExpression(ParenthesizedLambdaExpressionSyntax node)
            => node;

        public override SyntaxNode VisitReturnStatement(ReturnStatementSyntax node)
        {
            if (node.Expression is null)
                return node;

            if (_returnsValue)
            {
                var awaitedValue = AwaitReturned(node.Expression, returnsValue: true);

                return node.WithExpression(awaitedValue);
            }

            if (IsCompletedTask(node.Expression))
                return WithoutExpression(node);

            // A return that is not a statement of a block (e.g., the statement of an if) becomes a block of its own, on one line:
            // "{ await task; return; }".
            var space = SyntaxFactory.TriviaList(SyntaxFactory.Space);
            var leadingTrivia = node.GetLeadingTrivia();
            var trailingTrivia = node.GetTrailingTrivia();
            var awaitStatement = AwaitStatement(node.Expression, space);
            var returnStatement = EmptyReturnStatement(space);
            var statements = SyntaxFactory.List<StatementSyntax>([awaitStatement, returnStatement]);
            var openBrace = SyntaxFactory.Token(leadingTrivia, SyntaxKind.OpenBraceToken, space);
            var closeBrace = SyntaxFactory.Token(SyntaxTriviaList.Empty, SyntaxKind.CloseBraceToken, trailingTrivia);

            return SyntaxFactory.Block(openBrace, statements, closeBrace);
        }

        public override SyntaxNode VisitSimpleLambdaExpression(SimpleLambdaExpressionSyntax node)
            => node;

        #region helper methods

        // "await task;" for the task that the function returned.
        private static ExpressionStatementSyntax AwaitStatement(ExpressionSyntax returned, SyntaxTriviaList trailingTrivia)
        {
            var task = returned.WithoutLeadingTrivia();
            var awaited = Await(task);
            var semicolon = Semicolon(trailingTrivia);

            return SyntaxFactory.ExpressionStatement(awaited, semicolon);
        }

        // "return task;" as two statements, each on a line of its own with the indentation and the line end of the original; the
        // "return;" is left out at the end of the function. The tokens get their trivia explicitly, so that the formatter has nothing
        // to decide.
        private static IEnumerable<StatementSyntax> AwaitThenReturn(ReturnStatementSyntax statement, ExpressionSyntax returned, bool isLastOfTheFunction)
        {
            var leading = statement.GetLeadingTrivia();
            var lineEnd = statement.GetTrailingTrivia();
            var awaitStatement = AwaitStatement(returned, lineEnd);

            yield return awaitStatement.WithLeadingTrivia(leading);

            if (!isLastOfTheFunction)
            {
                // The indentation is what follows the last line break before the statement.
                var lastLineBreak = -1;

                for (var index = 0; index < leading.Count; index++)
                {
                    if (leading[index].IsKind(SyntaxKind.EndOfLineTrivia))
                        lastLineBreak = index;
                }

                var indentationTrivia = leading.Skip(lastLineBreak + 1);
                var indentation = SyntaxFactory.TriviaList(indentationTrivia);
                var returnStatement = EmptyReturnStatement(lineEnd);

                yield return returnStatement.WithLeadingTrivia(indentation);
            }
        }

        // "return;"
        private static ReturnStatementSyntax EmptyReturnStatement(SyntaxTriviaList trailingTrivia)
        {
            var keyword = SyntaxFactory.Token(SyntaxTriviaList.Empty, SyntaxKind.ReturnKeyword, SyntaxTriviaList.Empty);
            var semicolon = Semicolon(trailingTrivia);

            return SyntaxFactory.ReturnStatement(keyword, expression: null, semicolon);
        }

        private static bool HasComment(StatementSyntax statement)
            => statement.GetLeadingTrivia()
                .Any(static trivia => trivia.IsKind(SyntaxKind.SingleLineCommentTrivia)
                    || trivia.IsKind(SyntaxKind.MultiLineCommentTrivia));

        private static SyntaxToken Semicolon(SyntaxTriviaList trailingTrivia)
            => SyntaxFactory.Token(SyntaxTriviaList.Empty, SyntaxKind.SemicolonToken, trailingTrivia);

        // "return task;" as "return;", with the trivia of the statement.
        private static ReturnStatementSyntax WithoutExpression(ReturnStatementSyntax statement)
        {
            var keyword = statement.ReturnKeyword.WithTrailingTrivia();

            return statement
                .WithReturnKeyword(keyword)
                .WithExpression(null);
        }

        #endregion
    }

    #endregion
}
