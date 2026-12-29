// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Results.Analyzers.CodeFixes.Tests.Unit.TestingInfrastructure.Helpers;
using System;
using System.Threading.Tasks;

namespace Maple.Results.Analyzers.CodeFixes.Tests.Unit.RenameMethodCodeFixProviderTests;

/// <summary>
///     Tests of the <see cref="RenameMethodCodeFixProvider" /> for a call that becomes asynchronous: the fix awaits the renamed call,
///     makes the containing function <see langword="async" /> when it returns a task and is not asynchronous yet, and only renames the
///     call where it cannot be awaited.
/// </summary>
public sealed class RenameMethodCodeFixProviderAwaitUnitTests
{
    #region consts

    private const string Start = "    static async Task M() { await Task.Yield(); ";

    #endregion

    [Theory]
    [InlineData(
        Start + "var r = ok.{|MR0001:Then|}(x => GetIntAsync()); }",
        Start + "var r = await ok.ThenAsync(x => GetIntAsync()); }")]
    [InlineData(
        Start + "var s = ok.{|MR0001:Then|}(x => GetIntAsync()).IsSuccess; }",
        Start + "var s = (await ok.ThenAsync(x => GetIntAsync())).IsSuccess; }")]
    [InlineData(
        Start + "Console.WriteLine(ok.{|MR0001:Then|}(x => GetIntAsync())); }",
        Start + "Console.WriteLine(await ok.ThenAsync(x => GetIntAsync())); }")]
    [InlineData(
        Start + "var r = Result.{|MR0001:Try|}(() => GetIntAsync(), e => err); }",
        Start + "var r = await Result.TryAsync(() => GetIntAsync(), e => err); }")]
    public async Task RegisterCodeFixes_TaskInferredAsValueInAnAsyncMethod_AwaitsTheAsyncForm(string members, string fixedMembers)
    {
        // Act & Assert
        await CodeFixVerifier<InferredResultValueAnalyzer, RenameMethodCodeFixProvider>.VerifyMembersAsync(members, fixedMembers);
    }

    [Theory]
    [InlineData(
        Start + "ok.IfSuccess(x => {|MR0002:SaveAsync()|}); }",
        Start + "await ok.IfSuccessAsync(x => SaveAsync()); }")]
    [InlineData(
        Start + "var r = ok.IfError(e => {|MR0002:LogAsync(e)|}); }",
        Start + "var r = await ok.IfErrorAsync(e => LogAsync(e)); }")]
    [InlineData(
        Start + "var r = ok.IfError({|MR0002:async e => await LogAsync(e)|}); }",
        Start + "var r = await ok.IfErrorAsync(async e => await LogAsync(e)); }")]
    public async Task RegisterCodeFixes_TaskPassedAsAnActionInAnAsyncMethod_AwaitsTheAsyncForm(string members, string fixedMembers)
    {
        // Act & Assert
        await CodeFixVerifier<UnawaitedTaskAnalyzer, RenameMethodCodeFixProvider>.VerifyMembersAsync(members, fixedMembers);
    }

    [Theory]
    [InlineData(
        "    static Func<Task> f = async () => { await Task.Yield(); ok.IfSuccess(x => {|MR0002:SaveAsync()|}); };",
        "    static Func<Task> f = async () => { await Task.Yield(); await ok.IfSuccessAsync(x => SaveAsync()); };")]
    [InlineData(
        "    static void M() { async Task Local() { await Task.Yield(); ok.IfSuccess(x => {|MR0002:SaveAsync()|}); } _ = Local(); }",
        "    static void M() { async Task Local() { await Task.Yield(); await ok.IfSuccessAsync(x => SaveAsync()); } _ = Local(); }")]
    public async Task RegisterCodeFixes_CallInAnAsyncLambdaOrLocalFunction_AwaitsTheAsyncForm(string members, string fixedMembers)
    {
        // Act & Assert
        await CodeFixVerifier<UnawaitedTaskAnalyzer, RenameMethodCodeFixProvider>.VerifyMembersAsync(members, fixedMembers);
    }

