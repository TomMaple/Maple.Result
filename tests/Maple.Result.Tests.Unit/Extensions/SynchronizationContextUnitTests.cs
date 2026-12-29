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
using Maple.Results.Tests.Unit.TestingInfrastructure.Fakes;
using Maple.Results.Tests.Unit.TestingInfrastructure.Fixtures;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Maple.Results.Tests.Unit.Extensions;

/// <summary>
///     Verifies on which context the delegates passed to the <see cref="Task" />-based extension methods run.
/// </summary>
/// <remarks>
///     The awaited task is completed by a thread-pool thread only after the extension method has started awaiting it,
///     so the continuation is never inlined and the result depends only on the effective
///     <c>continueOnCapturedContext</c> value.
/// </remarks>
[Collection(ResultConfigurationCollection.Name)]
public sealed class SynchronizationContextUnitTests : IDisposable
{
    public void Dispose()
    {
        ResultConfiguration.ContinueOnCapturedContext = false;
    }

    #region ResultConfiguration

    [Fact]
    public void ContinueOnCapturedContext_NotSet_IsFalse()
    {
        // Act & Assert
        ResultConfiguration.ContinueOnCapturedContext.ShouldBeFalse();
    }

    #endregion

    #region IfSuccessAsync

    [Fact]
    public void IfSuccessAsync_DefaultSettings_RunsDelegateOffCapturedContext()
    {
        // Act
        var (context, callbackContext) = RunIfSuccessAsync(continueOnCapturedContext: null);

        // Assert
        callbackContext.ShouldNotBeSameAs(context);
    }

    [Fact]
    public void IfSuccessAsync_GlobalSettingTrue_RunsDelegateOnCapturedContext()
    {
        // Arrange
        ResultConfiguration.ContinueOnCapturedContext = true;

        // Act
        var (context, callbackContext) = RunIfSuccessAsync(continueOnCapturedContext: null);

        // Assert
        callbackContext.ShouldBeSameAs(context);
    }

    [Fact]
    public void IfSuccessAsync_GlobalSettingTrueAndArgumentFalse_RunsDelegateOffCapturedContext()
    {
        // Arrange
        ResultConfiguration.ContinueOnCapturedContext = true;

        // Act
        var (context, callbackContext) = RunIfSuccessAsync(continueOnCapturedContext: false);

        // Assert
        callbackContext.ShouldNotBeSameAs(context);
    }

    [Fact]
    public void IfSuccessAsync_GlobalSettingFalseAndArgumentTrue_RunsDelegateOnCapturedContext()
    {
        // Act
        var (context, callbackContext) = RunIfSuccessAsync(continueOnCapturedContext: true);

        // Assert
        callbackContext.ShouldBeSameAs(context);
    }

    #endregion

    #region MatchAsync

    [Fact]
    public void MatchAsync_GlobalSettingTrue_RunsDelegateOnCapturedContext()
    {
        // Arrange
        ResultConfiguration.ContinueOnCapturedContext = true;

        // Act
        var (context, callbackContext) = SingleThreadSynchronizationContext.Run(async context =>
        {
            var source = new TaskCompletionSource<Result<int>>(TaskCreationOptions.RunContinuationsAsynchronously);
            SynchronizationContext? captured = null;
            Func<int, Task> ifSuccess = _ =>
            {
                captured = SynchronizationContext.Current;
                return Task.CompletedTask;
            };

            Func<Error, Task> ifError = _ => Task.CompletedTask;

            var chain = source.Task.MatchAsync(ifSuccess, ifError);
            CompleteOnThreadPool(source, 1);
            await chain;

            return (context, captured);
        });

        // Assert
        callbackContext.ShouldBeSameAs(context);
    }

    #endregion

    #region SwitchAsync

    [Fact]
    public void SwitchAsync_GlobalSettingTrue_RunsActionOnCapturedContext()
    {
        // Arrange
        ResultConfiguration.ContinueOnCapturedContext = true;

        // Act
        var (context, callbackContext) = SingleThreadSynchronizationContext.Run(async context =>
        {
            var source = new TaskCompletionSource<Result<int>>(TaskCreationOptions.RunContinuationsAsynchronously);
            SynchronizationContext? captured = null;

            var chain = source.Task.SwitchAsync(_ => captured = SynchronizationContext.Current, _ => { });
            CompleteOnThreadPool(source, 1);
            await chain;

            return (context, captured);
        });

        // Assert
        callbackContext.ShouldBeSameAs(context);
    }

    #endregion

    #region LINQ

    [Fact]
    public void Select_DefaultSettings_RunsSelectorOffCapturedContext()
    {
        // Act
        var (context, callbackContext) = RunSelect();

        // Assert
        callbackContext.ShouldNotBeSameAs(context);
    }

