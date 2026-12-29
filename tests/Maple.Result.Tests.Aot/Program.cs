// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Results.Tests.Aot.TestingInfrastructure.Helpers;
using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Maple.Results.Tests.Aot;

/// <summary>
///     Runs every scenario and prints its outcome; the exit code is the number of the scenarios that failed.
/// </summary>
internal static class Program
{
    private static async Task<int> Main()
    {
        var mode = RuntimeFeature.IsDynamicCodeSupported
            ? "without Native AOT"
            : "with Native AOT";

        Console.WriteLine($"Running {mode}.");

        var scenarios = Scenarios.GetAll();
        var failedCount = 0;
        foreach (var scenario in scenarios)
        {
            var failure = await RunAsync(scenario);
            if (failure is null)
            {
                Console.WriteLine($"PASS {scenario.Name}");
                continue;
            }

            failedCount++;
            Console.WriteLine($"FAIL {scenario.Name}: {failure}");
        }

        Console.WriteLine($"{scenarios.Count} scenarios, {failedCount} failed.");

        return failedCount;
    }

    #region helper methods

    private static async Task<string?> RunAsync(Scenario scenario)
    {
        try
        {
            await scenario.RunAsync();
            return null;
        }
        catch (ExpectationException exception)
        {
            return exception.Message;
        }
        catch (Exception exception)
        {
            return $"Unexpected {exception}";
        }
    }

    #endregion
}
