# Conventions
This repository follows the shared [conventions](https://github.com/TomMaple/.github/blob/main/conventions.md) of the `Maple.*`
repositories and the [contributing guide](https://github.com/TomMaple/.github/blob/main/CONTRIBUTING.md). This file has only what is specific to this repository,
and wins over both; a shared rule is changed there, not here.

## Git
1. Required checks: `native-aot` and `newer-sdk` too. On a pull request without code changes (e.g., only `docs/`) they are
   skipped, which counts as passed. The job `reference` checks the reference pages on every pull request, also on one that
   changes only the documentation.
1. `native-aot` publishes the application `tests/Maple.Result.Tests.Aot` with Native AOT and runs it. It fails on a trim or
   AOT warning in any code of the library, also in code that the application does not call, and on a scenario that fails.
1. `build`, `native-aot`, *Draft release* and *Publish* build with the latest .NET 10 SDK, installed in a folder of its own,
   so that a newer SDK of the runner does not build instead.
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
1. Formatting: the rules are in `.editorconfig` and in the shared conventions. The job `build` checks them in three steps,
   which also run before opening a pull request:

   | Command | Checks |
   | --- | --- |
   | `dotnet format --verify-no-changes` | Indentation, spaces, `using` directives and the code style rules of .NET |
   | `python .github/scripts/check_formatting.py` | What no tool knows: lines up to 160 characters; `&&`, `\|\|`, a `??` chain and `?? throw` at the start of a line; the `=>` of a method on a new line; no empty line before the `return` of a block of two one-line statements; no `(await …).Member`; in `src`, simple arguments and initializer values |
   | `dotnet jb cleanupcode` (see below) | What ReSharper applies: the wrapping (e.g., one operand of `?:` per line), and the empty line after a statement that spans several lines |

   ReSharper reformats the files, so commit first and look at the difference. Its version is in `.config/dotnet-tools.json`;
   `dotnet tool restore` installs it:

   ```shell
   dotnet jb cleanupcode Maple.Result.slnx --profile="Built-in: Reformat Code" --include="**/*.cs"
   ```

   The profile is *Reformat Code*, not *Full Cleanup*, which reorders the members against the shared conventions. It does not
   add braces: run `dotnet format` after it.
1. Left to the review, as no step checks them: the chained calls in `src`, the empty line before the control-flow statement
   of a longer block and after the guards, and the regions with the order of the members.

## Tests
1. `tests/Maple.Result.Tests.Aot` is a console application without a test framework, so `dotnet test` does not run it. A
   feature that could behave differently with Native AOT (e.g., one that uses JSON, generic type arguments or the names of types)
   gets a scenario in `Scenarios.cs`; the rules themselves stay in the unit tests. To run it as CI does (Native AOT needs
   the [prerequisites](https://learn.microsoft.com/dotnet/core/deploying/native-aot/#prerequisites) of the platform), or
   quickly without Native AOT:

   ```shell
   dotnet publish tests/Maple.Result.Tests.Aot -c Release -o artifacts/aot && artifacts/aot/Maple.Result.Tests.Aot
   dotnet run --project tests/Maple.Result.Tests.Aot
   ```

   Publish without `-r`: it would also apply to the analyzer projects, and change their lock files.

## Not used, and why
Tools that were considered for this repository and left out, besides those of the shared conventions.

1. `Microsoft.CodeAnalysis.PublicApiAnalyzers` (#254): its API file records signatures only, so it does not show the
   `[OverloadResolutionPriority]` attributes, which decide what a call binds to, and it reports every asynchronous
   overload, as each has the optional parameter `continueOnCapturedContext` (RS0026, RS0027). The package validation
   (see [Releasing](releasing.md#package-validation)) reports a removed or changed member, and the binding tests check
   what calls bind to.