    [Theory]
    [InlineData(
        Start + "ok.IfSuccess(x => {|MR0002:SaveAsync()|}); ok.IfSuccess(x => {|MR0002:GetIntAsync()|}); }",
        Start + "await ok.IfSuccessAsync(x => SaveAsync()); await ok.IfSuccessAsync(x => GetIntAsync()); }")]
    public async Task RegisterCodeFixes_SeveralCallsInAnAsyncMethod_AwaitsAll(string members, string fixedMembers)
    {
        // Act & Assert
        await CodeFixVerifier<UnawaitedTaskAnalyzer, RenameMethodCodeFixProvider>.VerifyMembersAsync(members, fixedMembers);
    }

    [Theory]
    [InlineData(
        "var ok = Result.FromValue(1);\nok.IfSuccess(x => {|MR0002:Task.Delay(1)|});",
        "var ok = Result.FromValue(1);\nawait ok.IfSuccessAsync(x => Task.Delay(1));")]
    public async Task RegisterCodeFixes_CallInTopLevelStatements_AwaitsTheAsyncForm(string statements, string fixedStatements)
    {
        // Act & Assert
        await CodeFixVerifier<UnawaitedTaskAnalyzer, RenameMethodCodeFixProvider>.VerifyProgramAsync(statements, fixedStatements);
    }

    [Theory]
    [InlineData(
        "    static Task M()\n    {\n        ok.IfSuccess(x => {|MR0002:SaveAsync()|});\n        return SaveAsync();\n    }",
        "    static async Task M()\n    {\n        await ok.IfSuccessAsync(x => SaveAsync());\n        await SaveAsync();\n    }")]
    [InlineData(
        "    static Task<int> M()\n    {\n        ok.IfSuccess(x => {|MR0002:SaveAsync()|});\n        return GetIntAsync();\n    }",
        "    static async Task<int> M()\n    {\n        await ok.IfSuccessAsync(x => SaveAsync());\n        return await GetIntAsync();\n    }")]
    [InlineData(
        "    static Task<int> M()\n    {\n        ok.IfSuccess(x => {|MR0002:SaveAsync()|});\n        return Task.FromResult(5);\n    }",
        "    static async Task<int> M()\n    {\n        await ok.IfSuccessAsync(x => SaveAsync());\n        return 5;\n    }")]
    [InlineData(
        "    static ValueTask M()\n    {\n        ok.IfSuccess(x => {|MR0002:SaveAsync()|});\n        return new ValueTask(SaveAsync());\n    }",
        "    static async ValueTask M()\n    {\n        await ok.IfSuccessAsync(x => SaveAsync());\n"
        + "        await new ValueTask(SaveAsync());\n    }")]
    [InlineData(
        "    static Task<Result<int>> M() => Task.FromResult(ok.IfSuccess(x => {|MR0002:SaveAsync()|}));",
        "    static async Task<Result<int>> M() => await ok.IfSuccessAsync(x => SaveAsync());")]
    public async Task RegisterCodeFixes_CallInAMethodThatReturnsATask_MakesTheMethodAsyncAndAwaitsWhatItReturned(
        string members,
        string fixedMembers)
    {
        // Act & Assert
        await CodeFixVerifier<UnawaitedTaskAnalyzer, RenameMethodCodeFixProvider>.VerifyMembersAsync(members, fixedMembers);
    }

    [Theory]
    [InlineData("Task<int>", "Task.FromResult(5)")]
    [InlineData("Task<int>", "Task.FromResult<int>(5)")]
    [InlineData("Task<int>", "System.Threading.Tasks.Task.FromResult(5)")]
    [InlineData("Task<int>", "global::System.Threading.Tasks.Task.FromResult(5)")]
    [InlineData("ValueTask<int>", "ValueTask.FromResult(5)")]
    [InlineData("ValueTask<int>", "System.Threading.Tasks.ValueTask.FromResult(5)")]
    public async Task RegisterCodeFixes_TaskFromAValueReturnedByTheFunction_ReturnsTheValue(string returnType, string returned)
    {
        // Arrange
        var members = $"    static {returnType} M()\n    {{\n        ok.IfSuccess(x => {{|MR0002:SaveAsync()|}});\n        return {returned};\n    }}";
        var fixedMembers = $"    static async {returnType} M()\n    {{\n        await ok.IfSuccessAsync(x => SaveAsync());\n        return 5;\n    }}";

        // Act & Assert
        await CodeFixVerifier<UnawaitedTaskAnalyzer, RenameMethodCodeFixProvider>.VerifyMembersAsync(members, fixedMembers);
    }

