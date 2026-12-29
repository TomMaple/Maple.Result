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
using Moq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Maple.Results.Tests.Unit.Extensions;

public sealed class IfSuccessTaskAsyncExtensionsUnitTests
{
    #region consts

    private static readonly Error OtherKindError = Error.Failure(ErrorUri.None, "Other kind of task test error");
    private static readonly Error SyncTestError = Error.Failure(ErrorUri.None, "Synchronous delegate test error");
    private static readonly Error ValueFunctionError = Error.Failure(ErrorUri.None, "Value function test error");

    #endregion

    #region IfSuccessAsync (Result, Func<Task>)

    [Fact]
    public async Task IfSuccessAsync_NoResultWithAction_ThrowsException()
    {
        // Arrange
        const Result? Sut = null;

        // Act
        var exception = await Record.ExceptionAsync(() => Sut!.IfSuccessAsync(() => new Task(() => { })));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentNullException>();
        exception.Message.ShouldStartWith("Value cannot be null.");
    }

    [Fact]
    public async Task IfSuccessAsync_SuccessfulResultWithNoAction_ThrowsException()
    {
        // Arrange
        const Func<Task>? ActionAsync = null;

        var sut = Result.Success();

        // Act
        var exception = await Record.ExceptionAsync(() => sut.IfSuccessAsync(ActionAsync!));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentNullException>();
        exception.Message.ShouldStartWith("Value cannot be null.");
    }

    [Fact]
    public async Task IfSuccessAsync_ErrorResultWithNoAction_ThrowsException()
    {
        // Arrange
        const Func<Task>? ActionAsync = null;

        var sut = GetErrorResult();

        // Act
        var exception = await Record.ExceptionAsync(() => sut.IfSuccessAsync(ActionAsync!));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentNullException>();
        exception.Message.ShouldStartWith("Value cannot be null.");
    }

    [Fact]
    public async Task IfSuccessAsync_SuccessfulResultWithAction_CallsAction()
    {
        // Arrange
        var actionMock = new Mock<Func<Task>>();

        var sut = Result.Success();

        // Act
        await sut.IfSuccessAsync(actionMock.Object);

        // Assert
        actionMock.Verify(x => x.Invoke(), Times.Once);
    }

    [Fact]
    public async Task IfSuccessAsync_SuccessfulResultWithAction_ReturnsOriginalResult()
    {
        // Arrange
        var sut = Result.Success();

        // Act
        var result = await sut.IfSuccessAsync(() => Task.CompletedTask);

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<Result>();
        result.IsSuccess.ShouldBeTrue();
        result.ShouldBeSameAs(sut);
    }

    [Fact]
    public async Task IfSuccessAsync_ErrorResultWithAction_DoesNotCallAction()
    {
        // Arrange
        var actionMock = new Mock<Func<Task>>();

        var sut = GetErrorResult();

        // Act
        await sut.IfSuccessAsync(actionMock.Object);

        // Assert
        actionMock.Verify(x => x.Invoke(), Times.Never);
    }

    [Fact]
    public async Task IfSuccessAsync_ErrorResultWithAction_ReturnsOriginalResult()
    {
        // Arrange
        var sut = GetErrorResult();

        // Act
        var result = await sut.IfSuccessAsync(() => Task.CompletedTask);

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<Result>();
        result.IsSuccess.ShouldBeFalse();
        result.Error.ShouldBe(sut.Error);
    }

    #endregion

    #region IfSuccessAsync (Result<T>, Func<T, Task>)

    [Fact]
    public async Task IfSuccessAsync_NoGenericResultWithGenericAction_ThrowsException()
    {
        // Arrange
        const Result<int>? Sut = null;

        // Act
        var exception = await Record.ExceptionAsync(() => Sut!.IfSuccessAsync(_ => Task.CompletedTask));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentNullException>();
        exception.Message.ShouldStartWith("Value cannot be null.");
    }

    [Fact]
    public async Task IfSuccessAsync_SuccessfulGenericResultWithNoGenericAction_ThrowsException()
    {
        // Arrange
        const int InitialValue = 35;
        const Func<int, Task>? ActionAsync = null;

        Result<int> sut = InitialValue;

        // Act
        var exception = await Record.ExceptionAsync(() => sut.IfSuccessAsync(ActionAsync!));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentNullException>();
        exception.Message.ShouldStartWith("Value cannot be null.");
    }

