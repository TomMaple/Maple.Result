// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Results.Extensions;
using Maple.Results.Tests.Unit.TestingInfrastructure.Helpers;
using System;
using System.Threading.Tasks;

namespace Maple.Results.Tests.Unit.Extensions;

/// <summary>
///     The memory that the asynchronous extension methods allocate when an await suspends (issue #252): as much as the same code that awaits
///     the task directly and then checks its result for <see langword="null" />.
/// </summary>
/// <remarks>
///     The methods to compare with have the parameters and the local variables of the library code: without optimization (a Debug build), each
///     of them is a field of the state machine.
/// </remarks>
public sealed class AwaitAllocationUnitTests
{
    #region awaited receiver

    [Fact]
    public void ToResultAsync_PendingTask_AllocatesAsMuchAsPlainAwait()
    {
        // Arrange
        var expected = AllocatedBytesOfSuspendedCall(source => _ = PlainToResultAsync(source.Task, false));

        // Act
        var allocated = AllocatedBytesOfSuspendedCall(source => _ = source.Task.ToResultAsync(false));

        // Assert
        allocated.ShouldBe(expected);
    }

    [Fact]
    public void ToResultAsync_PendingValueTask_AllocatesAsMuchAsPlainAwait()
    {
        // Arrange
        var expected = AllocatedBytesOfSuspendedCall(source => _ = PlainToResultAsync(new ValueTask<Result<int>>(source.Task), false).AsTask());

        // Act
        var allocated = AllocatedBytesOfSuspendedCall(source => _ = new ValueTask<Result<int>>(source.Task).ToResultAsync(false).AsTask());

        // Assert
        allocated.ShouldBe(expected);
    }

    #endregion

    #region task returned by a function

    [Fact]
    public void ThenAsync_FunctionReturningPendingTask_AllocatesAsMuchAsPlainAwait()
    {
        // Arrange
        var sut = Result<int>.FromValue(1);
        var expected = AllocatedBytesOfSuspendedCall(source => _ = PlainThenAsync(sut, _ => source.Task, false));

        // Act
        var allocated = AllocatedBytesOfSuspendedCall(source => _ = sut.ThenAsync(_ => source.Task, false));

        // Assert
        allocated.ShouldBe(expected);
    }

    [Fact]
    public void ThenAsync_FunctionReturningPendingValueTask_AllocatesAsMuchAsPlainAwait()
    {
        // Arrange
        var sut = Result<int>.FromValue(1);
        var expected = AllocatedBytesOfSuspendedCall(source => _ = PlainThenAsync(sut, _ => new ValueTask<Result<int>>(source.Task), false).AsTask());

        // Act
        var allocated = AllocatedBytesOfSuspendedCall(source => _ = sut.ThenAsync(_ => new ValueTask<Result<int>>(source.Task), false).AsTask());

        // Assert
        allocated.ShouldBe(expected);
    }

    #endregion

    #region helper methods

    /// <summary>
    ///     Returns the number of bytes allocated by the <paramref name="call" />, which awaits the task of the source it gets, and by the
    ///     completion of that task, which happens after the await started.
    /// </summary>
    private static long AllocatedBytesOfSuspendedCall(Action<TaskCompletionSource<Result<int>>> call)
    {
        var value = Result<int>.FromValue(1);

        return AllocationHelper.AllocatedBytes(() =>
        {
            var source = new TaskCompletionSource<Result<int>>();
            call(source);
            source.SetResult(value);
        });
    }

    private static T PlainNullCheck<T>(T? value)
    {
        return value
            ?? throw new InvalidOperationException();
    }

    private static async Task<Result<TNext>> PlainThenAsync<T, TNext>(Result<T> result, Func<T, Task<Result<TNext>>> function, bool continueOnCapturedContext)
    {
        if (result.IsSuccess)
        {
            var task = function(result.Value);
            var notNullTask = PlainNullCheck(task);
            var awaited = await notNullTask.ConfigureAwait(continueOnCapturedContext);

            return PlainNullCheck(awaited);
        }

        return result.Error;
    }

    private static async ValueTask<Result<TNext>> PlainThenAsync<T, TNext>(Result<T> result, Func<T, ValueTask<Result<TNext>>> function,
        bool continueOnCapturedContext)
    {
        if (result.IsSuccess)
        {
            var task = function(result.Value);
            var awaited = await task.ConfigureAwait(continueOnCapturedContext);

            return PlainNullCheck(awaited);
        }

        return result.Error;
    }

    private static async Task<Result> PlainToResultAsync<T>(Task<Result<T>> resultTask, bool continueOnCapturedContext)
    {
        var awaited = await resultTask.ConfigureAwait(continueOnCapturedContext);
        var result = PlainNullCheck(awaited);

        return result.IsSuccess
            ? Result.Success()
            : Result.FromError(result.Error);
    }

    private static async ValueTask<Result> PlainToResultAsync<T>(ValueTask<Result<T>> resultTask, bool? continueOnCapturedContext)
    {
        var awaited = await resultTask.ConfigureAwait(continueOnCapturedContext ?? ResultConfiguration.ContinueOnCapturedContext);
        var result = PlainNullCheck(awaited);

        return result.IsSuccess
            ? Result.Success()
            : Result.FromError(result.Error);
    }

    #endregion
}