    // Only the name of the method is the one of Task and ValueTask: its argument is not what the task holds.
    [Theory]
    [InlineData("Cache.FromResult(5)")]
    [InlineData("Snippet.Cache.FromResult(5)")]
    [InlineData("Jobs.Task.FromResult(5)")]
    [InlineData("new Store().FromResult(5)")]
    public async Task RegisterCodeFixes_MethodNamedFromResultOfAnotherType_AwaitsItsTask(string returned)
    {
        // Arrange
        const string Types = "    static class Cache { public static Task<int> FromResult(int key) => GetIntAsync(); }\n"
            + "    static class Jobs { public static class Task { public static Task<int> FromResult(int key) => GetIntAsync(); } }\n"
            + "    class Store { public Task<int> FromResult(int key) => GetIntAsync(); }\n";

        var members = $"    static Task<int> M()\n    {{\n        ok.IfSuccess(x => {{|MR0002:SaveAsync()|}});\n        return {returned};\n    }}";
        var fixedMembers = $"    static async Task<int> M()\n    {{\n        await ok.IfSuccessAsync(x => SaveAsync());\n"
            + $"        return await {returned};\n    }}";

        // Act & Assert
        await CodeFixVerifier<UnawaitedTaskAnalyzer, RenameMethodCodeFixProvider>.VerifyMembersAsync(Types + members, Types + fixedMembers);
    }

    [Theory]
    [InlineData("Task", "System.Threading.Tasks.Task.CompletedTask")]
    [InlineData("Task", "global::System.Threading.Tasks.Task.CompletedTask")]
    [InlineData("ValueTask", "System.Threading.Tasks.ValueTask.CompletedTask")]
    public async Task RegisterCodeFixes_CompletedTaskWithAQualifiedName_LeavesItOut(string returnType, string returned)
    {
        // Arrange
        var members = $"    static {returnType} M()\n    {{\n        ok.IfSuccess(x => {{|MR0002:SaveAsync()|}});\n        return {returned};\n    }}";
        var fixedMembers = $"    static async {returnType} M()\n    {{\n        await ok.IfSuccessAsync(x => SaveAsync());\n    }}";

        // Act & Assert
        await CodeFixVerifier<UnawaitedTaskAnalyzer, RenameMethodCodeFixProvider>.VerifyMembersAsync(members, fixedMembers);
    }

    // An await binds tighter than these expressions, so without parentheses it would apply only to their first operand.
    [Theory]
    [InlineData("isEarly ? SaveAsync() : Task.CompletedTask")]
    [InlineData("task ?? SaveAsync()")]
    [InlineData("isEarly switch { true => SaveAsync(), _ => Task.CompletedTask }")]
    [InlineData("task = SaveAsync()")]
    [InlineData("value as Task")]
    [InlineData("isEarly\n            ? SaveAsync() // the usual case\n            : Task.CompletedTask")]
    public async Task RegisterCodeFixes_ReturnedTaskOfAnExpressionWithOperands_AwaitsTheWholeExpression(string returned)
    {
        // Arrange
        const string Parameters = "bool isEarly, Task? task, object value";
        var members = $"    static Task M({Parameters})\n    {{\n        ok.IfSuccess(x => {{|MR0002:SaveAsync()|}});\n        return {returned};\n    }}";
        var fixedMembers = $"    static async Task M({Parameters})\n    {{\n        await ok.IfSuccessAsync(x => SaveAsync());\n"
            + $"        await ({returned});\n    }}";

        // Act & Assert
        await CodeFixVerifier<UnawaitedTaskAnalyzer, RenameMethodCodeFixProvider>.VerifyMembersAsync(members, fixedMembers);
    }

    [Theory]
    [InlineData("isEarly ? GetIntAsync() : Task.FromResult(1)")]
    [InlineData("task ?? GetIntAsync()")]
    [InlineData("isEarly switch { true => GetIntAsync(), _ => Task.FromResult(1) }")]
    [InlineData("task = GetIntAsync()")]
    [InlineData("value as Task<int>")]
    public async Task RegisterCodeFixes_ReturnedTaskWithAValueOfAnExpressionWithOperands_AwaitsTheWholeExpression(string returned)
    {
        // Arrange
        const string Parameters = "bool isEarly, Task<int>? task, object value";
        var members = $"    static Task<int> M({Parameters})\n    {{\n        ok.IfSuccess(x => {{|MR0002:SaveAsync()|}});\n        return {returned};\n    }}";
        var fixedMembers = $"    static async Task<int> M({Parameters})\n    {{\n        await ok.IfSuccessAsync(x => SaveAsync());\n"
            + $"        return await ({returned});\n    }}";

        // Act & Assert
        await CodeFixVerifier<UnawaitedTaskAnalyzer, RenameMethodCodeFixProvider>.VerifyMembersAsync(members, fixedMembers);
    }

