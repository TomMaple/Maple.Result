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
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Maple.Results;

// The implementations of the members that the internal interfaces define: those of IMetadataErrorExtension<TSelf>, which the shared
// code of the two metadata items uses (MetadataErrorExtensionHelper), and the internal members of IErrorExtension<TSelf>.
public sealed partial class Metadata : IMetadataErrorExtension<Metadata>
{
    MetadataDictionary IMetadataErrorExtension.Dictionary => _values;

    // The item takes the place of no raw member: only its values do, each of the member with the name of its key
    // (MetadataErrorExtensionHelper). Removing every raw member would also remove the other items that are read from them.
    static string? IErrorExtension<Metadata>.RawMemberName => null;

    // The metadata of an error that was read from a response is every raw member: a package that writes problem details writes each
    // value under its key, so no member has the name of the item.
    static bool IErrorExtension<Metadata>.ReadsRawMember(string name)
    {
        return true;
    }

    static bool IErrorExtension<Metadata>.TryReadRawMembers(IReadOnlyDictionary<string, object?> members, [NotNullWhen(true)] out Metadata? item)
    {
        return TryReadValue(members, out item);
    }

    static Metadata IMetadataErrorExtension<Metadata>.Create(MetadataDictionary dictionary)
    {
        return new Metadata(dictionary);
    }
}
