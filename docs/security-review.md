# Security review
The review of this package, its repository and its releases against the common lists of weaknesses and security guides, before version 3.0.0 (December 2026). To report a vulnerability, follow the [security policy](https://github.com/TomMaple/.github/blob/main/SECURITY.md).

Each entry is **not applicable** (why), **covered** (how) or a **finding**.

## Contents
* [What the package does with input](#what-the-package-does-with-input)
* [Findings](#findings)
* [CWE Top 25](#cwe-top-25)
* [Weaknesses in the use of resources](#weaknesses-in-the-use-of-resources)
* [OWASP Top 10](#owasp-top-10)
* [OWASP API Security Top 10](#owasp-api-security-top-10)
* [OWASP Top 10 CI/CD Security Risks](#owasp-top-10-cicd-security-risks)
* [OSPS Baseline](#osps-baseline)
* [SLSA](#slsa)
* [NuGet security best practices](#nuget-security-best-practices)
* [The standards](#the-standards)
* [System.Text.Json](#systemtextjson)
* [.NET rules and guidelines](#net-rules-and-guidelines)
* [Accepted risks](#accepted-risks)

## What the package does with input
The library has no network, file, process, database or native code, and one global setting (`ResultConfiguration`). It does not receive anything itself: other packages and the application pass it what they received.

| Input | Read by | Trust |
| --- | --- | --- |
| The type, the instance, the pointers and the templates of a response | `ErrorUri.Parse` and `TryParse`, `ErrorDetail.IsValidPointer`, `TemplatedMessage.TryCreate` | None: any service can send them |
| The other members of a response | `TryReadValue` of the extension items, `GetMetadata`, `TryGetMetadata` | None |
| The text of an item from another .NET process | `TryRead` of the extension items | Written by this package, but it may be damaged |

The readers of the items have one contract: a value that is not valid is left out, or makes the item unreadable, and nothing throws. The title, the detail and the other texts are kept as they are.

The analyzers and their code fixes run in the compiler and the editor of the projects that use the package. They read only the code that is compiled, and the rules for analyzers (`EnforceExtendedAnalyzerRules`) forbid them files, the environment and other processes.

## Findings
| # | Finding | Severity | Status |
| --- | --- | --- | --- |
| 1 | [No advice for the texts of another service](#1-no-advice-for-the-texts-of-another-service) | Low | Fixed in [#446](https://github.com/TomMaple/Maple.Result/pull/446) |
| 2 | [The analyzers could not be reproduced](#2-the-analyzers-could-not-be-reproduced) | Low | Fixed in [#449](https://github.com/TomMaple/Maple.Result/pull/449) |
| 3 | [The symbol package had no attestation](#3-the-symbol-package-had-no-attestation) | Low | Fixed in [#452](https://github.com/TomMaple/Maple.Result/pull/452), from the release after `3.0.0-rc.7` |
| 4 | [Missing documentation of the project](#4-missing-documentation-of-the-project) | Low | Fixed in [TomMaple/.github#9](https://github.com/TomMaple/.github/pull/9) and [#450](https://github.com/TomMaple/Maple.Result/pull/450) |
| 5 | [The prefix of the package is not reserved](#5-the-prefix-of-the-package-is-not-reserved) | Low | Open: [#453](https://github.com/TomMaple/Maple.Result/issues/453) |

### 1. No advice for the texts of another service
An error that was read from a response holds texts that another service wrote, and no guide said what follows from it:

* **In a log** ([CWE-117](https://cwe.mitre.org/data/definitions/117.html)): `Error.ToString()` writes a line break in a title as it is, so another service could make one entry of a plain text log look like two.
* **In a response** ([CWE-200](https://cwe.mitre.org/data/definitions/200.html)): an error that is returned as it is passes on the texts and every raw member of the other service (e.g., the name of a host).

The library does not escape or remove these texts, as it cannot know where they will be shown. Now the guide has the section [Errors of other services](guides/errors.md#errors-of-other-services).

### 2. The analyzers could not be reproduced
The assemblies of the analyzer and of the code fixes had the path of the build folder in them, so a build of the same commit in another folder gave different files, and nobody could compare all of a release with a build of their own. Now two builds in different folders give the same files, with the same version of the .NET SDK, and CI checks that the package does not contain the folder. The packages themselves still differ, as an archive has the dates of its files.

### 3. The symbol package had no attestation
A release has two packages, and only the `.nupkg` had a signed attestation of where it was built. Now *Publish* attests the `.snupkg` as well.

### 4. Missing documentation of the project
Nothing said who has access to what, how a dependency is selected, or how a user can verify a release, and the contributing guide referred to an SDK version that no repository has. See the [governance](https://github.com/TomMaple/.github/blob/main/GOVERNANCE.md), the [dependencies](https://github.com/TomMaple/.github/blob/main/CONTRIBUTING.md#dependencies) and [Verifying a release](../README.md#verifying-a-release).

### 5. The prefix of the package is not reserved
Anyone can publish a package whose name starts with `Maple.` on nuget.org, so a name does not show who owns a package. Only the owner of the account can request a [reservation](https://learn.microsoft.com/nuget/nuget-org/id-prefix-reservation), and nuget.org may refuse a prefix that is too common. Until then, the owner on the page of the package is what to check: [Tom.Maple](https://www.nuget.org/profiles/Tom.Maple).

## CWE Top 25
The [2026 edition](https://cwe.mitre.org/top25/archive/2026/2026_cwe_top25.html).

| Weakness | Result |
| --- | --- |
| [CWE-20](https://cwe.mitre.org/data/definitions/20.html) Improper input validation | **Covered:** a *URI*, a pointer, a name and a category are checked when an error is built, and each has a check that does not throw for the values of a response. A *URI* cannot have a line break or another control character. |
| [CWE-502](https://cwe.mitre.org/data/definitions/502.html) Deserialization of untrusted data | **Covered:** `JsonDocument` reads the JSON. The name of a type in the input is only compared with the names of the built-in and the registered types, and never turned into a type; a value of any other type stays a text ([UnresolvedMetadataValue](Reference/UnresolvedMetadataValue/UnresolvedMetadataValue.md)). |
| [CWE-200](https://cwe.mitre.org/data/definitions/200.html) Exposure of sensitive information | **Finding 1**, fixed. Otherwise covered: an item is internal unless its type says that it is public ([design decisions](design-decisions.md#typed-extension-items-not-a-bag-of-values)), and `Result.Try` needs a function that makes the error, so the message of an exception is never copied into it. |
| [CWE-79](https://cwe.mitre.org/data/definitions/79.html) Cross-site scripting | **Covered:** the package writes no HTML. The guide says to encode a text for the place where it is shown, and to check the scheme of a *URI* before it becomes a link ([Errors of other services](guides/errors.md#errors-of-other-services)). |
| [CWE-77](https://cwe.mitre.org/data/definitions/77.html), [CWE-78](https://cwe.mitre.org/data/definitions/78.html), [CWE-89](https://cwe.mitre.org/data/definitions/89.html), [CWE-94](https://cwe.mitre.org/data/definitions/94.html) Injection of commands, SQL or code | **Not applicable** to the library, which builds none of them. For the workflows, see [CICD-SEC-4](#owasp-top-10-cicd-security-risks). |
| [CWE-121](https://cwe.mitre.org/data/definitions/121.html), [CWE-122](https://cwe.mitre.org/data/definitions/122.html), [CWE-125](https://cwe.mitre.org/data/definitions/125.html), [CWE-416](https://cwe.mitre.org/data/definitions/416.html), [CWE-787](https://cwe.mitre.org/data/definitions/787.html) Memory safety | **Not applicable:** managed code, without `unsafe` and without native calls. |
| [CWE-22](https://cwe.mitre.org/data/definitions/22.html), [CWE-98](https://cwe.mitre.org/data/definitions/98.html), [CWE-434](https://cwe.mitre.org/data/definitions/434.html), [CWE-918](https://cwe.mitre.org/data/definitions/918.html) Paths, file inclusion, uploads, server-side requests | **Not applicable:** no files and no requests. A *URI* is stored and compared, never opened. |
| [CWE-269](https://cwe.mitre.org/data/definitions/269.html), [CWE-284](https://cwe.mitre.org/data/definitions/284.html), [CWE-287](https://cwe.mitre.org/data/definitions/287.html), [CWE-288](https://cwe.mitre.org/data/definitions/288.html), [CWE-306](https://cwe.mitre.org/data/definitions/306.html), [CWE-693](https://cwe.mitre.org/data/definitions/693.html), [CWE-862](https://cwe.mitre.org/data/definitions/862.html), [CWE-863](https://cwe.mitre.org/data/definitions/863.html) Authentication, authorization and protection mechanisms | **Not applicable:** the package knows no users, permissions or protected resources. `Unauthenticated` and `PermissionDenied` are categories that the application chooses. |

## Weaknesses in the use of resources
Most of these are not in the Top 25, but they are the usual ones of a library that reads input. Measured with about 40 kinds of hostile input of 1 and 4 MB (e.g., many names, invalid Unicode, long numbers, deep nesting, malformed *URI*s): the time grows about in step with the size, by up to about 85 ms per MB, except for the two cases named below.

| Weakness | Result |
| --- | --- |
| [CWE-400](https://cwe.mitre.org/data/definitions/400.html) Uncontrolled resource consumption | **Covered:** invalid Unicode is found before a text is read, so no exception is thrown for each value. For the text of an item with registered types, see the [accepted risks](#accepted-risks). |
| [CWE-407](https://cwe.mitre.org/data/definitions/407.html) Inefficient algorithmic complexity | **Covered:** 16,384 names with the same simple hash code are read as fast as others, as the dictionaries of .NET change to a randomized hash code. The parser of `System.Text.Json` is slower for deep nesting: 1 MB of an item’s text that is nested almost 1,000 levels deep, where the parser stops, takes about 150 ms. |
| [CWE-674](https://cwe.mitre.org/data/definitions/674.html) Uncontrolled recursion | **Covered:** a value is read, written and compared up to 64 levels deep, also a list that holds itself. |
| [CWE-770](https://cwe.mitre.org/data/definitions/770.html) Allocation of resources without limits | **Covered:** the memory is in proportion to the size of the input, never to a number in it. The factor is high for tiny objects: reading 1 MB of `{"a":1}` allocates about 90 MB. The size of the input is limited by the code that receives it (e.g., `MaxErrorContentSize` of `Maple.Result.Extensions.HttpClient`). |
| [CWE-1333](https://cwe.mitre.org/data/definitions/1333.html) Inefficient regular expression complexity | **Covered:** every expression uses the engine that does not backtrack (`RegexOptions.NonBacktracking`), and takes linear time for any input ([design decisions](design-decisions.md#no-maximum-length-in-erroruri)). |

## OWASP Top 10
The [2025 edition](https://owasp.org/Top10/2025/).

| Risk | Result |
| --- | --- |
| A01 Broken Access Control | **Not applicable:** no access decisions. |
| A02 Security Misconfiguration | **Not applicable:** the only setting chooses the thread of a continuation. For the repository, see [CICD-SEC-7](#owasp-top-10-cicd-security-risks). |
| A03 Software Supply Chain Failures | **Covered:** the package has no dependencies; see [CICD-SEC-3](#owasp-top-10-cicd-security-risks). |
| A04 Cryptographic Failures | **Not applicable:** no cryptography. An error is not a place for secrets, as the guide says ([Internal metadata](guides/errors.md#internal-metadata)). |
| A05 Injection | **Covered:** see CWE-79 and CWE-94 above. The digits of a number are written into the JSON as they are, but they come only from a parsed number. |
| A06 Insecure Design | **Covered:** an error is immutable, an item is internal unless its type is public, and every check of a value of a response has a form that does not throw. |
| A07 Authentication Failures | **Not applicable:** no authentication. |
| A08 Software or Data Integrity Failures | **Covered:** see CWE-502 above and [CICD-SEC-9](#owasp-top-10-cicd-security-risks). |
| A09 Security Logging and Alerting Failures | **Finding 1**, fixed. The package itself does not log. |
| A10 Mishandling of Exceptional Conditions | **Covered:** an error is read and written while a failure is handled, so an exception of a function of the application that converts a metadata value (e.g., a converter) leaves out the value and does not replace the failure. `Result.Try` does not map a cancellation, unless the caller asks for it. |

## OWASP API Security Top 10
The [2023 edition](https://owasp.org/API-Security/editions/2023/en/0x11-t10/). The package sends and receives nothing itself, but it holds what other packages read from a response and write to one.

| Risk | Result |
| --- | --- |
| API3 Broken Object Property Level Authorization | **Finding 1**, fixed: the raw members of another service are public metadata. Otherwise covered: an internal item is never written to a response. |
| API4 Unrestricted Resource Consumption | **Covered:** see [Weaknesses in the use of resources](#weaknesses-in-the-use-of-resources). |
| API10 Unsafe Consumption of APIs | **Finding 1**, fixed. Otherwise covered by the validation above. |
| API1, API2, API5 Authorization and authentication | **Not applicable:** no users and no objects of users. |
| API6, API7, API8, API9 Business flows, server-side requests, configuration, inventory | **Not applicable:** the package has no endpoint. |

## OWASP Top 10 CI/CD Security Risks
The [list](https://owasp.org/www-project-top-10-ci-cd-security-risks/), checked against the workflows and the settings of the repository. OpenSSF Scorecard and *zizmor* check the workflows continuously.

| Risk | Result |
| --- | --- |
| CICD-SEC-1 Insufficient flow control | **Covered:** `main` takes only pull requests with signed commits and the required checks, without a bypass; only an administrator creates a `v*` tag. See the [accepted risks](#accepted-risks) for the approvals. |
| CICD-SEC-2 Identity and access management | **Covered:** one maintainer, no other collaborator, no deploy key and no webhook. |
| CICD-SEC-3 Dependency chain abuse | **Covered:** actions are pinned to a commit SHA, which the repository enforces; packages are restored in locked mode with their hashes; Dependabot waits 7 days before it proposes a version. The library has no lock file, as its only package is the one that the SDK adds for Native AOT. |
| CICD-SEC-4 Poisoned pipeline execution | **Covered:** no `pull_request_target`; a pull request of a fork gets a read-only token and no secret; values from outside reach a script as environment variables, never as part of its text. |
| CICD-SEC-5 Pipeline-based access controls | **Covered:** each job names its own permissions, and gets none, or only reading in the workflow of Scorecard, by default. Only the job `publish` can publish, in an environment that is limited to `v*` tags, and it builds nothing. |
| CICD-SEC-6 Credential hygiene | **Covered:** NuGet trusted publishing, so no API key is stored; the token is not left in the checkout; push protection for secrets is on. |
| CICD-SEC-7 System configuration | **Covered:** the default token is read-only, and only the listed actions may run. |
| CICD-SEC-8 Third-party services | **Covered:** five third-party actions are allowed, none of them in a job that can publish the package, except the login of NuGet itself. |
| CICD-SEC-9 Artifact integrity | **Covered:** the package has a signed provenance attestation, and a run that is repeated never replaces a published package. The job that builds it restores no package of the tests, and the package is published only when it has the same files as the tested one. |
| CICD-SEC-10 Logging and visibility | **Covered** by the logs of GitHub Actions and the audit log of GitHub. |

## OSPS Baseline
The [Open Source Project Security Baseline](https://baseline.openssf.org/versions/2026-08-28) of the OpenSSF, version 2026.08.28. The goal is **level 2**, although the baseline asks for it only from two maintainers on. Level 3 is for projects with a large number of users, and part of it does not fit a project with one maintainer.

| Level 1 | Result |
| --- | --- |
| Access control (`AC-01.01`–`AC-03.02`) | **Covered:** the account of the only collaborator has two-factor authentication; `main` takes only pull requests, and nobody can delete it. |
| Build and release (`BR-01.01`–`BR-07.01`) | **Covered:** see [CICD-SEC-4 and CICD-SEC-6](#owasp-top-10-cicd-security-risks); GitHub and nuget.org are reached over HTTPS. |
| Documentation (`DO-01.01`, `DO-02.01`) | **Covered:** the [guides](guides), and how to report a bug in the [contributing guide](https://github.com/TomMaple/.github/blob/main/CONTRIBUTING.md). |
| Governance (`GV-02.01`, `GV-03.01`) | **Covered:** public issues and discussions, and the contributing guide. |
| Legal (`LE-02.01`–`LE-03.02`) | **Covered:** the MIT license, in the repository and in the package. |
| Quality (`QA-01.01`–`QA-05.02`) | **Covered:** a public repository with its history; the dependencies are in the project files; the README lists the [related packages](../README.md#related-packages); the only binary file is the icon. |
| Vulnerabilities (`VM-02.01`) | **Covered:** the [security policy](https://github.com/TomMaple/.github/blob/main/SECURITY.md). |

| Level 2 | Result |
| --- | --- |
| `AC-04.01` Default permissions | **Covered:** the default token is read-only. |
| `BR-02.01`, `BR-04.01` Version and notes of a release | **Covered:** a tag for each version, which only an administrator can create or move, and notes made from the commits. |
| `BR-05.01` Standard tools for dependencies | **Covered:** NuGet, with lock files. |
| `BR-06.01` Signed releases | **Covered** for the `.nupkg`, and for the `.snupkg` since finding 3. |
| `DO-06.01`, `DO-07.01` Dependencies and build instructions | **Covered** since finding 4. |
| `GV-01.01`, `GV-01.02` Members and roles | **Covered** since finding 4. |
| `GV-03.02` Requirements for contributions | **Covered:** the contributing guide and the [conventions](https://github.com/TomMaple/.github/blob/main/conventions.md). |
| `LE-01.01` Right to contribute | **Covered** by the terms of GitHub, which the baseline accepts: a contribution has the license of the repository. |
| `QA-03.01`, `QA-06.01` Checks and tests before a merge | **Covered:** both are required, without a bypass. |
| `SA-01.01`, `SA-02.01` Design and interfaces | **Covered:** the [design decisions](design-decisions.md), [what the package does with input](#what-the-package-does-with-input) and the [reference](Reference). |
| `SA-03.01` Security assessment | **Covered** by this review. |
| `VM-01.01`, `VM-03.01`, `VM-04.01` Handling of vulnerabilities | **Covered:** the security policy has the times and the private way to report, and an advisory is published with each fix. There was none so far. |

**Level 3** is not a goal. The instructions to verify a release (`DO-03.01`, `DO-03.02`) are there because they are useful to every user. Among what is missing: an approval by a second person (`QA-07.01`, see the [accepted risks](#accepted-risks)), a list of the components in each release (*SBOM*, `QA-02.02`; the package has no dependencies), and written policies for secrets (`BR-07.02`) and for the findings of the scanners (`VM-05.01`, `VM-06.01`).

## SLSA
The build track of [SLSA 1.2](https://slsa.dev/spec/v1.2/), which says how far a user can trust where a package was built.

| Level | Result |
| --- | --- |
| 1: provenance exists | **Covered:** each release since `3.0.0-rc.1` has it, in the store of GitHub and, since `3.0.0-rc.4`, also as a file of the release. |
| 2: hosted build, signed provenance | **Covered:** the build runs on the machines of GitHub, which signs the attestation. GitHub [states this level](https://docs.github.com/actions/concepts/security/artifact-attestations) for its attestations. |
| 3: hardened build | **Not met.** GitHub’s way to it is a reusable workflow that builds and attests, apart from the workflow that calls it. |

A part of what level 3 is for is there without it, from the release after `3.0.0-rc.7` on: the package is built in a job that never restores or runs the packages of the tests, and attested in another job, which builds nothing.

## NuGet security best practices
The [guide](https://learn.microsoft.com/nuget/concepts/security-best-practices) of NuGet, for the author of a package and for the packages that this one uses.

| Practice | Result |
| --- | --- |
| Known vulnerabilities | **Covered:** a package with a known vulnerability fails the restore in CI, and Dependabot reports it. |
| Lock files | **Covered**, except for the library: see [CICD-SEC-3](#owasp-top-10-cicd-security-risks). |
| Minimum age of a package | **Covered:** Dependabot waits 7 days. |
| Feeds and package source mapping | **Not applicable:** nuget.org is the only source. |
| Secret scanning | **Covered**, with push protection. |
| Reproducible builds | **Covered** since finding 2, with Source Link. From `3.0.0-rc.8` on, *Publish* also compares two builds, made on two machines. A build of the tag of that version gave the published files, with the [same .NET SDK](releasing.md#steps). |
| Two-factor authentication | **Covered:** on for the GitHub account, and nuget.org has it for every account. |
| Prefix reservation | **Finding 5.** |
| Author signing | **Not used:** it needs a certificate of the author. nuget.org signs every package, and the attestation shows which workflow and commit the package of a release comes from. |
| Deprecating a vulnerable version | **Not applicable** so far: no version has a known vulnerability. |

## The standards
The *Security Considerations* of the standards that the package follows, where they apply to it.

| Standard | Result |
| --- | --- |
| [RFC 9457](https://www.rfc-editor.org/rfc/rfc9457#section-5) (problem details) | **Covered:** it warns of details that help an attacker, e.g., a stack trace. An error has no member for an exception, and what is internal has an item of its own; for the errors of other services, see finding 1. The `status` member is not read, as it may differ from the code of the response. |
| [RFC 8259](https://www.rfc-editor.org/rfc/rfc8259#section-12) (JSON) | **Covered:** no text is evaluated. It leaves two cases to each reader: for a repeated name (section 4), the last value counts; a text that is not valid Unicode (section 8.2) is not read, and throws nothing. |
| [RFC 3986](https://www.rfc-editor.org/rfc/rfc3986#section-7) (*URI*s) | **Covered:** a *URI* is stored as it was given and never decoded, so an escaped control character stays escaped. It can have a password or mislead a reader (sections 7.5 and 7.6): the guide says what to check before it is shown. |
| [RFC 6901](https://www.rfc-editor.org/rfc/rfc6901#section-8) (JSON Pointer) | **Covered:** a pointer may lead to nothing, or have the character `U+0000`. The package checks the syntax and never follows a pointer. |
| [RFC 4151](https://www.rfc-editor.org/rfc/rfc4151#section-3) (*tag* URIs) and [RFC 8141](https://www.rfc-editor.org/rfc/rfc8141#section-8) (*URN*s) | **Covered:** any service can send any type, so a type says what an error means, not who created it. |

## System.Text.Json
The [threat model](https://github.com/dotnet/runtime/blob/main/src/libraries/System.Text.Json/docs/ThreatModel.md) of the library that reads and writes the JSON says what it leaves to its callers.

* **Reading:** comments and trailing commas are refused. The exceptions, whose messages can hold a part of the input, are caught and not passed on.
* **Writing:** the package uses the encoder `UnsafeRelaxedJsonEscaping` for the text of an item. The threat model warns of it for output that goes into HTML. That text is a value of its own, which the package that serializes the error escapes again as a part of its JSON.
* **Types of the application:** a type is deserialized only when the application registers it in the [MetadataTypeRegistry](Reference/MetadataTypeRegistry/MetadataTypeRegistry.md), with its JSON type information. Its constructors and converters are the application’s own.

## .NET rules and guidelines
* **Analyzers:** the build with every rule of the categories *Security*, *Reliability* and *Usage* (`CA2xxx`, `CA3xxx`, `CA5xxx`) reports one place in the library, a rule about names (`CA2225`), and nothing on the analyzers. CodeQL runs its `security-and-quality` queries on every change of the code.
* **[Secure coding guidelines](https://learn.microsoft.com/dotnet/standard/security/secure-coding-guidelines):** none of the technologies that they advise against is used (e.g., binary formatters). Numbers and dates are read and written with the invariant culture, texts are compared ordinally, and the errors are immutable, so they are safe to share between threads.
* **Packages:** none of the projects uses a package with a known vulnerability.

## Accepted risks
* **A value of the application that holds the same collection many times:** when each level of a value holds the next one twice, each level doubles the time to write or compare it. JSON cannot express such a value, so only the code of the application can create it, and `JsonSerializer` behaves the same.
* **A text that a registered type cannot read** costs exceptions: 1 MB of such values of a type that is registered as JSON takes about 130 ms. Only an item from another .NET process has such texts, and the functions of a registration may throw.
* **The .NET SDK and the packages of the library and its analyzers** (26, mostly of the compiler) run in the job that builds the published package. The versions of the packages are locked, with their hashes except for the one that the SDK adds, and Dependabot waits 7 days.
* **No required approval of a pull request:** there is one maintainer; see the [shared conventions](https://github.com/TomMaple/.github/blob/main/conventions.md).
* **Minor and patch updates of Dependabot merge automatically**, after the required checks. Nothing is published by a merge: a release is a manual step.
* **ReSharper and ReportGenerator** are installed by version, without a hash, and the job `newer-sdk` restores without the lock files. These jobs have a read-only token, and their package is not published.