    [Theory]
    [InlineData(
        "    static Task M(bool isEarly) => isEarly ? SaveAsync() : Run(ok.IfSuccess(x => {|MR0002:SaveAsync()|}));",
        "    static async Task M(bool isEarly) => await (isEarly ? SaveAsync() : Run(await ok.IfSuccessAsync(x => SaveAsync())));")]
    [InlineData(
        "    static Func<bool, Task> f = isEarly => isEarly ? SaveAsync() : Run(ok.IfSuccess(x => {|MR0002:SaveAsync()|}));",
        "    static Func<bool, Task> f = async isEarly => await (isEarly ? SaveAsync() : Run(await ok.IfSuccessAsync(x => SaveAsync())));")]
    public async Task RegisterCodeFixes_ExpressionBodyWithOperands_AwaitsTheWholeExpression(string members, string fixedMembers)
    {
        // Arrange
        const string Run = "    static Task Run(object value) => Task.CompletedTask;\n";

        // Act & Assert
        await CodeFixVerifier<UnawaitedTaskAnalyzer, RenameMethodCodeFixProvider>.VerifyMembersAsync(Run + members, Run + fixedMembers);
    }

    // An await of a Task that is null throws, so the function is not made async.
    [Theory]
    [InlineData("isEarly ? SaveAsync() : null")]
    [InlineData("isEarly ? null : SaveAsync()")]
    [InlineData("(isEarly ? SaveAsync() : null)")]
    [InlineData("isEarly ? SaveAsync() : default")]
    [InlineData("isEarly ? SaveAsync() : isEarly ? SaveAsync() : null")]
    [InlineData("isEarly switch { true => SaveAsync(), _ => null }")]
    [InlineData("task ?? null")]
    public async Task RegisterCodeFixes_ReturnedExpressionThatCanBeANullTask_OnlyRenamesTheCall(string returned)
    {
        // Arrange
        const string MethodStart = "#nullable disable\n    static Task M(bool isEarly, Task task)\n    {\n        ";
        var end = $"\n        return {returned};\n    }}";

        // Act & Assert
        await CodeFixVerifier<UnawaitedTaskAnalyzer, RenameMethodCodeFixProvider>.VerifyMembersAsync(
            MethodStart + "ok.IfSuccess(x => {|MR0002:SaveAsync()|});" + end,
            MethodStart + "ok.IfSuccessAsync(x => SaveAsync());" + end);
    }

    [Theory]
    [InlineData(
        "    static Task M(bool isEarly) => isEarly ? null : Run(ok.IfSuccess(x => {|MR0002:SaveAsync()|}));",
        "    static Task M(bool isEarly) => isEarly ? null : Run(ok.IfSuccessAsync(x => SaveAsync()));")]
    [InlineData(
        "    static Func<bool, Task> f = isEarly => isEarly ? null : Run(ok.IfSuccess(x => {|MR0002:SaveAsync()|}));",
        "    static Func<bool, Task> f = isEarly => isEarly ? null : Run(ok.IfSuccessAsync(x => SaveAsync()));")]
    [InlineData(
        "    static void M() { Task Local(bool isEarly) => isEarly ? null : Run(ok.IfSuccess(x => {|MR0002:SaveAsync()|})); _ = Local(true); }",
        "    static void M() { Task Local(bool isEarly) => isEarly ? null : Run(ok.IfSuccessAsync(x => SaveAsync())); _ = Local(true); }")]
    public async Task RegisterCodeFixes_ExpressionBodyThatCanBeANullTask_OnlyRenamesTheCall(string members, string fixedMembers)
    {
        // Arrange
        const string Run = "#nullable disable\n    static Task Run(object value) => Task.CompletedTask;\n";

        // Act & Assert
        await CodeFixVerifier<UnawaitedTaskAnalyzer, RenameMethodCodeFixProvider>.VerifyMembersAsync(Run + members, Run + fixedMembers);
    }

