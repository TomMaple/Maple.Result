// SPDX-License-Identifier: MIT
/*
 * This code is a part of a Maple.Result library project.
 * https://github.com/TomMaple/Maple.Result/
 * Copyright (c) Tom Maple
 *
 * This source code is licensed under the MIT license found in the
 * LICENSE file in the root directory of this source tree.
 */

using Maple.Results.Extensions;
using Maple.Results.Tests.Aot.TestingInfrastructure.Fakes;
using Maple.Results.Tests.Aot.TestingInfrastructure.Helpers;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text.Json;
using System.Threading.Tasks;

namespace Maple.Results.Tests.Aot;

/// <summary>
///     The uses of the public API that have to work in a Native AOT application: the extension items of an error and what they are written
///     as, the chaining methods, and <see cref="Result.Try(Action, Func{Exception, Error})" />. The rules themselves are tested by the unit
///     tests.
/// </summary>
internal static class Scenarios
{
    #region consts

    private static readonly ErrorUri TypeUri = ErrorUri.Tag("tag:example.com,2026:errors:reports/limit-exceeded");

    #endregion

    internal static IReadOnlyList<Scenario> GetAll()
    {
        return
        [
            new Scenario("Reflection-based System.Text.Json is off", CheckReflectionIsOff),
            new Scenario("An error read from its written entries is equal, with the same hash code", CompareRoundTrip),
            new Scenario("Reads the error details from their written entry", ReadErrorDetails),
            new Scenario("Reads the metadata from its written entry", ReadMetadata),
            new Scenario("Reads the internal metadata from its written entry", ReadInternalMetadata),
            new Scenario("Reads an internal item of the application from its written entry", ReadInternalItem),
            new Scenario("Reads a public item of the application from its written entry", ReadPublicItem),
            new Scenario("Reads a public item of the application from a raw member", ReadPublicItemFromRawMember),
            new Scenario("Reads the metadata from a raw member", ReadMetadataFromRawMember),
            new Scenario("Writes and reads the metadata values of registered types", ReadRegisteredTypes),
            new Scenario("Gives the metadata for a response", GetMetadataForResponse),
            new Scenario("Writes an error as a text", WriteErrorAsText),
            new Scenario("Chains results", ChainResults),
            new Scenario("Chains results with a LINQ query", ChainResultsWithLinq),
            new Scenario("Chains results with tasks", ChainResultsWithTasksAsync),
            new Scenario("Chains results with value tasks", ChainResultsWithValueTasksAsync),
            new Scenario("Handles the error of a chain", HandleErrorOfChain),
            new Scenario("Maps an exception to an error with Try", TryFunction),
            new Scenario("Maps an exception to an error with TryAsync", TryFunctionAsync)
        ];
    }

    #region scenarios

    private static void ChainResults()
    {
        // Act
        var actual = Result<int>.FromValue(20)
            .Then(value => value + 1)
            .Then(value => Result<decimal>.FromValue(value * 2m))
            .Match(value => $"{value}", error => error.Title);

        // Assert
        Expect.Equal("42", actual);
    }

    private static void ChainResultsWithLinq()
    {
        // Act
        var actual =
            from first in Result<int>.FromValue(40)
            from second in Result<long>.FromValue(2)
            select first + second;

        // Assert
        Expect.True(actual.TryGetValue(out var sum));
        Expect.Equal(42L, sum);
    }

    private static async Task ChainResultsWithTasksAsync()
    {
        // Act
        var actual = await Result<int>.FromValue(20)
            .ThenAsync(async value =>
            {
                await Task.Yield();
                return value + 1;
            })
            .ThenAsync(value => Task.FromResult(Result<decimal>.FromValue(value * 2m)));

        // Assert
        Expect.True(actual.TryGetValue(out var product));
        Expect.Equal(42m, product);
    }

    private static async Task ChainResultsWithValueTasksAsync()
    {
        // Act
        var actual = await Result<int>.FromValue(20)
            .ThenAsync(value => ValueTask.FromResult(value + 1))
            .ThenAsync(value => ValueTask.FromResult(Result<decimal>.FromValue(value * 2m)));

        // Assert
        Expect.True(actual.TryGetValue(out var product));
        Expect.Equal(42m, product);
    }

    private static void CheckReflectionIsOff()
    {
        Expect.True(!JsonSerializer.IsReflectionEnabledByDefault);
    }