    [Fact]
    public void Select_GlobalSettingTrue_RunsSelectorOnCapturedContext()
    {
        // Arrange
        ResultConfiguration.ContinueOnCapturedContext = true;

        // Act
        var (context, callbackContext) = RunSelect();

        // Assert
        callbackContext.ShouldBeSameAs(context);
    }

    [Fact]
    public void SelectMany_GlobalSettingTrue_RunsResultSelectorOnCapturedContext()
    {
        // Arrange
        ResultConfiguration.ContinueOnCapturedContext = true;

        // Act
        var (context, callbackContext) = SingleThreadSynchronizationContext.Run(async context =>
        {
            var first = new TaskCompletionSource<Result<int>>(TaskCreationOptions.RunContinuationsAsynchronously);
            var second = new TaskCompletionSource<Result<int>>(TaskCreationOptions.RunContinuationsAsynchronously);
            var holder = new ContextHolder();

            var query =
                from x in first.Task
                from y in second.Task
                select Capture(x + y, holder);

            CompleteOnThreadPool(first, 1);
            CompleteOnThreadPool(second, 2);
            var result = await query;

            result.Value.ShouldBe(3);

            return (context, holder.Value);
        });

        // Assert
        callbackContext.ShouldBeSameAs(context);
    }

    #endregion

    #region helper methods

    #region ThenAsync with a function of the other kind of task

    // A function that returns a ValueTask is awaited with the same continueOnCapturedContext as one of the own kind (#226).

    [Fact]
    public void ThenAsync_ValueTaskFunctionAndArgumentTrue_RunsDelegateOnCapturedContext()
    {
        // Act
        var (context, callbackContext) = RunThenAsyncWithValueTaskFunction(continueOnCapturedContext: true);

        // Assert
        callbackContext.ShouldBeSameAs(context);
    }

    [Fact]
    public void ThenAsync_ValueTaskFunctionAndArgumentFalse_RunsDelegateOffCapturedContext()
    {
        // Act
        var (context, callbackContext) = RunThenAsyncWithValueTaskFunction(continueOnCapturedContext: false);

        // Assert
        callbackContext.ShouldNotBeSameAs(context);
    }

    #endregion

    private static (SynchronizationContext Context, SynchronizationContext? CallbackContext) RunThenAsyncWithValueTaskFunction(
        bool? continueOnCapturedContext)
    {
        return SingleThreadSynchronizationContext.Run(async context =>
        {
            var source = new TaskCompletionSource<Result<int>>(TaskCreationOptions.RunContinuationsAsynchronously);
            var holder = new ContextHolder();
            Func<int, ValueTask<int>> function = x =>
            {
                holder.Value = SynchronizationContext.Current;
                return ValueTask.FromResult(x);
            };

            var chain = source.Task.ThenAsync(function, continueOnCapturedContext);
            CompleteOnThreadPool(source, 1);
            await chain;

            return (context, holder.Value);
        });
    }

    private static (SynchronizationContext Context, SynchronizationContext? CallbackContext) RunIfSuccessAsync(
        bool? continueOnCapturedContext)
    {
        return SingleThreadSynchronizationContext.Run(async context =>
        {
            var source = new TaskCompletionSource<Result<int>>(TaskCreationOptions.RunContinuationsAsynchronously);
            SynchronizationContext? captured = null;
            Func<int, Task> action = _ =>
            {
                captured = SynchronizationContext.Current;
                return Task.CompletedTask;
            };

            var chain = source.Task.IfSuccessAsync(action, continueOnCapturedContext);
            CompleteOnThreadPool(source, 1);
            await chain;

            return (context, captured);
        });
    }

    private static (SynchronizationContext Context, SynchronizationContext? CallbackContext) RunSelect()
    {
        return SingleThreadSynchronizationContext.Run(async context =>
        {
            var source = new TaskCompletionSource<Result<int>>(TaskCreationOptions.RunContinuationsAsynchronously);
            var holder = new ContextHolder();

            var query = from x in source.Task select Capture(x, holder);

            CompleteOnThreadPool(source, 1);
            await query;

            return (context, holder.Value);
        });
    }

    private static int Capture(int value, ContextHolder holder)
    {
        holder.Value = SynchronizationContext.Current;
        return value;
    }

    private static void CompleteOnThreadPool(TaskCompletionSource<Result<int>> source, int value)
    {
        ThreadPool.QueueUserWorkItem(_ => source.SetResult(Result<int>.FromValue(value)));
    }

    #endregion

    #region nested types

    private sealed class ContextHolder
    {
        public SynchronizationContext? Value { get; set; }
    }

    #endregion
}