    // The default of a ValueTask is a completed task, which can be awaited.
    [Theory]
    [InlineData(
        "    static ValueTask M(bool isEarly)\n    {\n        ok.IfSuccess(x => {|MR0002:SaveAsync()|});\n"
        + "        return isEarly ? new ValueTask(SaveAsync()) : default;\n    }",
        "    static async ValueTask M(bool isEarly)\n    {\n        await ok.IfSuccessAsync(x => SaveAsync());\n"
        + "        await (isEarly ? new ValueTask(SaveAsync()) : default);\n    }")]
    public async Task RegisterCodeFixes_ReturnedExpressionWithTheDefaultOfAValueTask_AwaitsTheWholeExpression(string members, string fixedMembers)
    {
        // Act & Assert
        await CodeFixVerifier<UnawaitedTaskAnalyzer, RenameMethodCodeFixProvider>.VerifyMembersAsync(members, fixedMembers);
    }

    [Theory]
    [InlineData(
        "    static Task M(bool early)\n    {\n        ok.IfSuccess(x => {|MR0002:SaveAsync()|});\n"
        + "        if (early)\n        {\n            return SaveAsync();\n        }\n\n        return Task.CompletedTask;\n    }",
        "    static async Task M(bool early)\n    {\n        await ok.IfSuccessAsync(x => SaveAsync());\n"
        + "        if (early)\n        {\n            await SaveAsync();\n            return;\n        }\n    }")]
    [InlineData(
        "    static Task M(bool early)\n    {\n        ok.IfSuccess(x => {|MR0002:SaveAsync()|});\n"
        + "        if (early) return SaveAsync();\n        return Task.CompletedTask;\n    }",
        "    static async Task M(bool early)\n    {\n        await ok.IfSuccessAsync(x => SaveAsync());\n"
        + "        if (early) { await SaveAsync(); return; }\n    }")]
    [InlineData(
        "    static Task M(bool early)\n    {\n        ok.IfSuccess(x => {|MR0002:SaveAsync()|});\n"
        + "        if (early)\n        {\n            // nothing else to do\n\n            return SaveAsync();\n        }\n\n"
        + "        return Task.CompletedTask;\n    }",
        "    static async Task M(bool early)\n    {\n        await ok.IfSuccessAsync(x => SaveAsync());\n"
        + "        if (early)\n        {\n            // nothing else to do\n\n            await SaveAsync();\n            return;\n        }\n    }")]
    public async Task RegisterCodeFixes_EarlyReturnInAMethodThatReturnsATask_AwaitsTheTaskAndReturns(string members, string fixedMembers)
    {
        // Act & Assert
        await CodeFixVerifier<UnawaitedTaskAnalyzer, RenameMethodCodeFixProvider>.VerifyMembersAsync(members, fixedMembers);
    }

    [Theory]
    [InlineData(
        "    static Task M(bool early)\n    {\n        ok.IfSuccess(x => {|MR0002:SaveAsync()|});\n"
        + "        if (early) {|CS0126:return|};\n        return SaveAsync();\n    }",
        "    static async Task M(bool early)\n    {\n        await ok.IfSuccessAsync(x => SaveAsync());\n"
        + "        if (early) return;\n        await SaveAsync();\n    }")]
    public async Task RegisterCodeFixes_ReturnWithoutATaskInAMethodThatReturnsOne_LeavesIt(string members, string fixedMembers)
    {
        // Act & Assert
        await CodeFixVerifier<UnawaitedTaskAnalyzer, RenameMethodCodeFixProvider>.VerifyMembersAsync(members, fixedMembers);
    }

