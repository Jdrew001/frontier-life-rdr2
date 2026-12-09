# Frontier Life contributor instructions

## Scope and architecture

- Keep Frontier Life within PC Story Mode. The repository foundation includes contracts and testable infrastructure. Implement gameplay and runtime integration in their own scoped changes.
- Put platform-neutral contracts in `Frontier.Core`. Keep module rules and state in the owning project listed in [ARCHITECTURE.md](ARCHITECTURE.md).
- Give gameplay modules a reference to Core only. Wire modules and platform services in `Frontier.Game` using constructor injection and shared contracts. Keep Script Hook types, game handles, and Windows dependencies inside the adapter.
- Retain the framework targets in the [runtime decision](docs/decisions/0001-scripthook-runtime.md). Record any target or loader changes with upstream evidence and a Windows Story Mode check.
- Put new package versions in `Directory.Packages.props` and shared compilation settings in `Directory.Build.props`. Add new C# projects to `FrontierLife.sln`.

## Source and asset provenance

- Write original code. Use appropriately licensed open-source libraries and record their licenses and any required attribution.
- Commit original assets or assets with documented redistribution permission. Keep game files, extracted content, third-party loader and SDK binaries, local saves, and credentials outside source control.
- Use synthetic fixtures for automated tests. Strip secrets and private paths from diagnostics submitted with issues.

## Verification

Run these commands locally from the repository root before reporting a C# change as verified.

```sh
dotnet restore FrontierLife.sln
dotnet build FrontierLife.sln --configuration Release --no-restore
dotnet test --solution FrontierLife.sln --configuration Release --no-build --no-restore --minimum-expected-tests 1
```

Report which checks ran. For in-game work, record the game build, loader and bridge versions, tested Story Mode scenarios, and observed results. Keep build and game-runtime evidence explicit.

<!-- codebase-memory-mcp:start -->
## Codebase Knowledge Graph (codebase-memory-mcp)

This project uses codebase-memory-mcp to maintain a knowledge graph of the codebase.
Always prefer MCP graph tools over grep, glob, and direct file search for code discovery. Run `index_repository` when the repository lacks an index.

### Priority order

1. `search_graph` to find functions, classes, routes, or variables by pattern.
2. `trace_path` to follow callers and callees.
3. `get_code_snippet` to read the source for a specific symbol.
4. `query_graph` for complex Cypher patterns.
5. `get_architecture` for a project-level overview.

Use text or file search for string literals, error messages, configuration values, non-code files, and gaps in the graph results.
<!-- codebase-memory-mcp:end -->
