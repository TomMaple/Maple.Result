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

// The members that the shared code of the two metadata items uses (MetadataItemHelper).
public sealed partial class InternalMetadata : IMetadataItem<InternalMetadata>
{
    MetadataDictionary IMetadataItem<InternalMetadata>.Dictionary => _values;

    static InternalMetadata IMetadataItem<InternalMetadata>.Create(MetadataDictionary values)
    {
        return new InternalMetadata(values);
    }
}