    [Theory]
    [InlineData(
        "    static Task M()\n    {\n        ok.IfSuccess(x => {|MR0002:SaveAsync()|});\n"
        + "        Func<Task> lambda = () => { return SaveAsync(); };\n"
        + "        Func<int, Task> simpleLambda = n => { return SaveAsync(); };\n"
        + "        Func<Task> anonymousMethod = delegate { return SaveAsync(); };\n"
        + "        Task Local() { return SaveAsync(); }\n        return Local();\n    }",
        "    static async Task M()\n    {\n        await ok.IfSuccessAsync(x => SaveAsync());\n"
        + "        Func<Task> lambda = () => { return SaveAsync(); };\n"
        + "        Func<int, Task> simpleLambda = n => { return SaveAsync(); };\n"
        + "        Func<Task> anonymousMethod = delegate { return SaveAsync(); };\n"
        + "        Task Local() { return SaveAsync(); }\n        await Local();\n    }")]
    public async Task RegisterCodeFixes_MethodWithNestedFunctions_LeavesTheirReturnStatements(string members, string fixedMembers)
    {
        // Act & Assert
        await CodeFixVerifier<UnawaitedTaskAnalyzer, RenameMethodCodeFixProvider>.VerifyMembersAsync(members, fixedMembers);
    }

    [Theory]
    [InlineData(
        "    static Func<Task> f = () =>\n    {\n        ok.IfSuccess(x => {|MR0002:SaveAsync()|});\n        return SaveAsync();\n    };",
        "    static Func<Task> f = async () =>\n    {\n        await ok.IfSuccessAsync(x => SaveAsync());\n        await SaveAsync();\n    };")]
    [InlineData(
        "    static Func<int, Task<int>> f = n =>\n    {\n        ok.IfSuccess(x => {|MR0002:SaveAsync()|});\n"
        + "        return GetIntAsync();\n    };",
        "    static Func<int, Task<int>> f = async n =>\n    {\n        await ok.IfSuccessAsync(x => SaveAsync());\n"
        + "        return await GetIntAsync();\n    };")]
    [InlineData(
        "    static void M()\n    {\n        Task Local()\n        {\n            ok.IfSuccess(x => {|MR0002:SaveAsync()|});\n"
        + "            return SaveAsync();\n        }\n\n        _ = Local();\n    }",
        "    static void M()\n    {\n        async Task Local()\n        {\n            await ok.IfSuccessAsync(x => SaveAsync());\n"
        + "            await SaveAsync();\n        }\n\n        _ = Local();\n    }")]
    [InlineData(
        "    static Func<Task<Result<int>>> f = () => Task.FromResult(ok.IfSuccess(x => {|MR0002:SaveAsync()|}));",
        "    static Func<Task<Result<int>>> f = async () => await ok.IfSuccessAsync(x => SaveAsync());")]
    [InlineData(
        "    static void M()\n    {\n"
        + "        Task<Result<int>> Local() => Task.FromResult(ok.IfSuccess(x => {|MR0002:SaveAsync()|}));\n        _ = Local();\n    }",
        "    static void M()\n    {\n"
        + "        async Task<Result<int>> Local() => await ok.IfSuccessAsync(x => SaveAsync());\n        _ = Local();\n    }")]
    public async Task RegisterCodeFixes_CallInALambdaOrLocalFunctionThatReturnsATask_MakesItAsync(string members, string fixedMembers)
    {
        // Act & Assert
        await CodeFixVerifier<UnawaitedTaskAnalyzer, RenameMethodCodeFixProvider>.VerifyMembersAsync(members, fixedMembers);
    }

    [Theory]
    [InlineData(
        "    static void M() { ok.IfSuccess(x => {|MR0002:SaveAsync()|}); }",
        "    static void M() { ok.IfSuccessAsync(x => SaveAsync()); }")]
    [InlineData(
        "    static Result<int> M() { return ok.IfSuccess(x => {|MR0002:SaveAsync()|}); }",
        "    static Result<int> M() { return {|CS0029:ok.IfSuccessAsync(x => SaveAsync())|}; }")]
    [InlineData(
        "    static Func<Result<int>> f = () => ok.IfSuccess(x => {|MR0002:SaveAsync()|});",
        "    static Func<Result<int>> f = () => {|CS0029:{|CS1662:ok.IfSuccessAsync(x => SaveAsync())|}|};")]
    [InlineData(
        "    static int count = Count();\n    static int Count() => ok.IfSuccess(x => {|MR0002:SaveAsync()|}).IsSuccess ? 1 : 0;",
        "    static int count = Count();\n    static int Count() => ok.IfSuccessAsync(x => SaveAsync()).{|CS1061:IsSuccess|} ? 1 : 0;")]
    [InlineData(
        "    static bool isOk = ok.IfSuccess(x => {|MR0002:SaveAsync()|}).IsSuccess;",
        "    static bool isOk = ok.IfSuccessAsync(x => SaveAsync()).{|CS1061:IsSuccess|};")]
    public async Task RegisterCodeFixes_CallInAMemberThatDoesNotReturnATask_OnlyRenamesIt(string members, string fixedMembers)
    {
        // Act & Assert
        await CodeFixVerifier<UnawaitedTaskAnalyzer, RenameMethodCodeFixProvider>.VerifyMembersAsync(members, fixedMembers);
    }

