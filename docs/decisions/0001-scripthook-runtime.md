# 0001. Target .NET Framework 4.8 at the game boundary

**Status** Accepted for the repository foundation on December 8, 2026.

## Compatibility evidence

- Alexander Blade's Script Hook RDR2 exposes the game's native functions to ASI plugins and documents support for single-player use. Its distribution separates the Script Hook runtime from the ASI loader used to load plugins. [Script Hook RDR2](https://dev-c.enbdev.com/rdr2/scripthookrdr2/)
- Halen84's ScriptHookRDR2DotNet V2 adds the managed scripting host on top of the native Script Hook. Its requirements list .NET Framework 4.8 or newer and the x64 Visual C++ redistributable. Upstream calls for the managed API DLLs and the ASI plugin to come from the same release. Release 2.1.1.0 records the move to Framework 4.8 and an API change, so the eventual adapter must compile against the selected bridge release. [Bridge requirements](https://github.com/Halen84/ScriptHookRDR2DotNet-V2#requirements), [2.1.1.0 release notes](https://github.com/Halen84/ScriptHookRDR2DotNet-V2/releases/tag/2.1.1.0)
- .NET Framework 4.8 and modern .NET can both consume .NET Standard 2.0 libraries. That API surface lets the mod's platform-neutral code run under the bridge and in game-free tests. [Microsoft compatibility table](https://learn.microsoft.com/en-us/dotnet/standard/net-standard)

## Decision

| Project | Target | Reason |
| --- | --- | --- |
| `Frontier.Game` | `net48`, x64 | Match the planned Windows managed host and process architecture. |
| Core and gameplay modules | `netstandard2.0` | Share platform-neutral assemblies between the Windows host and modern .NET tooling. |
| Automated tests | `net10.0` | Run locally and in CI on a current LTS runtime. |

Use the .NET 10 SDK for all three targets. The adapter uses the build-only reference assemblies from NuGet, which allows the managed build to run on a machine without .NET Framework installed. Test tooling uses xUnit with Microsoft.Testing.Platform. [Reference assembly package](https://www.nuget.org/packages/Microsoft.NETFramework.ReferenceAssemblies/1.0.3), [.NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core), [xUnit test runner documentation](https://xunit.net/docs/getting-started/v3/microsoft-testing-platform)

## Runtime verification still required

The scaffold compiles independently of the external game and loader binaries. Before adding the first loader-backed entry point, select an installed Windows x64 RDR2 build and record the matching ASI loader, Script Hook, managed bridge, and managed API versions. Verify that a minimal script loads and exits cleanly in Story Mode on that combination. Repeat the check after upgrading the game or a loader.

Keep build-time references to third-party game or loader APIs local to the adapter and external to source control. A future packaged mod should contain only redistributable Frontier Life output and approved dependencies.