    private static void CompareRoundTrip()
    {
        // Arrange
        var error = CreateError();

        // Act
        var actual = RoundTripHelper.Copy(error);

        // Assert
        Expect.Equal(5, actual.Extensions.Entries.Count);
        Expect.Equal(error, actual);
        Expect.Equal(error.GetHashCode(), actual.GetHashCode());
    }

    private static void GetMetadataForResponse()
    {
        // Arrange
        var metadata = Metadata.Empty
            .With("day", DayOfWeek.Friday)
            .With("limit", 100);

        // Act
        var actual = metadata.GetValue();

        // Assert
        Expect.Equal(2, actual.Count);
        Expect.True(actual.ContainsKey("day"));
        Expect.True(actual.ContainsKey("limit"));
    }

    private static void HandleErrorOfChain()
    {
        // Arrange
        Error? handledError = null;

        // Act
        var actual = Result<int>.FromError(CreateError())
            .Then(value => value + 1)
            .IfError(error => handledError = error)
            .Else(_ => Result<int>.FromValue(42));

        // Assert
        Expect.Equal(TypeUri, handledError?.TypeUri);
        Expect.True(actual.TryGetValue(out var value));
        Expect.Equal(42, value);
    }

    private static void ReadErrorDetails()
    {
        // Arrange
        var sut = RoundTripHelper.Copy(CreateError());

        // Act
        var actual = sut.GetErrorDetails();

        // Assert
        Expect.Equal(1, actual.Count);
        Expect.Equal("/reports/0/name", actual[0].PropertyPointer);
        Expect.Equal("Too many reports.", actual[0].Detail);
        Expect.Equal("errors.reports.count", actual[0].DetailTemplated?.TemplateId);
        // A number is read back without its type, as a long.
        Expect.Equal(101L, actual[0].DetailTemplated?.Parameters?["count"]);
    }

    private static void ReadInternalItem()
    {
        // Arrange
        var sut = RoundTripHelper.Copy(CreateError());

        // Act
        var isRead = sut.TryGet<UpstreamCall>(out var actual);

        // Assert
        Expect.True(isRead);
        Expect.Equal(new UpstreamCall("reports", 503), actual);
    }

    private static void ReadInternalMetadata()
    {
        // Arrange
        var sut = RoundTripHelper.Copy(CreateError());

        // Act
        var isRead = sut.TryGetInternalMetadata<Guid>("requestId", out var actual);

        // Assert
        Expect.True(isRead);
        Expect.Equal(new Guid("5f0c1f6e-6f0b-4d0e-9c39-0d9a6d8f2b11"), actual);
    }

    private static void ReadMetadata()
    {
        // Arrange
        var sut = RoundTripHelper.Copy(CreateError());

        // Act & Assert
        Expect.True(sut.TryGetMetadata<int>("limit", out var limit));
        Expect.Equal(100, limit);
        Expect.True(sut.TryGetMetadata<int?>("limit", out var nullableLimit));
        Expect.Equal(100, nullableLimit);
        Expect.True(sut.TryGetMetadata<decimal>("price", out var price));
        Expect.Equal(9.99m, price);
        Expect.True(sut.TryGetMetadata<string>("plan", out var plan));
        Expect.Equal("basic", plan);
        Expect.True(sut.TryGetMetadata<DateTimeOffset>("resetsAt", out var resetsAt));
        Expect.Equal(new DateTimeOffset(2026, 1, 31, 12, 30, 0, TimeSpan.FromHours(2)), resetsAt);
        Expect.True(sut.TryGetMetadata<DayOfWeek>("day", out var day));
        Expect.Equal(DayOfWeek.Friday, day);
        Expect.True(sut.TryGetMetadata<IReadOnlyList<object?>>("formats", out var formats));
        Expect.Equal(2, formats.Count);
    }

    private static void ReadMetadataFromRawMember()
    {
        // Arrange
        using var document = JsonDocument.Parse("""{ "traceId": "00-abc-01" }""");
        var traceId = document.RootElement
            .GetProperty("traceId")
            .Clone();

        var sut = ErrorBuilder.LimitExceeded(TypeUri, "Cannot generate the report.")
            .SetRawMember("traceId", traceId)
            .Build();

        // Act
        var isRead = sut.TryGetMetadata<string>("traceId", out var actual);

        // Assert
        Expect.True(isRead);
        Expect.Equal("00-abc-01", actual);
    }

