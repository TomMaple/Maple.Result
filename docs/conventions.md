# Conventions
This repository follows the shared [conventions](https://github.com/TomMaple/.github/blob/main/conventions.md) of the `Maple.*`
repositories and the [contributing guide](https://github.com/TomMaple/.github/blob/main/CONTRIBUTING.md). This file has only what is specific to this repository,
and wins over both; a shared rule is changed there, not here.

## Git
1. Required checks: `newer-sdk` too. On a pull request without code changes (e.g., only `docs/`) it is skipped, which
   counts as passed. The job `reference` checks the reference pages on every pull request, also on one that changes only
   the documentation.
1. `newer-sdk` builds and tests with the .NET SDK after the one of `build` (now .NET 11), because consumers may compile
   the package with a newer compiler than ours. The test projects compile their snippets (the binding, analyzer and
   code-fix tests) with the Roslyn packages of the version `TestRoslynVersion` (`Directory.Build.props`): 5.0.0 by
   default, the oldest compiler that has to load the analyzers, and the compiler of that SDK in `newer-sdk`
   (`TEST_ROSLYN_VERSION` in `ci.yml`). To run them locally with it, install that SDK and run
   `dotnet test -c Release -p:TestRoslynVersion=5.12.0`, then revert the lock files that it updates. The job
   warns when the compiler of the SDK has another version than `TEST_ROSLYN_VERSION`: raise it with the next feature band
   or major version of the SDK.

## C#
1. A call that compiles but does not do what it looks like (e.g., a task that nobody awaits) is reported by a rule of the
   analyzer project, `src/Maple.Result.Analyzers`. The library has no overload whose only purpose is to turn a call into a
   compile error, and `[Obsolete]` is not used for that.
1. The extension methods of the library are still classic ones, with a `this` parameter. The shared conventions ask for
   extension blocks everywhere, so these methods are still to be migrated.

1. A folder of `src/Maple.Result` is a namespace (e.g., `Http` is `Maple.Results.Http`), except `ErrorExtensions` and its
   `Items`, which only group files: their types are in `Maple.Results`, like `Error`, so that the calling code needs no
   `using` directive. A grouping folder is not named like a type: the tests mirror the folders and their namespaces
   follow them, so a folder `Metadata` would hide the `Metadata` type in the tests.

## Not used, and why
Tools that were considered for this repository and left out, besides those of the shared conventions.

1. `Microsoft.CodeAnalysis.PublicApiAnalyzers` (#254): its API file records signatures only, so it does not show the
   `[OverloadResolutionPriority]` attributes, which decide what a call binds to, and it reports every asynchronous
   overload, as each has the optional parameter `continueOnCapturedContext` (RS0026, RS0027). The package validation
   (see [Releasing](releasing.md#package-validation)) reports a removed or changed member, and the binding tests check
   what calls bind to.
