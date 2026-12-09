# Frontier Life

Frontier Life is an independently developed single-player survival and life simulation mod project for the PC Story Mode of Red Dead Redemption 2. The project is at the scaffold stage. The solution builds shared contracts, empty gameplay module libraries, and a placeholder game adapter. There is no installable mod release yet.

## Build and test

Install a stable .NET 10 SDK on Windows, macOS, or Linux. Run these commands from the repository root. [Download the .NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)

```sh
dotnet restore FrontierLife.sln
dotnet build FrontierLife.sln --configuration Release --no-restore
dotnet test --solution FrontierLife.sln --configuration Release --no-build --no-restore --minimum-expected-tests 1
```

The .NET Framework reference assemblies used to compile the adapter are restored from NuGet. The build and tests can run without a copy of RDR2, an ASI loader, or Script Hook. GitHub Actions runs the same commands on Ubuntu and Windows for pull requests and pushes to `main`.

### Visual Studio Code

Open the repository folder in VS Code with the .NET 10 SDK on your PATH and the Microsoft C# extension installed. In **Run and Debug**, select **Debug Frontier Life Tests** and press **F5**. VS Code builds the solution and launches the test project, where you can set breakpoints in the tests or Core.

For a build only, use **Terminal → Run Build Task**. For tests without the debugger, use **Terminal → Run Task → Run Frontier Life Tests**. Story Mode integration is a separate milestone.

## Repository layout

| Path | Purpose |
| --- | --- |
| `FrontierLife.sln` | C# solution covering the 14 source projects and the test project |
| `src/Frontier.Core/` | Shared module, feature flag, event, logging, and persistence contracts |
| `src/Frontier.Game/` | Windows x64 adapter and composition boundary for future game integration |
| `src/Frontier.*/` | Independently built gameplay modules with ownership defined in the architecture |
| `services/ai-server/` | Reserved for an optional out-of-process conversations service |
| `assets/`, `configs/` | Original or redistributable assets and shareable configuration |
| `tests/`, `tools/`, `docs/` | Automated tests, development tools, and decision records |
| `.github/` | Build workflow and epic, story, task, and bug forms |

## Game runtime

The planned Windows x64 integration pairs Alexander Blade's native Script Hook RDR2 with Halen84's ScriptHookRDR2DotNet V2 managed bridge. The adapter targets .NET Framework 4.8 to match the bridge's documented requirement. Core and the gameplay modules target .NET Standard 2.0 so the adapter and modern .NET tests can use the same libraries. The .NET 10 SDK is for development and testing. Windows Story Mode loading and the supported version combinations remain to be verified. [Runtime compatibility decision](docs/decisions/0001-scripthook-runtime.md)

## Contributing

Use an epic for work spanning several deliverables, a story for a user-facing outcome, a task for a bounded deliverable, and a bug for a reproducible defect. Include observable acceptance criteria and the checks needed to verify them. Review [ARCHITECTURE.md](ARCHITECTURE.md) for module ownership, [ROADMAP.md](ROADMAP.md) for planned milestones, and [AGENTS.md](AGENTS.md) for repository conventions.

Contribute independently developed code and only assets for which the project has redistribution rights. Keep game files, extracted content, third-party runtime binaries, and SDK archives outside source control. Record the source and license of any third-party library or asset and retain any required notices. Frontier Life's own distribution license is pending a maintainer decision.

The scaffold uses xUnit under Apache-2.0 for tests and Microsoft's MIT-licensed reference assembly package for compilation. NuGet restores both packages during development and CI. [xUnit package and license](https://www.nuget.org/packages/xunit.v3/4.0.4), [Microsoft reference assembly package and license](https://www.nuget.org/packages/Microsoft.NETFramework.ReferenceAssemblies/1.0.3)