    [Theory]
    [InlineData(
        "    static readonly object gate = new();\n"
        + Start
        + "lock (gate) { ok.IfSuccess(x => {|MR0002:SaveAsync()|}); } }",
        "    static readonly object gate = new();\n"
        + Start
        + "lock (gate) { ok.IfSuccessAsync(x => SaveAsync()); } }")]
    [InlineData(
        "    static Result<int>? maybe = ok;\n"
        + Start
        + "var r = maybe?.IfSuccess(x => {|MR0002:SaveAsync()|}); }",
        "    static Result<int>? maybe = ok;\n"
        + Start
        + "var r = maybe?.IfSuccessAsync(x => SaveAsync()); }")]
    [InlineData(
        "    static Task M()\n    {\n        ok.IfSuccess(x => {|MR0002:SaveAsync()|});\n        lock (ok) { return SaveAsync(); }\n    }",
        "    static Task M()\n    {\n        ok.IfSuccessAsync(x => SaveAsync());\n        lock (ok) { return SaveAsync(); }\n    }")]
    [InlineData(
        "    static Task Run(object value) => Task.CompletedTask;\n"
        + "    static System.Linq.Expressions.Expression<Func<Task>> e = () => Run(ok.IfSuccess(x => {|MR0002:SaveAsync()|}));",
        "    static Task Run(object value) => Task.CompletedTask;\n"
        + "    static System.Linq.Expressions.Expression<Func<Task>> e = () => Run(ok.IfSuccessAsync(x => SaveAsync()));")]
    public async Task RegisterCodeFixes_CallWhereAnAwaitIsNotAllowed_OnlyRenamesIt(string members, string fixedMembers)
    {
        // Act & Assert
        await CodeFixVerifier<UnawaitedTaskAnalyzer, RenameMethodCodeFixProvider>.VerifyMembersAsync(members, fixedMembers);
    }

    [Theory]
    [InlineData(
        "    static Task M(bool early)\n    {\n        ok.IfSuccess(x => {|MR0002:SaveAsync()|});\n"
        + "        if (early) return Task.CompletedTask;\n        return SaveAsync();\n    }",
        "    static async Task M(bool early)\n    {\n        await ok.IfSuccessAsync(x => SaveAsync());\n"
        + "        if (early) return;\n        await SaveAsync();\n    }")]
    [InlineData(
        "    static ValueTask M()\n    {\n        ok.IfSuccess(x => {|MR0002:SaveAsync()|});\n        return ValueTask.CompletedTask;\n    }",
        "    static async ValueTask M()\n    {\n        await ok.IfSuccessAsync(x => SaveAsync());\n    }")]
    [InlineData(
        "    static ValueTask M()\n    {\n        ok.IfSuccess(x => {|MR0002:SaveAsync()|});\n        return default;\n    }",
        "    static async ValueTask M()\n    {\n        await ok.IfSuccessAsync(x => SaveAsync());\n    }")]
    [InlineData(
        "    static ValueTask M()\n    {\n        ok.IfSuccess(x => {|MR0002:SaveAsync()|});\n        return default(ValueTask);\n    }",
        "    static async ValueTask M()\n    {\n        await ok.IfSuccessAsync(x => SaveAsync());\n    }")]
    [InlineData(
        "    static ValueTask<int> M()\n    {\n        ok.IfSuccess(x => {|MR0002:SaveAsync()|});\n        return default;\n    }",
        "    static async ValueTask<int> M()\n    {\n        await ok.IfSuccessAsync(x => SaveAsync());\n        return default;\n    }")]
    [InlineData(
        "    static Task M()\n    {\n        ok.IfSuccess(x => {|MR0002:SaveAsync()|});\n"
        + "        // nothing else to do\n        return Task.CompletedTask;\n    }",
        "    static async Task M()\n    {\n        await ok.IfSuccessAsync(x => SaveAsync());\n        // nothing else to do\n        return;\n    }")]
    public async Task RegisterCodeFixes_CompletedTaskReturnedByTheFunction_LeavesItOut(string members, string fixedMembers)
    {
        // Act & Assert
        await CodeFixVerifier<UnawaitedTaskAnalyzer, RenameMethodCodeFixProvider>.VerifyMembersAsync(members, fixedMembers);
    }

