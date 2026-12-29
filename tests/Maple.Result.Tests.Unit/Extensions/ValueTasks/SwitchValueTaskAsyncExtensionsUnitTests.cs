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
using System.Linq;
using System.Threading.Tasks;

namespace Maple.Results.Tests.Unit.Extensions.ValueTasks;

public sealed class SwitchValueTaskAsyncExtensionsUnitTests
{
    #region consts

    private static readonly Error SourceError = Error.Failure(ErrorUri.None, "8c0f5d0e-7d4b-4f0e-9d0a-2d3f8e6c1b7a", "Switch error");

    #endregion

    #region SwitchAsync (ValueTask<Result>, Action, Action<Error>)

    [Fact]
    public void SwitchAsync_ResultValueTaskWithNullErrorAction_ThrowsArgumentNullExceptionFromTheCall()
    {
        // Arrange
        const Action<Error>? ErrorAction = null;

        var sut = ValueTask.FromResult(Result.Success());

        // Act
        var exception = Record.Exception(() => { _ = sut.SwitchAsync(() => { }, ErrorAction!); });

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>();
        var argumentNullException = exception as ArgumentNullException;
        argumentNullException.ShouldNotBeNull();
        argumentNullException.ParamName.ShouldBe("ifErrorAction");
    }

    [Fact]
    public async Task SwitchAsync_SuccessfulResultValueTask_RunsOnlySuccessAction()
    {
        // Arrange
        var successCalls = 0;
        var errorCalls = 0;
        var sut = ValueTask.FromResult(Result.Success());

        // Act
        await sut.SwitchAsync(() => successCalls++, _ => errorCalls++);

        // Assert
        successCalls.ShouldBe(1);
        errorCalls.ShouldBe(0);
    }

    [Fact]
    public async Task SwitchAsync_FailedResultValueTask_RunsOnlyErrorActionWithTheError()
    {
        // Arrange
        var successCalls = 0;
        Error? passedError = null;
        var sut = ValueTask.FromResult(Result.FromError(SourceError));

        // Act
        await sut.SwitchAsync(() => successCalls++, e => passedError = e);

        // Assert
        successCalls.ShouldBe(0);
        passedError.ShouldBeSameAs(SourceError);
    }

    [Fact]
    public async Task SwitchAsync_ActionsRunAfterTheResultValueTaskCompletes()
    {
        // Arrange
        var source = new TaskCompletionSource<Result>(TaskCreationOptions.RunContinuationsAsynchronously);
        var successCalls = 0;

        // Act
        var switchTask = new ValueTask<Result>(source.Task).SwitchAsync(() => successCalls++, _ => { });
        var callsBeforeCompletion = successCalls;
        source.SetResult(Result.Success());
        await switchTask;

        // Assert
        callsBeforeCompletion.ShouldBe(0);
        successCalls.ShouldBe(1);
    }

    [Fact]
    public async Task SwitchAsync_ResultValueTaskReturningNull_ThrowsInvalidOperationException()
    {
        // Arrange
        var sut = ValueTask.FromResult<Result>(null!);

        // Act
        var exception = await Record.ExceptionAsync(async () => await sut.SwitchAsync(() => { }, _ => { }));

        // Assert
        exception.ShouldBeOfType<InvalidOperationException>();
    }

    [Fact]
    public async Task SwitchAsync_SuccessActionThrows_PropagatesTheException()
    {
        // Arrange
        var thrown = new InvalidOperationException("success action");
        var sut = ValueTask.FromResult(Result.Success());

        // Act
        var exception = await Record.ExceptionAsync(async () => await sut.SwitchAsync(() => throw thrown, _ => { }));

        // Assert
        exception.ShouldBeSameAs(thrown);
    }

    #endregion

    #region SwitchAsync (ValueTask<Result<T>>, Action<T>, Action<Error>)

    [Fact]
    public void SwitchAsync_ResultOfTValueTaskWithNullSuccessAction_ThrowsArgumentNullExceptionFromTheCall()
    {
        // Arrange
        const Action<int>? SuccessAction = null;

        var sut = ValueTask.FromResult(Result.FromValue(5));

        // Act
        var exception = Record.Exception(() => { _ = sut.SwitchAsync(SuccessAction!, _ => { }); });

        // Assert
        exception.ShouldBeOfType<ArgumentNullException>();
        var argumentNullException = exception as ArgumentNullException;
        argumentNullException.ShouldNotBeNull();
        argumentNullException.ParamName.ShouldBe("ifSuccessAction");
    }

    [Fact]
    public async Task SwitchAsync_SuccessfulResultOfTValueTask_RunsOnlySuccessActionWithTheValue()
    {
        // Arrange
        int? passedValue = null;
        var errorCalls = 0;
        var sut = ValueTask.FromResult(Result.FromValue(5));

        // Act
        await sut.SwitchAsync(x => passedValue = x, _ => errorCalls++);

        // Assert
        passedValue.ShouldBe(5);
        errorCalls.ShouldBe(0);
    }

    [Fact]
    public async Task SwitchAsync_FailedResultOfTValueTask_RunsOnlyErrorActionWithTheError()
    {
        // Arrange
        var successCalls = 0;
        Error? passedError = null;
        var sut = ValueTask.FromResult(Result<int>.FromError(SourceError));

        // Act
        await sut.SwitchAsync(_ => successCalls++, e => passedError = e);

        // Assert
        successCalls.ShouldBe(0);
        passedError.ShouldBeSameAs(SourceError);
    }

    [Fact]
    public async Task SwitchAsync_ResultOfTValueTaskReturningNull_ThrowsInvalidOperationException()
    {
        // Arrange
        var sut = ValueTask.FromResult<Result<int>>(null!);

        // Act
        var exception = await Record.ExceptionAsync(async () => await sut.SwitchAsync(_ => { }, _ => { }));

        // Assert
        exception.ShouldBeOfType<InvalidOperationException>();
    }

    [Fact]
    public async Task SwitchAsync_FailedResultOfTValueTaskWithErrorActionThrowing_PropagatesTheException()
    {
        // Arrange
        var thrown = new InvalidOperationException("error action");
        var sut = ValueTask.FromResult(Result<int>.FromError(SourceError));

        // Act
        var exception = await Record.ExceptionAsync(async () => await sut.SwitchAsync(_ => { }, _ => throw thrown));

        // Assert
        exception.ShouldBeSameAs(thrown);
    }

    #endregion

    #region SwitchAsync overloads and their priority

    [Fact]
    public void SwitchAsync_Overloads_ReturnAValueTaskWithDefaultPriority()
    {
        // Act
        var overloads = OverloadReflectionHelper.ValueTaskPartMethods(typeof(SwitchAsyncExtensions))
            .ToList();

        // Assert
        overloads.Count.ShouldBe(2);
        overloads.ShouldAllBe(m => m.Name == "SwitchAsync"
            && m.ReturnType == typeof(ValueTask)
            && OverloadReflectionHelper.Priority(m) == 0);
    }

    #endregion
}
