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
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Maple.Results.Tests.Aot.TestingInfrastructure.Helpers;

/// <summary>
///     The assertions of the scenarios, without a test framework, whose reflection does not work with Native AOT. A failed one throws an
///     <see cref="ExpectationException" /> that names the expression.
/// </summary>
internal static class Expect
{
    internal static void Equal<T>(T expected, T actual, [CallerArgumentExpression(nameof(actual))] string expression = "")
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new ExpectationException($"Expected {expression} to be <{expected}>, but it is <{actual}>.");
    }

    internal static void Throws<TException>(Action action, [CallerArgumentExpression(nameof(action))] string expression = "")
        where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException)
        {
            return;
        }

        throw new ExpectationException($"Expected {expression} to throw {typeof(TException).Name}, but it did not throw.");
    }

    internal static void True([DoesNotReturnIf(false)] bool condition, [CallerArgumentExpression(nameof(condition))] string expression = "")
    {
        if (!condition)
            throw new ExpectationException($"Expected {expression}.");
    }
}
