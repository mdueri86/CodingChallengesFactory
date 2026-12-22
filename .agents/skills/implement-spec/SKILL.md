---
name: implement-spec
description: Implement a feature from a Markdown specification in specs/ with .NET 8 C# code, xUnit tests, and verification.
---

# Implement Spec Playbook

When asked to implement a spec file (e.g., `specs/SPEC-001-*.md`):

1. **Read the Contract:** Read `AGENTS.md` and the target spec file in full. List every numbered Acceptance Criterion before writing code.
2. **Surface Ambiguities First:** If anything in the spec is unclear or conflicting, ask the engineer before coding.
3. **Plan the Changes:** Outline the files to create or modify across `src/CodingChallengesApp` and `tests/CodingChallengesApp.Tests`.
4. **Implement & Test:**
   - Build the challenge methods first, with unit tests for every contract and edge case.
   - Keep the methods pure and deterministic, with explicit guard clauses and XML doc comments that state time complexity.
   - Add a short `Program.cs` demo that runs all five challenges and prints their outputs.
   - Add xUnit tests covering every Acceptance Criterion.
5. **Verify Before Reporting Done:**
   - Run `dotnet build --configuration Release` and `dotnet test --configuration Release`.
   - Confirm zero errors, zero warnings, and that `dotnet run --project src/CodingChallengesApp` prints sample output for all five challenges.
   - Confirm no secrets or unused files were introduced.
   - Provide a PR-ready summary mapping each Acceptance Criterion to the test that verifies it.
