// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using System;
using System.Linq;

namespace Maple.Results.Tests.Unit.Binding;

/// <summary>
///     Synchronous delegates on <c>ValueTask</c> results (#214), with only the <c>ValueTask</c>-based namespace imported: the calls bind
///     as intended (each is assigned to a variable of the expected type); a delegate that returns the other kind of task is awaited
///     (#226); and a delegate that no overload takes (e.g., a function with an action in <c>MatchAsync</c>, #255, or a synchronous action
///     passed to <c>ThenAsync</c> or <c>ElseAsync</c>, #256) is a compile error that the compiler reports by itself. The shapes that
///     compile into something wrong (e.g., a task without a value in <c>ThenAsync</c>) are reported by the analyzer (rules MR0001 to
///     MR0006 of <c>Maple.Result.Analyzers</c>) and tested with it (#223).
/// </summary>
public sealed class SyncDelegatesOnValueTaskResultsBindingUnitTests
{
    #region consts

    private const string Members = """
        public record User(int Id, string Name);
        static readonly User Guest = new(0, "guest");
        static readonly HashSet<int> set = [];
        static readonly HashSet<string> titles = [];
        static ValueTask<Result<User>> GetUser() => ValueTask.FromResult(Result<User>.FromValue(Guest));
        static ValueTask<Result> GetOk() => ValueTask.FromResult(Result.Success());
        static string GetName(User u) => u.Name;
        static ValueTask<string> GetNameAsync(User u) => ValueTask.FromResult(u.Name);
        static Task<string> GetNameOtherAsync(User u) => Task.FromResult(u.Name);
        static ValueTask<int> GetLengthAsync(string s) => ValueTask.FromResult(s.Length);
        static ValueTask<Result<string>> GetResultAsync(User u) => ValueTask.FromResult(Result<string>.FromValue(u.Name));
        static ValueTask<Result> SaveResultAsync(User u) => ValueTask.FromResult(Result.Success());
        static ValueTask SaveAsync(User u) => ValueTask.CompletedTask;
        static Task SaveOtherAsync(User u) => Task.CompletedTask;
        static ValueTask LogAsync(Error e) => ValueTask.CompletedTask;
        static Task LogOtherAsync(Error e) => Task.CompletedTask;
        static void Log(User u) { }
        static void LogError(Error e) { }
        """;

    #endregion

