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
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace Maple.Results;

/// <summary>
///     The extension items of an <see cref="Error" />: at most one item of a type, in the order in which they were added.
/// </summary>
/// <remarks>
///     <para>
///         Enumerating the collection gives the items (<see cref="IErrorExtension" />), which is what a package that writes a response needs:
///         it writes the members of each <see cref="IPublicErrorExtension" /> and handles the types that it knows.
///     </para>
///     <para>
///         <see cref="Entries" /> has every entry with the name of its type and its written value, also the unresolved ones: the items that
///         were read from another process and that no code has asked for yet, or whose type this process does not know.
///         <see cref="RawMembers" /> has the members of a problem details object that are not standard members, as they were read.
///     </para>
///     <para>
///         The collection is immutable. Use <see cref="Error.With{T}" /> and <see cref="Error.Without{T}" /> to obtain an error with other
///         items, or an <see cref="ErrorBuilder" /> to change several.
///     </para>
/// </remarks>
public sealed class ErrorExtensionCollection : IEnumerable<IErrorExtension>, IEquatable<ErrorExtensionCollection>
{
    #region consts

    internal static readonly ReadOnlyCollection<ErrorExtensionEntry> EmptyEntries = new([]);

    internal static readonly ImmutableStringDictionary EmptyRawMembers = new(new Dictionary<string, object?>(ImmutableStringDictionary.KeyComparer));

    #endregion

    #region constructors

    /// <summary>
    ///     Initializes a collection with its entries and raw members.
    /// </summary>
    /// <remarks>
    ///     The arguments are trusted: the <see cref="ErrorBuilder" />, which is the only caller, gives read-only instances that are never
    ///     modified, with at most one entry of a type name.
    /// </remarks>
    internal ErrorExtensionCollection(ReadOnlyCollection<ErrorExtensionEntry> entries, ImmutableStringDictionary rawMembers)
    {
        EntryCollection = entries;
        RawMemberDictionary = rawMembers;
    }

    #endregion

    /// <summary>
    ///     The collection without any entry or raw member.
    /// </summary>
    public static ErrorExtensionCollection Empty { get; } = new(EmptyEntries, EmptyRawMembers);

    /// <summary>
    ///     Every entry of the collection, in the order of addition: the items, and the unresolved entries
    ///     (<see cref="ErrorExtensionEntry.IsUnresolved" />).
    /// </summary>
    /// <remarks>
    ///     The list is read-only and cannot be modified, also through a cast. It has at most one entry of a type name.
    /// </remarks>
    public IReadOnlyList<ErrorExtensionEntry> Entries => EntryCollection;

    internal ReadOnlyCollection<ErrorExtensionEntry> EntryCollection { get; }

    internal ImmutableStringDictionary RawMemberDictionary { get; }

    /// <summary>
    ///     The members of a problem details object that are not standard members, as they were read, by their names (never
    ///     <see langword="null" />; empty by default).
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         A reader of problem details keeps the members here, as a response does not tell which item a member belongs to.
    ///         <see cref="TryGet{T}" /> reads a public item from the member that has its name
    ///         (<see cref="IPublicErrorExtension{TSelf}.TryReadValue" />), and <see cref="Metadata" /> from all of them; the members stay here.
    ///         An item that is not public (e.g., <see cref="InternalMetadata" />) is never read from them.
    ///     </para>
    ///     <para>
    ///         An item that is added in the code is not here, but in the <see cref="Entries" />. Adding a public item, or a metadata value,
    ///         removes the member with its name, and removing an item (<see cref="Error.Without{T}" />) removes those that it is read from.
    ///     </para>
    ///     <para>
    ///         The dictionary is read-only and cannot be modified, also through a cast. Names are compared ignoring case, and the stored
    ///         spelling of a name is the one that is enumerated.
    ///     </para>
    /// </remarks>
    public IReadOnlyDictionary<string, object?> RawMembers => RawMemberDictionary;

    /// <summary>
    ///     Determines whether the specified collection has entries of the same type names with the same written values, and equal raw members.
    /// </summary>
    /// <param name="other">The collection to compare with the current instance.</param>
    /// <returns>
    ///     <see langword="true" /> if the specified collection is equal to the current one; otherwise, <see langword="false" />.
    /// </returns>
    /// <remarks>
    ///     <para>
    ///         An item and an unresolved entry are equal when they have the same type name and the same written value, so an error is equal to
    ///         the one that another process reads from it. The written values are compared character by character: two JSON texts that differ
    ///         in white space are not equal. The order of the entries does not matter.
    ///     </para>
    ///     <para>
    ///         Two <see cref="Metadata" /> items, and two <see cref="InternalMetadata" /> items, are compared by their values instead, as
    ///         they hold them as they were given: a value of a type that is not written counts too, and equal values that are written
    ///         differently are equal (e.g., the <see cref="decimal" /> values <c>1.0</c> and <c>1.00</c>). Such an item and an unresolved
    ///         entry are compared by their written values, as any other item.
    ///     </para>
    ///     <para>
    ///         The raw members are compared by the spelling of their names and with the <see cref="object.Equals(object)" /> of their values.
    ///         An item is not equal to the raw members that it would read itself from.
    ///     </para>
    /// </remarks>
    public bool Equals([NotNullWhen(true)] ErrorExtensionCollection? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null)
            return false;

