// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

namespace Maple.Results.Helpers;

/// <summary>
///     An extension item that holds metadata: values by their keys (<see cref="Metadata" /> and <see cref="InternalMetadata" />).
/// </summary>
internal interface IMetadataErrorExtension
{
    /// <summary>
    ///     The values of the item.
    /// </summary>
    MetadataDictionary Dictionary { get; }
}

/// <summary>
///     An extension item that holds metadata and that the shared code of the two items creates (<see cref="MetadataErrorExtensionHelper" />).
/// </summary>
internal interface IMetadataErrorExtension<TSelf> : IMetadataErrorExtension
    where TSelf : IMetadataErrorExtension<TSelf>
{
    /// <summary>
    ///     Creates an item that holds the <paramref name="dictionary" />, which it does not copy.
    /// </summary>
    static abstract TSelf Create(MetadataDictionary dictionary);
}