    [Theory]
    [InlineData("ValueTask<Result<string>> r = GetUser().ThenAsync(u => u.Name);")]
    [InlineData("ValueTask<Result<string>> r = GetUser().ThenAsync(u => Result<string>.FromValue(u.Name));")]
    [InlineData("ValueTask<Result> r = GetUser().ThenAsync(u => Error.NotFound(ErrorUri.None, \"x\"));")]
    [InlineData("ValueTask<Result> r = GetUser().ThenAsync(u => Result.Success());")]
    [InlineData("ValueTask<Result<string>> r = GetUser().ThenAsync(GetName);")]
    [InlineData("ValueTask<Result<bool>> r = GetUser().ThenAsync(u => set.Add(u.Id));")]
    [InlineData("ValueTask<Result<string>> r = GetUser().ThenAsync<User, string>(u => u.Name);")]
    [InlineData("ValueTask<Result<int>> r = GetUser().ThenAsync(u => u.Id, continueOnCapturedContext: true);")]
    [InlineData("ValueTask<Result<string>> r = GetUser().ThenAsync(u => GetNameAsync(u));")]
    [InlineData("ValueTask<Result<string>> r = GetUser().ThenAsync(async u => await GetNameAsync(u));")]
    [InlineData("ValueTask<Result<string>> r = GetUser().ThenAsync(u => GetResultAsync(u));")]
    [InlineData("ValueTask<Result<string>> r = GetUser().ThenAsync(GetNameAsync);")]
    [InlineData("ValueTask<Result<int>> r = GetUser().ThenAsync(async u => { await SaveAsync(u); return 1; });")]
    [InlineData("ValueTask<Result> r = GetUser().ThenAsync(u => SaveResultAsync(u));")]
    [InlineData("ValueTask<Result<string>> r = GetUser().ThenAsync(async u => await GetNameOtherAsync(u));")]
    [InlineData("ValueTask<Result<ValueTask<string>>> r = GetUser().ThenAsync<User, ValueTask<string>>(u => GetNameAsync(u));")]
    [InlineData("ValueTask<Result<int>> r = GetOk().ThenAsync(() => 5);")]
    [InlineData("ValueTask<Result> r = GetOk().ThenAsync(() => Result.Success());")]
    [InlineData("ValueTask<Result> r = GetOk().ThenAsync(() => Error.NotFound(ErrorUri.None, \"x\"));")]
    [InlineData("ValueTask<Result<int>> r = GetOk().ThenAsync(() => Result<int>.FromValue(1));")]
    [InlineData("ValueTask<Result<int>> r = GetOk().ThenAsync(() => ValueTask.FromResult(5));")]
    [InlineData("ValueTask<Result<int>> r = GetOk().ThenAsync(async () => { await SaveAsync(null!); return 5; });")]
    [InlineData("ValueTask<Result<User>> r = GetUser().ElseAsync(e => Result<User>.FromValue(Guest));")]
    [InlineData("ValueTask<Result<User>> r = GetUser().ElseAsync(e => (Result<User>)Guest);")]
    [InlineData("ValueTask<Result> r = GetOk().ElseAsync(e => Result.Success());")]
    [InlineData("ValueTask<Result<User>> r = GetUser().ElseAsync(e => ValueTask.FromResult(Result<User>.FromValue(Guest)));")]
    [InlineData("ValueTask<Result<User>> r = GetUser().ElseAsync(async e => { await LogAsync(e); return Result<User>.FromValue(Guest); });")]
    [InlineData("ValueTask<Result<User>> r = GetUser().IfSuccessAsync(u => Log(u));")]
    [InlineData("ValueTask<Result<User>> r = GetUser().IfSuccessAsync(u => { set.Add(u.Id); });")]
    [InlineData("ValueTask<Result<User>> r = GetUser().IfSuccessAsync(Log);")]
    [InlineData("ValueTask<Result<User>> r = GetUser().IfSuccessAsync(u => SaveAsync(u));")]
    [InlineData("ValueTask<Result<User>> r = GetUser().IfSuccessAsync(async u => await SaveAsync(u));")]
    [InlineData("ValueTask<Result<User>> r = GetUser().IfSuccessAsync(SaveAsync);")]
    [InlineData("ValueTask<Result> r = GetOk().IfSuccessAsync(() => Log(null!));")]
    [InlineData("ValueTask<Result> r = GetOk().IfSuccessAsync(() => ValueTask.CompletedTask);")]
    [InlineData("ValueTask<Result<User>> r = GetUser().IfErrorAsync(e => LogError(e));")]
    [InlineData("ValueTask<Result<User>> r = GetUser().IfErrorAsync(LogError);")]
    [InlineData("ValueTask<Result<User>> r = GetUser().IfErrorAsync(e => LogAsync(e));")]
    [InlineData("ValueTask<Result<User>> r = GetUser().IfErrorAsync(async e => await LogAsync(e));")]
    [InlineData("ValueTask<Result> r = GetOk().IfErrorAsync(e => { titles.Add(e.Title); });")]
    [InlineData("ValueTask<Result<int>> r = GetUser().ThenAsync(u => u.Name).ThenAsync(n => GetLengthAsync(n)).IfErrorAsync(e => LogError(e));")]
    [InlineData("ValueTask<string> r = GetUser().MatchAsync(u => u.Name, e => \"unknown\");")]
    [InlineData("ValueTask r = GetUser().SwitchAsync(u => Log(u), e => LogError(e));")]
    [InlineData("ValueTask<Result<string>> r = GetUser().MatchAsync(u => Result<string>.FromValue(u.Name), e => Result<string>.FromValue(\"x\"));")]
    [InlineData("ValueTask r = GetUser().SwitchAsync(Log, LogError);")]
    [InlineData("ValueTask r = GetOk().SwitchAsync(() => Log(null!), e => LogError(e));")]
    [InlineData("ValueTask<int> r = GetOk().MatchAsync(() => 5, e => 0);")]
    [InlineData("ValueTask<Result> r = GetOk().MatchAsync(() => Result.Success(), e => Result.Success());")]
    [InlineData("ValueTask r = GetUser().MatchAsync(u => SaveAsync(u), e => LogAsync(e));")]
    [InlineData("ValueTask<string> r = GetUser().MatchAsync(u => GetNameAsync(u), e => ValueTask.FromResult(\"x\"));")]
    [InlineData("ValueTask r = GetOk().MatchAsync(() => SaveAsync(null!), e => LogAsync(e));")]
    [InlineData("ValueTask<Result<string>> r = from u in GetUser() select u.Name;")]
    // A function that returns the other kind of task is awaited, and the receiver decides the kind (#226).
    [InlineData("ValueTask<Result<string>> r = GetUser().ThenAsync(u => GetNameOtherAsync(u));")]
    [InlineData("ValueTask<Result<int>> r = GetOk().ThenAsync(() => Task.FromResult(5));")]
    [InlineData("ValueTask<Result<string>> r = GetUser().ThenAsync(GetNameOtherAsync);")]
    [InlineData("ValueTask<Result<User>> r = GetUser().IfSuccessAsync(u => SaveOtherAsync(u));")]
    [InlineData("ValueTask<Result> r = GetOk().IfSuccessAsync(() => Task.CompletedTask);")]
    [InlineData("ValueTask<Result<User>> r = GetUser().IfErrorAsync(e => LogOtherAsync(e));")]
    [InlineData("ValueTask r = GetUser().MatchAsync(u => SaveOtherAsync(u), e => LogOtherAsync(e));")]
    [InlineData("ValueTask r = GetOk().MatchAsync(() => SaveOtherAsync(null!), e => LogOtherAsync(e));")]
    [InlineData("ValueTask<string> r = GetUser().MatchAsync(u => GetNameOtherAsync(u), e => Task.FromResult(\"x\"));")]
    [InlineData("ValueTask<Result<User>> r = GetUser().ElseAsync(e => Task.FromResult(Result<User>.FromValue(Guest)));")]
    [InlineData("ValueTask r = GetUser().MatchAsync(u => GetNameOtherAsync(u), e => LogOtherAsync(e));")]
    // A side effect whose function returns a value, or a task with a value: the value is ignored, and the task is awaited.
    [InlineData("ValueTask<Result<User>> r = GetUser().IfSuccessAsync(u => set.Add(u.Id));")]
    [InlineData("ValueTask<Result<User>> r = GetUser().IfErrorAsync(e => titles.Add(e.Title));")]
    [InlineData("ValueTask<Result<User>> r = GetUser().IfSuccessAsync(u => GetNameOtherAsync(u));")]
    public void Call_SupportedShape_CompilesToExpectedType(string statements)
    {
        // Act
        var snippet = SnippetCompiler.Compile(statements, members: Members);

        // Assert
        snippet.ErrorIds.ShouldBeEmpty(string.Join(Environment.NewLine, snippet.Errors));
    }

