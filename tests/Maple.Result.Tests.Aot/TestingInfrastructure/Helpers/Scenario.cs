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
using System.Threading.Tasks;

namespace Maple.Results.Tests.Aot.TestingInfrastructure.Helpers;

/// <summary>
///     A use of the public API that has to work in a Native AOT application; it throws when it does not.
/// </summary>
internal sealed record Scenario(string Name, Func<Task> RunAsync)
{
    #region constructors

    internal Scenario(string name, Action run)
        : this(name, () =>
        {
            run();
            return Task.CompletedTask;
        })
    {
    }

    #endregion
}
