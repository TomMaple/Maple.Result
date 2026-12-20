// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Results.Helpers;

namespace Maple.Results;

// The implementations of the members that the internal interface IMetadataErrorExtension<TSelf> defines, which the shared code of the
// two metadata items uses (MetadataErrorExtensionHelper).
public sealed partial class InternalMetadata : IMetadataErrorExtension<InternalMetadata>
{
    MetadataDictionary IMetadataErrorExtension.Dictionary => _values;

    static InternalMetadata IMetadataErrorExtension<InternalMetadata>.Create(MetadataDictionary dictionary)
    {
        return new InternalMetadata(dictionary);
    }
}