    // A task without a value in ElseAsync, a value that is not a statement or a method group that returns a value in IfSuccessAsync,
    // and a function with an action in MatchAsync (SwitchAsync takes two actions, #255): the compiler reports them by itself.
    [Theory]
    [InlineData("_ = GetUser().ElseAsync(e => LogAsync(e));", "CS0029,CS1662")]
    [InlineData("_ = GetUser().ElseAsync(async e => { await LogAsync(e); });", "CS1643")]
    [InlineData("_ = GetUser().ElseAsync(e => LogOtherAsync(e));", "CS0029,CS0266,CS1662")]
    [InlineData("_ = GetOk().IfSuccessAsync(() => 5);", "CS0029,CS0201,CS1662")]
    [InlineData("_ = GetUser().IfSuccessAsync(GetName);", "CS1929")]
    [InlineData("_ = GetUser().MatchAsync(u => GetNameAsync(u), e => LogError(e));", "CS0029,CS1662")]
    [InlineData("_ = GetUser().MatchAsync(u => SaveAsync(u), e => LogError(e));", "CS0029,CS1662")]
    [InlineData("_ = GetUser().MatchAsync(async u => await SaveAsync(u), e => LogError(e));", "CS0029,CS1662")]
    [InlineData("_ = GetOk().MatchAsync(() => SaveAsync(null!), e => LogError(e));", "CS0029,CS1662")]
    [InlineData("_ = GetUser().MatchAsync(u => Log(u), e => LogAsync(e));", "CS0029,CS1662")]
    [InlineData("_ = GetUser().MatchAsync(u => SaveOtherAsync(u), e => LogError(e));", "CS0029,CS1662")]
    [InlineData("_ = GetUser().MatchAsync(u => Log(u), e => LogOtherAsync(e));", "CS0029,CS1662")]
    public void Call_UnsupportedShape_ReportsTheCompilerErrors(string statements, string errorIds)
    {
        // Act
        var snippet = SnippetCompiler.Compile(statements, members: Members);

        // Assert
        var reported = string.Join(",", snippet.ErrorIds.Distinct().Order(StringComparer.Ordinal));
        reported.ShouldBe(errorIds, string.Join(Environment.NewLine, snippet.Errors));
    }

    // A synchronous action passed to ThenAsync or ElseAsync: the compiler reports it by itself (#256).
    [Theory]
    [InlineData("GetUser().ThenAsync(u => Log(u));", "CS0029,CS1662")]
    [InlineData("GetUser().ThenAsync(Log);", "CS1929")]
    [InlineData("GetUser().ThenAsync(u => { });", "CS1643")]
    [InlineData("GetOk().ThenAsync(() => Log(null!));", "CS0029,CS1662")]
    [InlineData("GetUser().ElseAsync(e => LogError(e));", "CS0029,CS1662")]
    [InlineData("GetUser().ElseAsync(LogError);", "CS0407")]
    [InlineData("GetOk().ElseAsync(e => { });", "CS1643")]
    public void Call_SynchronousActionInATransformation_ReportsTheCompilerErrors(string statements, string errorIds)
    {
        // Act
        var snippet = SnippetCompiler.Compile(statements, members: Members);

        // Assert
        var reported = string.Join(",", snippet.ErrorIds.Distinct().Order(StringComparer.Ordinal));
        reported.ShouldBe(errorIds, string.Join(Environment.NewLine, snippet.Errors));
    }
}