    [Theory]
    [InlineData("out int n", "n = 0; ")]
    [InlineData("ref int n", "")]
    [InlineData("in int n", "")]
    [InlineData("Span<int> span", "")]
    [InlineData("int* pointer", "")]
    public async Task RegisterCodeFixes_CallInAMethodThatCannotBeAsync_OnlyRenamesIt(string parameter, string assignment)
    {
        // Arrange
        var modifiers = parameter.Contains('*', StringComparison.Ordinal)
            ? "static unsafe"
            : "static";

        var members = "    " + modifiers + " Task M(" + parameter + ") { " + assignment + "ok.IfSuccess(x => {|MR0002:SaveAsync()|}); return SaveAsync(); }";
        var fixedMembers = "    " + modifiers + " Task M(" + parameter + ") { " + assignment + "ok.IfSuccessAsync(x => SaveAsync()); return SaveAsync(); }";

        // Act & Assert
        await CodeFixVerifier<UnawaitedTaskAnalyzer, RenameMethodCodeFixProvider>.VerifyMembersAsync(members, fixedMembers);
    }

    [Theory]
    [InlineData(
        "    static unsafe Task M() { ok.IfSuccess(x => {|MR0002:SaveAsync()|}); return SaveAsync(); }",
        "    static unsafe Task M() { ok.IfSuccessAsync(x => SaveAsync()); return SaveAsync(); }")]
    [InlineData(
        "    delegate Task RefFunction(ref int n);\n"
        + "    static RefFunction f = (ref int n) => { ok.IfSuccess(x => {|MR0002:SaveAsync()|}); return SaveAsync(); };",
        "    delegate Task RefFunction(ref int n);\n"
        + "    static RefFunction f = (ref int n) => { ok.IfSuccessAsync(x => SaveAsync()); return SaveAsync(); };")]
    [InlineData(
        "    static Task M(bool early) { ok.IfSuccess(x => {|MR0002:SaveAsync()|}); if (early) return default!; return SaveAsync(); }",
        "    static Task M(bool early) { ok.IfSuccessAsync(x => SaveAsync()); if (early) return default!; return SaveAsync(); }")]
    [InlineData(
        "    static Task M(bool early) { ok.IfSuccess(x => {|MR0002:SaveAsync()|}); if (early) return null!; return SaveAsync(); }",
        "    static Task M(bool early) { ok.IfSuccessAsync(x => SaveAsync()); if (early) return null!; return SaveAsync(); }")]
    [InlineData(
        "    static Task<int> M(bool early) { ok.IfSuccess(x => {|MR0002:SaveAsync()|}); if (early) return default!; return GetIntAsync(); }",
        "    static Task<int> M(bool early) { ok.IfSuccessAsync(x => SaveAsync()); if (early) return default!; return GetIntAsync(); }")]
    public async Task RegisterCodeFixes_CallInAFunctionThatCannotBecomeAsync_OnlyRenamesIt(string members, string fixedMembers)
    {
        // Act & Assert
        await CodeFixVerifier<UnawaitedTaskAnalyzer, RenameMethodCodeFixProvider>.VerifyMembersAsync(members, fixedMembers);
    }

    [Theory]
    [InlineData(
        "    static readonly object gate = new();\n"
        + Start
        + "var a = ok.{|MR0001:Then|}(x => GetIntAsync()); lock (gate) { var b = ok.{|MR0001:Then|}(x => GetIntAsync()); } }",
        "    static readonly object gate = new();\n"
        + Start
        + "var a = await ok.ThenAsync(x => GetIntAsync()); lock (gate) { var b = ok.ThenAsync(x => GetIntAsync()); } }")]
    public async Task RegisterCodeFixes_RenamedAndAwaitedCalls_FixesAll(string members, string fixedMembers)
    {
        // Act & Assert
        await CodeFixVerifier<InferredResultValueAnalyzer, RenameMethodCodeFixProvider>.VerifyMembersAsync(members, fixedMembers);
    }
}