    [Fact]
    public async Task IfSuccessAsync_ErrorGenericResultWithNoGenericAction_ThrowsException()
    {
        // Arrange
        const Func<int, Task>? ActionAsync = null;

        var sut = GetErrorResult<int>();

        // Act
        var exception = await Record.ExceptionAsync(() => sut.IfSuccessAsync(ActionAsync!));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentNullException>();
        exception.Message.ShouldStartWith("Value cannot be null.");
    }

    [Fact]
    public async Task IfSuccessAsync_SuccessfulGenericResultWithGenericAction_CallsAction()
    {
        // Arrange
        const int InitialValue = 35;
        var functionMock = new Mock<Func<int, Task>>();

        Result<int> sut = InitialValue;

        // Act
        await sut.IfSuccessAsync(functionMock.Object);

        // Assert
        functionMock.Verify(x => x.Invoke(InitialValue), Times.Once);
    }

    [Fact]
    public async Task IfSuccessAsync_SuccessfulGenericResultWithGenericAction_ReturnsOriginalValueResult()
    {
        // Arrange
        const int InitialValue = 35;

        Result<int> sut = InitialValue;

        // Act
        var result = await sut.IfSuccessAsync(_ => Task.CompletedTask);

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<Result<int>>();
        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe(InitialValue);
    }

