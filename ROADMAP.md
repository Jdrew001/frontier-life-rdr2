# Frontier Life roadmap

Milestones are ordered by dependency. Gameplay capabilities and release dates remain proposals until their issues have acceptance criteria and verification plans.

## 0. Repository foundation

- [x] Record the Script Hook runtime and framework decision.
- [x] Set up the solution, module boundaries, centralized build configuration, and shared contracts.
- [x] Add issue forms, cross-platform CI configuration, and baseline automated tests.

## 1. Story Mode host

- Select and record a Windows x64 test combination of RDR2, the ASI loader, Script Hook RDR2, and the managed bridge.
- Load a minimal adapter in Story Mode and verify startup, save load, and shutdown with a diagnostic log.
- Wire module registration, default-off feature flags, typed events, and a mod-owned state store.
- Verify session isolation, failed startup handling, and interrupted-state recovery before introducing player-facing state.

## 2. First playable slice

- Implement one complete survival loop through Character, Environment, Survival, and Camping.
- Establish a way for the player to observe and respond to state changes.
- Verify save and reload behavior, disabled flags, and gameplay rules with automated tests and Windows Story Mode checks.

## 3. Resource and homestead loops

- Define resource and transaction flows for Hunting, Resources, and Economy.
- Add Construction, Homestead, and Agriculture in stages using mod-owned state.
- Introduce Occupations once resource and economy contracts support repeatable work activities.

## 4. Conversations and release preparation

- Establish a local conversations path before prototyping an optional AI companion service.
- Verify that Story Mode remains playable when the companion service is disabled, slow, or unavailable.
- Record tested game and loader versions, installation and removal steps, save migration behavior, and distribution licenses before releasing a playable build.