        if (EntryCollection.Count != other.EntryCollection.Count)
            return false;

        // A collection has one entry of a type name, so two collections of the same size are equal when each entry of one is in the other.
        for (var i = 0; i < EntryCollection.Count; i++)
        {
            var entry = EntryCollection[i];
            var otherIndex = IndexOf(other.EntryCollection, entry.TypeName);
            if (otherIndex < 0)
                return false;

            var otherEntry = other.EntryCollection[otherIndex];
            if (!AreEqual(entry, otherEntry))
                return false;
        }

        return DictionaryHelper.Equal(RawMemberDictionary, other.RawMemberDictionary);
    }

    /// <inheritdoc />
    public override bool Equals([NotNullWhen(true)] object? obj)
    {
        return Equals(obj as ErrorExtensionCollection);
    }

    /// <summary>
    ///     Returns an enumerator of the items, in the order of addition. Unresolved entries have no item, so they are not enumerated.
    /// </summary>
    /// <returns>An enumerator of the items.</returns>
    public IEnumerator<IErrorExtension> GetEnumerator()
    {
        for (var i = 0; i < EntryCollection.Count; i++)
        {
            var item = EntryCollection[i].Item;
            if (item is not null)
                yield return item;
        }
    }

    /// <summary>
    ///     Returns a hash code that is consistent with <see cref="Equals(ErrorExtensionCollection)" />: it is built from the type names and the
    ///     written values of the entries and from the raw members, independent of their order. Of an entry of <see cref="Metadata" /> or
    ///     <see cref="InternalMetadata" />, only the type name counts.
    /// </summary>
    /// <returns>A hash code for the current collection.</returns>
    public override int GetHashCode()
    {
        var hashCode = DictionaryHelper.GetHashCode(RawMemberDictionary);
        for (var i = 0; i < EntryCollection.Count; i++)
        {
            var entry = EntryCollection[i];
            hashCode ^= GetHashCode(entry);
        }

        return hashCode;
    }

    /// <summary>
    ///     Returns the name that identifies the item type <typeparamref name="T" /> between .NET processes: the name of the type with its namespace.
    /// </summary>
    /// <typeparam name="T">The type of an extension item.</typeparam>
    /// <returns>
    ///     The name of the type, as <see cref="Type.ToString" /> returns it: e.g., <c>MyApp.Reports.QuotaDetails</c>,
    ///     <c>MyApp.Reports+QuotaDetails</c> for a nested type, and <c>MyApp.Marker`1[System.Int32]</c> for a constructed generic type.
    /// </returns>
    /// <remarks>
    ///     The name has no assembly and no version. A type that is renamed or moved to another namespace gets another name, so an item that was
    ///     written before is no longer found by it.
    /// </remarks>
    public static string GetTypeName<T>()
        where T : class, IErrorExtension<T>
    {
        return TypeNameOf<T>.Value;
    }

    /// <summary>
    ///     Determines whether <see cref="TryGet{T}" /> returns an item of the type <typeparamref name="T" />.
    /// </summary>
    /// <typeparam name="T">The type of the extension item.</typeparam>
    /// <returns><see langword="true" /> if the collection has an item of the type that can be read; otherwise, <see langword="false" />.</returns>
    public bool Has<T>()
        where T : class, IErrorExtension<T>
    {
        return TryGet<T>(out _);
    }

    /// <summary>
    ///     Gets the item of the type <typeparamref name="T" />.
    /// </summary>
    /// <typeparam name="T">The type of the extension item.</typeparam>
    /// <param name="item">The item, or <see langword="null" /> if there is none or it cannot be read.</param>
    /// <returns><see langword="true" /> if the collection has an item of the type; otherwise, <see langword="false" />.</returns>
    /// <remarks>
    ///     <para>The item is looked for in this order:</para>
    ///     <list type="number">
    ///         <item>
    ///             <description>an item that was added in this process: the same instance is returned, and nothing is parsed;</description>
    ///         </item>
    ///         <item>
    ///             <description>
    ///                 an unresolved entry with the name of the type: <see cref="IErrorExtension{TSelf}.TryRead" /> of <typeparamref name="T" />
    ///                 reads its written value. The entry stays unresolved, so keep the item rather than asking for it again;
    ///             </description>
    ///         </item>
    ///         <item>
    ///             <description>
    ///                 the <see cref="RawMembers" />: a public item is read from the member that has its name, with
    ///                 <see cref="IPublicErrorExtension{TSelf}.TryReadValue" /> of <typeparamref name="T" />, and <see cref="Metadata" /> from
    ///                 all of them.
    ///             </description>
    ///         </item>
    ///     </list>
    ///     <para>A value that cannot be read gives <see langword="false" />; this method does not throw for it.</para>
    /// </remarks>
    public bool TryGet<T>([NotNullWhen(true)] out T? item)
        where T : class, IErrorExtension<T>
    {
        return TryFind(EntryCollection, RawMemberDictionary, out item);
    }

    /// <summary>
    ///     Appends the entries to the <paramref name="builder" /> as <c>[ type name = written value, … ]</c> (<c>[]</c> when there is none).
    /// </summary>
    internal void AppendEntries(StringBuilder builder)
    {
        if (EntryCollection.Count == 0)
        {
            builder.Append("[]");
            return;
        }

        builder.Append("[ ");

        for (var i = 0; i < EntryCollection.Count; i++)
        {
            if (i > 0)
                builder.Append(", ");

            var entry = EntryCollection[i];
            builder.Append(entry.TypeName)
                .Append(" = ")
                .Append(entry.Value);
        }

        builder.Append(" ]");
    }

    /// <summary>
    ///     Returns the index of the entry with the specified type name, or <c>-1</c> if there is none.
    /// </summary>
    /// <remarks>
    ///     The names are compared character by character. An error has few entries, so a loop is faster than a lookup table.
    /// </remarks>
    internal static int IndexOf(IReadOnlyList<ErrorExtensionEntry> entries, string typeName)
    {
        for (var i = 0; i < entries.Count; i++)
        {
            if (string.Equals(entries[i].TypeName, typeName, StringComparison.Ordinal))
                return i;
        }

        return -1;
    }

    /// <summary>
    ///     Gets the item of the type <typeparamref name="T" /> from the entries, or reads it from the raw members; see <see cref="TryGet{T}" />.
    /// </summary>
    internal static bool TryFind<T>(IReadOnlyList<ErrorExtensionEntry> entries, IReadOnlyDictionary<string, object?> rawMembers,
        [NotNullWhen(true)] out T? item)
        where T : class, IErrorExtension<T>
    {
        var index = IndexOf(entries, TypeNameOf<T>.Value);
        if (index >= 0)
        {
            var entry = entries[index];
            if (entry.Item is T typed)
            {
                item = typed;
                return true;
            }

            return T.TryRead(entry.Value, out item);
        }

        if (rawMembers.Count == 0)
        {
            item = null;
            return false;
        }

        return T.TryReadRawMembers(rawMembers, out item);
    }

    /// <inheritdoc />
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    #region helper methods

    private static bool AreEqual(ErrorExtensionEntry entry, ErrorExtensionEntry other)
    {
        if (ReferenceEquals(entry, other))
            return true;

        // Two metadata items hold their values as they were given, so the values are compared: the written values leave out a value of a
        // type that is not written. Any other pair is compared by the written values, also a metadata item and an unresolved entry.
        return (entry.Item, other.Item) switch
        {
            (IMetadataErrorExtension item, IMetadataErrorExtension otherItem) => item.Dictionary.HasSameValues(otherItem.Dictionary),
            _ => string.Equals(entry.Value, other.Value, StringComparison.Ordinal)
        };
    }

    private static int GetHashCode(ErrorExtensionEntry entry)
    {
        // An entry of metadata is equal to another one by its values or by its written value (see AreEqual), and equal values may be written
        // differently (e.g., 1.0 and 1.00). No hash code of the content agrees with both, so only the type name is hashed.
        var isMetadata = string.Equals(entry.TypeName, TypeNameOf<Metadata>.Value, StringComparison.Ordinal)
            || string.Equals(entry.TypeName, TypeNameOf<InternalMetadata>.Value, StringComparison.Ordinal);

        return isMetadata
            ? entry.TypeName.GetHashCode()
            : HashCode.Combine(entry.TypeName, entry.Value);
    }

    #endregion

    #region nested types

    /// <summary>
    ///     Keeps the name of the type <typeparamref name="T" />, which is built once.
    /// </summary>
    private static class TypeNameOf<T>
    {
        internal static readonly string Value = typeof(T).ToString();
    }

    #endregion
}