    [Fact]
    public async Task IfSuccessAsync_ErrorGenericResultWithGenericAction_DoesNotCallAction()
    {
        // Arrange
        var functionMock = new Mock<Func<int, Task>>();

        var sut = GetErrorResult<int>();

        // Act
        await sut.IfSuccessAsync(functionMock.Object);

        // Assert
        functionMock.Verify(x => x.Invoke(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task IfSuccessAsync_ErrorGenericResultWithGenericAction_ReturnsOriginalValueResultWithError()
    {
        // Arrange
        var sut = GetErrorResult<int>();

        // Act
        var result = await sut.IfSuccessAsync(_ => Task.CompletedTask);

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<Result<int>>();
        result.IsSuccess.ShouldBeFalse();
        result.Error.ShouldBeSameAs(sut.Error);
    }

    #endregion

    #region IfSuccessAsync (Task<Result>, Func<Task>)

    [Fact]
    public async Task IfSuccessAsync_NoResultTaskWithAction_ThrowsException()
    {
        // Arrange
        const Task<Result>? Sut = null;

        // Act
        var exception = await Record.ExceptionAsync(() => Sut!.IfSuccessAsync(() => new Task(() => { })));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentNullException>();
        exception.Message.ShouldStartWith("Value cannot be null.");
    }

    [Fact]
    public async Task IfSuccessAsync_SuccessfulResultTaskWithNoAction_ThrowsException()
    {
        // Arrange
        const Func<Task>? ActionAsync = null;

        var sut = Task.FromResult(Result.Success());

        // Act
        var exception = await Record.ExceptionAsync(() => sut.IfSuccessAsync(ActionAsync!));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentNullException>();
        exception.Message.ShouldStartWith("Value cannot be null.");
    }

    [Fact]
    public async Task IfSuccessAsync_ErrorResultTaskWithNoAction_ThrowsException()
    {
        // Arrange
        const Func<Task>? ActionAsync = null;

        var sut = Task.FromResult(GetErrorResult());

        // Act
        var exception = await Record.ExceptionAsync(() => sut.IfSuccessAsync(ActionAsync!));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentNullException>();
        exception.Message.ShouldStartWith("Value cannot be null.");
    }

    [Fact]
    public async Task IfSuccessAsync_SuccessfulResultTaskWithAction_CallsAction()
    {
        // Arrange
        var actionMock = new Mock<Func<Task>>();

        var sut = Task.FromResult(Result.Success());

        // Act
        await sut.IfSuccessAsync(actionMock.Object);

        // Assert
        actionMock.Verify(x => x.Invoke(), Times.Once);
    }

    [Fact]
    public async Task IfSuccessAsync_SuccessfulResultTaskWithAction_ReturnsOriginalResult()
    {
        // Arrange
        var initialResult = Result.Success();
        var sut = Task.FromResult(initialResult);

        // Act
        var result = await sut.IfSuccessAsync(() => Task.CompletedTask);

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<Result>();
        result.IsSuccess.ShouldBeTrue();
        result.ShouldBeSameAs(initialResult);
    }

    [Fact]
    public async Task IfSuccessAsync_ErrorResultTaskWithAction_DoesNotCallAction()
    {
        // Arrange
        var actionMock = new Mock<Func<Task>>();

        var sut = Task.FromResult(GetErrorResult());

        // Act
        await sut.IfSuccessAsync(actionMock.Object);

        // Assert
        actionMock.Verify(x => x.Invoke(), Times.Never);
    }

    [Fact]
    public async Task IfSuccessAsync_ErrorResultTaskWithAction_ReturnsOriginalResult()
    {
        // Arrange
        var errorResult = GetErrorResult();
        var sut = Task.FromResult(errorResult);

        // Act
        var result = await sut.IfSuccessAsync(() => Task.CompletedTask);

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<Result>();
        result.IsSuccess.ShouldBeFalse();
        result.Error.ShouldBe(errorResult.Error);
    }

    #endregion

    #region IfSuccessAsync (Task<Result<T>>, Func<T, Task>)

    [Fact]
    public async Task IfSuccessAsync_NoGenericResultTaskWithGenericAction_ThrowsException()
    {
        // Arrange
        const Task<Result<int>>? Sut = null;

        // Act
        var exception = await Record.ExceptionAsync(() => Sut!.IfSuccessAsync(_ => Task.CompletedTask));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentNullException>();
        exception.Message.ShouldStartWith("Value cannot be null.");
    }

    [Fact]
    public async Task IfSuccessAsync_SuccessfulGenericResultTaskWithNoGenericAction_ThrowsException()
    {
        // Arrange
        const int InitialValue = 35;
        const Func<int, Task>? ActionAsync = null;

        var sut = Task.FromResult(Result.FromValue(InitialValue));

        // Act
        var exception = await Record.ExceptionAsync(() => sut.IfSuccessAsync(ActionAsync!));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentNullException>();
        exception.Message.ShouldStartWith("Value cannot be null.");
    }

    [Fact]
    public async Task IfSuccessAsync_ErrorGenericResultTaskWithNoGenericAction_ThrowsException()
    {
        // Arrange
        const Func<int, Task>? ActionAsync = null;

        var sut = Task.FromResult(GetErrorResult<int>());

        // Act
        var exception = await Record.ExceptionAsync(() => sut.IfSuccessAsync(ActionAsync!));

        // Assert
        exception.ShouldNotBeNull();
        exception.ShouldBeOfType<ArgumentNullException>();
        exception.Message.ShouldStartWith("Value cannot be null.");
    }

    [Fact]
    public async Task IfSuccessAsync_SuccessfulGenericResultTaskWithGenericAction_CallsAction()
    {
        // Arrange
        const int InitialValue = 35;
        var functionMock = new Mock<Func<int, Task>>();

        var sut = Task.FromResult(Result.FromValue(InitialValue));

        // Act
        await sut.IfSuccessAsync(functionMock.Object);

        // Assert
        functionMock.Verify(x => x.Invoke(InitialValue), Times.Once);
    }

    [Fact]
    public async Task IfSuccessAsync_SuccessfulGenericResultTaskWithGenericAction_ReturnsOriginalValueResult()
    {
        // Arrange
        const int InitialValue = 35;

        var sut = Task.FromResult(Result.FromValue(InitialValue));

        // Act
        var result = await sut.IfSuccessAsync(_ => Task.CompletedTask);

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<Result<int>>();
        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe(InitialValue);
    }

    [Fact]
    public async Task IfSuccessAsync_ErrorGenericResultTaskWithGenericAction_DoesNotCallAction()
    {
        // Arrange
        var functionMock = new Mock<Func<int, Task>>();

        var sut = Task.FromResult(GetErrorResult<int>());

        // Act
        await sut.IfSuccessAsync(functionMock.Object);

        // Assert
        functionMock.Verify(x => x.Invoke(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task IfSuccessAsync_ErrorGenericResultTaskWithGenericAction_ReturnsOriginalValueResultWithError()
    {
        // Arrange
        var errorResult = GetErrorResult<int>();
        var sut = Task.FromResult(errorResult);

        // Act
        var result = await sut.IfSuccessAsync(_ => Task.CompletedTask);

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeOfType<Result<int>>();
        result.IsSuccess.ShouldBeFalse();
        result.Error.ShouldBeSameAs(errorResult.Error);
    }

    #endregion

    #region helper methods

    private static Result GetErrorResult()
    {
        return Error.Failure(ErrorUri.None, "636d213a-2dc4-4f63-adaf-bbfb80d888ab", "Error title 3");
    }

    private static Result<T> GetErrorResult<T>()
    {
        return Error.Failure(ErrorUri.None, "a3ef9d52-c18d-4707-8ef3-f7e25072224f", "Error title 4");
    }

    #endregion

    #region Task results with synchronous delegates

    // See issue #214.

    [Fact]
    public async Task IfSuccessAsync_SuccessfulResultTaskWithSyncAction_CallsActionAndReturnsResult()
    {
        // Arrange
        var sut = Task.FromResult(Result.Success());
        var called = false;

        // Act
        var result = await sut.IfSuccessAsync(() => { called = true; });

        // Assert
        called.ShouldBeTrue();
        result.IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public async Task IfSuccessAsync_FailedResultTaskWithSyncAction_DoesNotCallAction()
    {
        // Arrange
        var sut = Task.FromResult(Result.FromError(SyncTestError));
        var called = false;

        // Act
        var result = await sut.IfSuccessAsync(() => { called = true; });

        // Assert
        called.ShouldBeFalse();
        result.Error.ShouldBeSameAs(SyncTestError);
    }

    [Fact]
    public async Task IfSuccessAsync_SuccessfulResultOfTTaskWithSyncAction_PassesValueAndReturnsResult()
    {
        // Arrange
        var sut = Task.FromResult(Result.FromValue(5));
        var received = 0;

        // Act
        var result = await sut.IfSuccessAsync(value => { received = value; });

        // Assert
        received.ShouldBe(5);
        result.Value.ShouldBe(5);
    }

    [Fact]
    public async Task IfSuccessAsync_FailedResultOfTTaskWithSyncAction_DoesNotCallAction()
    {
        // Arrange
        var sut = Task.FromResult(Result<int>.FromError(SyncTestError));
        var called = false;

        // Act
        var result = await sut.IfSuccessAsync(_ => { called = true; });

        // Assert
        called.ShouldBeFalse();
        result.Error.ShouldBeSameAs(SyncTestError);
    }

    [Fact]
    public async Task IfSuccessAsync_IncompleteTaskWithSynchronousDelegate_RunsDelegateAfterCompletion()
    {
        // Arrange
        var source = new TaskCompletionSource<Result<int>>();
        var called = false;
        var sut = source.Task;

        // Act
        var task = sut.IfSuccessAsync(_ => { called = true; });
        var calledBeforeCompletion = called;
        source.SetResult(Result.FromValue(5));
        await task;

        // Assert
        calledBeforeCompletion.ShouldBeFalse();
        called.ShouldBeTrue();
    }

    // A function that returns a ValueTask on a Task of a result is awaited by an overload of its own, which returns a Task (#226); so is one that
    // returns a ValueTask with a value (#289).
    [Fact]
    public void IfSuccessAsync_FunctionReturningValueTaskOnTaskResult_IsAnOverloadWithPriorityZero()
    {
        // Act
        var overloads = OverloadReflectionHelper.TaskPartMethods(typeof(IfSuccessAsyncExtensions))
            .Where(m => m.GetParameters()[0].ParameterType is { IsGenericType: true } receiver
                && receiver.GetGenericTypeDefinition() == typeof(Task<>)
                && m.GetParameters()
                    .Where(p => p.ParameterType.Name.StartsWith("Func`", StringComparison.Ordinal))
                    .All(p => OverloadReflectionHelper.IsValueTaskFunction(p.ParameterType))
                && m.GetParameters().Any(p => OverloadReflectionHelper.IsValueTaskFunction(p.ParameterType)))
            .ToList();

        // Assert
        overloads.Count.ShouldBe(4);
        overloads.ShouldAllBe(m => m.Name == "IfSuccessAsync"
            && OverloadReflectionHelper.Priority(m) == 0);
    }

    [Fact]
    public void IfSuccessAsync_OverloadsWithTaskDelegatesOnTaskResults_HavePriorityOne()
    {
        // Act
        var priorities = OverloadReflectionHelper.TaskPartMethods(typeof(IfSuccessAsyncExtensions))
            .Where(m => m.GetParameters()[0].ParameterType is { IsGenericType: true } receiver
                && receiver.GetGenericTypeDefinition() == typeof(Task<>)
                && OverloadReflectionHelper.IsTaskFunction(m.GetParameters()[1].ParameterType))
            .Select(OverloadReflectionHelper.Priority)
            .ToList();

        // Assert
        priorities.Count.ShouldBe(2);
        priorities.ShouldAllBe(p => p == 1);
    }

    [Fact]
    public void IfSuccessAsync_SynchronousOverloadsOnTaskResults_HavePriorityZero()
    {
        // Act
        var priorities = OverloadReflectionHelper.TaskPartMethods(typeof(IfSuccessAsyncExtensions))
            .Where(m => m.GetParameters()[0].ParameterType is { IsGenericType: true } receiver
                && receiver.GetGenericTypeDefinition() == typeof(Task<>)
                && !OverloadReflectionHelper.IsTaskFunction(m.GetParameters()[1].ParameterType)
                && !OverloadReflectionHelper.IsValueTaskFunction(m.GetParameters()[1].ParameterType))
            .Select(OverloadReflectionHelper.Priority)
            .ToList();

        // Assert
        priorities.Count.ShouldBe(2);
        priorities.ShouldAllBe(p => p == 0);
    }

    #endregion

    #region Task results with functions returning a ValueTask

    // A function that returns the other kind of task is awaited, and the receiver decides the kind (#226).

    [Fact]
    public async Task IfSuccessAsync_SuccessfulResultTaskWithValueTaskAction_CallsActionAndReturnsResultUnchanged()
    {
        // Arrange
        var sut = Task.FromResult(Result.Success());
        var called = false;

        // Act
        var result = await sut.IfSuccessAsync(() =>
        {
            called = true;
            return ValueTask.CompletedTask;
        });

        // Assert
        result.IsSuccess.ShouldBeTrue();
        called.ShouldBeTrue();
    }

    [Fact]
    public async Task IfSuccessAsync_FailedResultTaskWithValueTaskAction_DoesNotCallAction()
    {
        // Arrange
        var sut = Task.FromResult(Result.FromError(OtherKindError));
        var called = false;

        // Act
        var result = await sut.IfSuccessAsync(() =>
        {
            called = true;
            return ValueTask.CompletedTask;
        });

        // Assert
        result.Error.ShouldBeSameAs(OtherKindError);
        called.ShouldBeFalse();
    }

    [Fact]
    public async Task IfSuccessAsync_SuccessfulResultOfTTaskWithValueTaskAction_CallsActionAndReturnsResultUnchanged()
    {
        // Arrange
        var sut = Task.FromResult(Result.FromValue(5));
        var passed = 0;

        // Act
        var result = await sut.IfSuccessAsync(x =>
        {
            passed = x;
            return ValueTask.CompletedTask;
        });

        // Assert
        result.Value.ShouldBe(5);
        passed.ShouldBe(5);
    }

    [Fact]
    public async Task IfSuccessAsync_FailedResultOfTTaskWithValueTaskAction_DoesNotCallAction()
    {
        // Arrange
        var sut = Task.FromResult(Result<int>.FromError(OtherKindError));
        var passed = 0;

        // Act
        var result = await sut.IfSuccessAsync(x =>
        {
            passed = x;
            return ValueTask.CompletedTask;
        });

        // Assert
        result.Error.ShouldBeSameAs(OtherKindError);
        passed.ShouldBe(0);
    }

    [Fact]
    public async Task IfSuccessAsync_ValueTaskFunctionOnIncompleteTask_RunsAfterTheResultIsAvailable()
    {
        // Arrange
        var source = new TaskCompletionSource<Result<int>>();
        var called = false;

        // Act
        var task = Run();
        var calledBeforeCompletion = called;
        source.SetResult(Result.FromValue(5));
        await task;

        // Assert
        calledBeforeCompletion.ShouldBeFalse();
        called.ShouldBeTrue();

        async Task Run()
        {
            var sut = source.Task;
            _ = await sut.IfSuccessAsync(x =>
            {
                called = true;
                return ValueTask.CompletedTask;
            });
        }
    }

    #endregion

    #region Task results with functions returning a ValueTask with a value

    // See issue #289. A function that returns a ValueTask<TValue> is awaited, and its value is ignored.

    [Fact]
    public async Task IfSuccessAsync_SuccessfulResultTaskWithValueFunction_CallsFunctionAndReturnsResult()
    {
        // Arrange
        var source = Result.Success();
        var sut = Task.FromResult(source);
        var calls = 0;

        // Act
        var result = await sut.IfSuccessAsync(() => new ValueTask<int>(++calls));

        // Assert
        result.ShouldBeSameAs(source);
        calls.ShouldBe(1);
    }

    [Fact]
    public async Task IfSuccessAsync_FailedResultTaskWithValueFunction_DoesNotCallFunction()
    {
        // Arrange
        var source = Result.FromError(ValueFunctionError);
        var sut = Task.FromResult(source);
        var calls = 0;

        // Act
        var result = await sut.IfSuccessAsync(() => new ValueTask<int>(++calls));

        // Assert
        result.ShouldBeSameAs(source);
        calls.ShouldBe(0);
    }

    [Fact]
    public async Task IfSuccessAsync_ResultTaskWithIncompleteValueFunction_CompletesAfterTheFunction()
    {
        // Arrange
        var source = Result.Success();
        var sut = Task.FromResult(source);
        var gate = new TaskCompletionSource<int>();

        // Act
        var task = sut.IfSuccessAsync(() => new ValueTask<int>(gate.Task));
        var completedBeforeTheFunction = task.IsCompleted;
        gate.SetResult(7);
        var result = await task;

        // Assert
        completedBeforeTheFunction.ShouldBeFalse();
        result.ShouldBeSameAs(source);
    }

    [Fact]
    public async Task IfSuccessAsync_ResultTaskWithFailingValueFunction_ThrowsTheException()
    {
        // Arrange
        var sut = Task.FromResult(Result.Success());

        // Act
        var exception = await Record.ExceptionAsync(()
            => sut.IfSuccessAsync(() => ValueTask.FromException<int>(new FormatException("Value function failed"))));

        // Assert
        exception.ShouldBeOfType<FormatException>();
        var formatException = exception as FormatException;
        formatException.ShouldNotBeNull();
        formatException.Message.ShouldBe("Value function failed");
    }

    [Fact]
    public async Task IfSuccessAsync_SuccessfulResultOfTTaskWithValueFunction_PassesValueAndReturnsResult()
    {
        // Arrange
        var source = Result.FromValue(5);
        var sut = Task.FromResult(source);
        var passed = 0;

        // Act
        var result = await sut.IfSuccessAsync(x =>
        {
            passed = x;
            return new ValueTask<string>("ignored");
        });

        // Assert
        result.ShouldBeSameAs(source);
        passed.ShouldBe(5);
    }

    [Fact]
    public async Task IfSuccessAsync_FailedResultOfTTaskWithValueFunction_DoesNotCallFunction()
    {
        // Arrange
        var source = Result<int>.FromError(ValueFunctionError);
        var sut = Task.FromResult(source);
        var calls = 0;

        // Act
        var result = await sut.IfSuccessAsync(x => new ValueTask<int>(++calls));

        // Assert
        result.ShouldBeSameAs(source);
        calls.ShouldBe(0);
    }

    [Fact]
    public async Task IfSuccessAsync_ResultOfTTaskWithIncompleteValueFunction_CompletesAfterTheFunction()
    {
        // Arrange
        var source = Result.FromValue(5);
        var sut = Task.FromResult(source);
        var gate = new TaskCompletionSource<int>();

        // Act
        var task = sut.IfSuccessAsync(x => new ValueTask<int>(gate.Task));
        var completedBeforeTheFunction = task.IsCompleted;
        gate.SetResult(7);
        var result = await task;

        // Assert
        completedBeforeTheFunction.ShouldBeFalse();
        result.ShouldBeSameAs(source);
    }

    [Fact]
    public async Task IfSuccessAsync_ResultOfTTaskWithFailingValueFunction_ThrowsTheException()
    {
        // Arrange
        var sut = Task.FromResult(Result.FromValue(5));

        // Act
        var exception = await Record.ExceptionAsync(()
            => sut.IfSuccessAsync(x => ValueTask.FromException<int>(new FormatException("Value function failed"))));

        // Assert
        exception.ShouldBeOfType<FormatException>();
        var formatException = exception as FormatException;
        formatException.ShouldNotBeNull();
        formatException.Message.ShouldBe("Value function failed");
    }

    #endregion
}
