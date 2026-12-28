// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Results.Validators;
using System;
using System.Collections.Generic;

namespace Maple.Results;

/// <summary>
///     Extension methods of <see cref="Error" /> and <see cref="ErrorBuilder" /> that read and change the error details of an error: its
///     <see cref="ErrorDetails" /> item.
/// </summary>
public static class ErrorDetailsExtensions
{
    /// <summary>
    ///     The members that read and change the error details of an <see cref="Error" />.
    /// </summary>
    /// <param name="error">The error.</param>
    extension(Error error)
    {
        /// <summary>
        ///     Gets the error details of the error: the occurrences of the error, e.g., one for each property that failed a validation.
        /// </summary>
        /// <returns>
        ///     The error details of the <see cref="ErrorDetails" /> item of the error, in the order in which they were added; an empty list
        ///     if the error has none.
        /// </returns>
        /// <exception cref="ArgumentNullException">If the <paramref name="error" /> is <see langword="null" />.</exception>
        public IReadOnlyList<ErrorDetail> GetErrorDetails()
        {
            ArgumentNullException.ThrowIfNull(error);

            return error.TryGet<ErrorDetails>(out var errorDetails)
                ? errorDetails.Items
                : ErrorDetails.Empty.Items;
        }

        /// <summary>
        ///     Returns a copy of the error with the <paramref name="errorDetail" /> added to its error details.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Each call copies the error and the error details that it has so far. To add several error details, use
        ///         <see cref="Error.ToBuilder" /> and <c>AddErrorDetail()</c>, which adds them in place and builds the error once.
        ///     </para>
        ///     <para>
        ///         The member <c>errors</c> of the <see cref="ErrorExtensionCollection.RawMembers" /> is removed, as the item takes its place. The
        ///         error details that can be read from it are kept, before the new one.
        ///     </para>
        /// </remarks>
        /// <param name="errorDetail">The error detail to add.</param>
        /// <returns>A new error with the error detail at the end of its error details.</returns>
        /// <exception cref="ArgumentNullException">
        ///     If the <paramref name="error" /> or the <paramref name="errorDetail" /> is <see langword="null" />.
        /// </exception>
        public Error WithErrorDetail(ErrorDetail errorDetail)
        {
            ArgumentNullException.ThrowIfNull(error);

            return error.ToBuilder()
                .AddErrorDetail(errorDetail)
                .Build();
        }

        /// <summary>
        ///     Returns a copy of the error with an error detail, created from its parts, added to its error details.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Each call copies the error and the error details that it has so far. To add several error details, use
        ///         <see cref="Error.ToBuilder" /> and <c>AddErrorDetail()</c>, which adds them in place and builds the error once.
        ///     </para>
        ///     <para>
        ///         The member <c>errors</c> of the <see cref="ErrorExtensionCollection.RawMembers" /> is removed, as the item takes its place. The
        ///         error details that can be read from it are kept, before the new one.
        ///     </para>
        /// </remarks>
        /// <param name="propertyPointer">
        ///     The JSON Pointer (RFC 6901) to the part of the request that the error detail is about (e.g., <c>#/email</c>), or
        ///     <see langword="null" />. <see cref="ErrorDetail.Pointer(ReadOnlySpan{object})" /> builds one from its segments.
        /// </param>
        /// <param name="detail">The text that explains the occurrence of the error.</param>
        /// <param name="detailTemplateId">The identifier of the template of the <paramref name="detail" />, or <see langword="null" />.</param>
        /// <param name="detailParameters">The parameters of the template, by their names.</param>
        /// <returns>A new error with the error detail at the end of its error details.</returns>
        /// <exception cref="ArgumentNullException">
        ///     If the <paramref name="error" />, the <paramref name="detail" /> or the name of a parameter is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     If the <paramref name="propertyPointer" /> is not a JSON Pointer, the <paramref name="detail" /> is empty or consists only
        ///     of white space, the <paramref name="detailTemplateId" /> or the name of a parameter is not valid, or
        ///     <paramref name="detailParameters" /> are passed without a <paramref name="detailTemplateId" />.
        /// </exception>
        public Error WithErrorDetail(string? propertyPointer, string detail, string? detailTemplateId = null,
            params ReadOnlySpan<(string Key, object? Value)> detailParameters)
        {
            ArgumentNullException.ThrowIfNull(error);

            var errorDetail = CreateErrorDetail(propertyPointer, detail, detailTemplateId, detailParameters, nameof(propertyPointer), nameof(detail),
                nameof(detailTemplateId), nameof(detailParameters));

            return error.WithErrorDetail(errorDetail);
        }

        /// <summary>
        ///     Returns a copy of the error without error details: without its <see cref="ErrorDetails" /> item.
        /// </summary>
        /// <remarks>
        ///     The member <c>errors</c> of the <see cref="ErrorExtensionCollection.RawMembers" />, which they are read from when there is no
        ///     item, is removed too.
        /// </remarks>
        /// <returns>A new error without error details.</returns>
        /// <exception cref="ArgumentNullException">If the <paramref name="error" /> is <see langword="null" />.</exception>
        public Error WithoutErrorDetails()
        {
            ArgumentNullException.ThrowIfNull(error);

            return error.Without<ErrorDetails>();
        }
    }

