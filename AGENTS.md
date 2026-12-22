# AGENTS.md — CodingChallengesFactory Engineering Standards

## Architecture & Design
- Target **.NET 8** (C#).
- Keep challenge logic in `src/CodingChallengesApp` inside `public class CodingChallenges`.
- Keep all five challenge methods pure, deterministic, and easy to read.
- `Program.cs` runs a short demo of all five challenges and prints their outputs to the console.
- Place tests in `tests/CodingChallengesApp.Tests` using **xUnit**.

## Implementation Rules
- Follow the method contracts in the active spec exactly, including return types, edge cases, and thrown exceptions.
- Use explicit guard clauses for invalid inputs.
- Prefer the algorithm required by the spec. For `TwoSum`, use a `Dictionary<int, int>` so the method runs in O(n) time.
- Add clear XML doc comments on all five public methods stating time complexity.
- Use only the standard .NET 8 BCL in `CodingChallengesApp`. Do not add external NuGet packages to that project.
- Never hardcode secrets, API keys, or credentials in source code or config.

## Testing & Quality Gates
- Every challenge contract and every numbered Acceptance Criterion in a spec must be covered by automated tests.
- Always run `dotnet build --configuration Release` and `dotnet test --configuration Release` and verify zero errors, zero warnings, and all tests passing before finishing a task.
- Confirm `dotnet run --project src/CodingChallengesApp` executes cleanly and prints sample output for all five challenges.

## Spec Discipline
- Specs under `specs/` are the contract. Never modify a spec to make failing code pass—if a spec is ambiguous, stop and ask the engineer.

## Git & GitHub
- Whenever the engineer asks for any Git or GitHub activity, print the bash commands used to carry out that request and the responses those commands produced.