    private static void ReadPublicItem()
    {
        // Arrange
        var sut = RoundTripHelper.Copy(CreateError());

        // Act
        var isRead = sut.TryGet<QuotaDetails>(out var actual);

        // Assert
        Expect.True(isRead);
        Expect.Equal(new QuotaDetails(100, 0), actual);
    }

    private static void ReadPublicItemFromRawMember()
    {
        // Arrange
        using var document = JsonDocument.Parse("""{ "quota": { "limit": 100, "remaining": 0 } }""");
        var quota = document.RootElement
            .GetProperty("quota")
            .Clone();

        var sut = ErrorBuilder.LimitExceeded(TypeUri, "Cannot generate the report.")
            .SetRawMember(QuotaDetails.MemberName, quota)
            .Build();

        // Act
        var isRead = sut.TryGet<QuotaDetails>(out var actual);

        // Assert
        Expect.True(isRead);
        Expect.Equal(new QuotaDetails(100, 0), actual);
    }

    private static void ReadRegisteredTypes()
    {
        // Arrange
        var registry = new MetadataTypeRegistry()
            .Register<BigInteger>()
            .Register(AppJsonContext.Default.Money)
            .Register(uri => uri.OriginalString, text => new Uri(text, UriKind.RelativeOrAbsolute));

        var metadata = Metadata.Empty
            .With("count", BigInteger.Pow(10, 30))
            .With("price", new Money(9.99m, "EUR"))
            .With("link", new Uri("https://example.com/plans"));

        // Act
        var isRead = Metadata.TryRead(metadata.Write(registry), registry, out var actual);

        // Assert
        Expect.True(isRead);
        Expect.True(actual is not null);
        Expect.Equal(BigInteger.Pow(10, 30), actual.Values["count"]);
        Expect.Equal(new Money(9.99m, "EUR"), actual.Values["price"]);
        Expect.Equal(new Uri("https://example.com/plans"), actual.Values["link"]);
    }

    private static void TryFunction()
    {
        // Act
        var success = Result.Try(() => int.Parse("42"), MapFormatException);
        var failure = Result.Try(() => int.Parse("no number"), MapFormatException);

        // Assert
        Expect.True(success.TryGetValue(out var value));
        Expect.Equal(42, value);
        Expect.True(failure.TryGetError(out var error));
        Expect.Equal(ErrorCategory.Validation, error.Category);
        Expect.Throws<InvalidOperationException>(() => Result.Try(() => throw new InvalidOperationException(), MapFormatException));
    }

    private static async Task TryFunctionAsync()
    {
        // Act
        var actual = await Result.TryAsync(ParseAsync, MapFormatException);

        // Assert
        Expect.True(actual.TryGetError(out var error));
        Expect.Equal(ErrorCategory.Validation, error.Category);
    }

    private static void WriteErrorAsText()
    {
        // Act
        var actual = CreateError().ToString();

        // Assert
        Expect.True(actual.Contains("Cannot generate the report.", StringComparison.Ordinal));
        Expect.True(actual.Contains(TypeUri.Value, StringComparison.Ordinal));
    }

    #endregion

    #region helper methods

    private static Error CreateError()
    {
        return ErrorBuilder.LimitExceeded(TypeUri, "Cannot generate the report.")
            .WithDetail("The monthly limit of 100 reports has been reached.")
            .WithDetailTemplated("errors.reports.limit", ("limit", 100))
            .WithInstanceUri(ErrorUri.Relative("/reports/42"))
            .AddErrorDetail(ErrorDetail.Pointer("reports", 0, "name"), "Too many reports.", "errors.reports.count", ("count", 101))
            .WithMetadata(
                ("limit", 100),
                ("price", 9.99m),
                ("plan", "basic"),
                ("resetsAt", new DateTimeOffset(2026, 1, 31, 12, 30, 0, TimeSpan.FromHours(2))),
                ("day", DayOfWeek.Friday),
                ("formats", new[] { "pdf", "csv" }))
            .WithInternalMetadata("requestId", new Guid("5f0c1f6e-6f0b-4d0e-9c39-0d9a6d8f2b11"))
            .Set(new UpstreamCall("reports", 503))
            .Set(new QuotaDetails(100, 0))
            .Build();
    }

    private static Error? MapFormatException(Exception exception)
    {
        return exception is FormatException
            ? Error.Validation(ErrorUri.None, "The value is not a number.")
            : null;
    }

    private static async Task<int> ParseAsync()
    {
        await Task.Yield();
        return int.Parse("no number");
    }

    #endregion
}