    /// <summary>
    ///     The members that change the error details of the error that an <see cref="ErrorBuilder" /> builds.
    /// </summary>
    /// <param name="builder">The builder.</param>
    extension(ErrorBuilder builder)
    {
        /// <summary>
        ///     Adds the <paramref name="errorDetail" /> to the error details.
        /// </summary>
        /// <remarks>
        ///     The member <c>errors</c> of the <see cref="ErrorExtensionCollection.RawMembers" /> is removed, as the item takes its place. The
        ///     error details that can be read from it are kept, before the new one.
        /// </remarks>
        /// <param name="errorDetail">The error detail to add.</param>
        /// <returns>The same builder.</returns>
        /// <exception cref="ArgumentNullException">
        ///     If the <paramref name="builder" /> or the <paramref name="errorDetail" /> is <see langword="null" />.
        /// </exception>
        public ErrorBuilder AddErrorDetail(ErrorDetail errorDetail)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(errorDetail);

            var errorDetails = builder.GetWritable<ErrorDetails>(static current => ErrorDetails.CopyOf(current));
            errorDetails.Add(errorDetail);

            return builder;
        }

        /// <summary>
        ///     Adds an error detail, created from its parts, to the error details.
        /// </summary>
        /// <remarks>
        ///     The member <c>errors</c> of the <see cref="ErrorExtensionCollection.RawMembers" /> is removed, as the item takes its place. The
        ///     error details that can be read from it are kept, before the new one.
        /// </remarks>
        /// <param name="propertyPointer">
        ///     The JSON Pointer (RFC 6901) to the part of the request that the error detail is about (e.g., <c>#/email</c>), or
        ///     <see langword="null" />. <see cref="ErrorDetail.Pointer(ReadOnlySpan{object})" /> builds one from its segments.
        /// </param>
        /// <param name="detail">The text that explains the occurrence of the error.</param>
        /// <param name="detailTemplateId">The identifier of the template of the <paramref name="detail" />, or <see langword="null" />.</param>
        /// <param name="detailParameters">The parameters of the template, by their names.</param>
        /// <returns>The same builder.</returns>
        /// <exception cref="ArgumentNullException">
        ///     If the <paramref name="builder" />, the <paramref name="detail" /> or the name of a parameter is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     If the <paramref name="propertyPointer" /> is not a JSON Pointer, the <paramref name="detail" /> is empty or consists only
        ///     of white space, the <paramref name="detailTemplateId" /> or the name of a parameter is not valid, or
        ///     <paramref name="detailParameters" /> are passed without a <paramref name="detailTemplateId" />.
        /// </exception>
        public ErrorBuilder AddErrorDetail(string? propertyPointer, string detail, string? detailTemplateId = null,
            params ReadOnlySpan<(string Key, object? Value)> detailParameters)
        {
            ArgumentNullException.ThrowIfNull(builder);

            var errorDetail = CreateErrorDetail(propertyPointer, detail, detailTemplateId, detailParameters, nameof(propertyPointer), nameof(detail),
                nameof(detailTemplateId), nameof(detailParameters));

            return builder.AddErrorDetail(errorDetail);
        }

        /// <summary>
        ///     Removes the error details: the <see cref="ErrorDetails" /> item.
        /// </summary>
        /// <remarks>
        ///     The member <c>errors</c> of the <see cref="ErrorExtensionCollection.RawMembers" />, which they are read from when there is no
        ///     item, is removed too.
        /// </remarks>
        /// <returns>The same builder.</returns>
        /// <exception cref="ArgumentNullException">If the <paramref name="builder" /> is <see langword="null" />.</exception>
        public ErrorBuilder WithoutErrorDetails()
        {
            ArgumentNullException.ThrowIfNull(builder);

            return builder.Remove<ErrorDetails>();
        }
    }

    #region helper methods

    private static ErrorDetail CreateErrorDetail(string? propertyPointer, string detail, string? detailTemplateId,
        ReadOnlySpan<(string Key, object? Value)> detailParameters, string propertyPointerParameterName, string detailParameterName,
        string detailTemplateIdParameterName, string detailParametersParameterName)
    {
        // The constructor of ErrorDetail validates them too, but it names its own parameters (PropertyPointer, Detail) in the exception.
        JsonPointerValidator.Validate(propertyPointer, propertyPointerParameterName);
        ErrorDetail.ValidateDetail(detail, detailParameterName);

        var detailTemplated = TemplatedMessage.CreateOptional(detailTemplateId, detailParameters, detailTemplateIdParameterName,
            detailParametersParameterName);

        return new ErrorDetail(propertyPointer, detail, detailTemplated);
    }

    #endregion
}
