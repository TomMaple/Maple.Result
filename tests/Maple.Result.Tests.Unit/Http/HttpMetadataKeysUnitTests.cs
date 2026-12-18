// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Results.Http;

namespace Maple.Results.Tests.Unit.Http;

public class HttpMetadataKeysUnitTests
{
    #region key names

    // The keys are a contract with the other packages of the family and with the clients that read a serialized error.
    [Theory]
    [InlineData(HttpMetadataKeys.HttpRequestError, "httpRequestError")]
    [InlineData(HttpMetadataKeys.HttpStatusCode, "httpStatusCode")]
    [InlineData(HttpMetadataKeys.TraceId, "traceId")]
    public void Key_Name_IsTheNameOfTheFormat(string key, string expected)
    {
        // Act & Assert
        key.ShouldBe(expected);
    }

    #endregion

    #region not reserved

#if PENDING_393 // Waits for the ErrorDetails and Metadata items (#393).
    // The keys are not reserved: the HttpClient package sets them, and the rules are about writing and reading problem details.
    [Theory]
    [InlineData(HttpMetadataKeys.HttpRequestError)]
    [InlineData(HttpMetadataKeys.HttpStatusCode)]
    [InlineData(HttpMetadataKeys.TraceId)]
    public void IsValidMetadataKey_Key_ReturnsTrue(string key)
    {
        // Act
        var result = Error.IsValidMetadataKey(key);

        // Assert
        result.ShouldBeTrue();
    }

    [Theory]
    [InlineData(HttpMetadataKeys.HttpRequestError)]
    [InlineData(HttpMetadataKeys.HttpStatusCode)]
    [InlineData(HttpMetadataKeys.TraceId)]
    public void WithMetadata_Key_AddsTheEntry(string key)
    {
        // Arrange
        var sut = Error.Unavailable(ErrorUri.None, "Test title");

        // Act
        var result = sut.WithMetadata(key, 1);

        // Assert
        result.Metadata.ShouldContainKey(key);
    }
#endif

    #endregion
}
