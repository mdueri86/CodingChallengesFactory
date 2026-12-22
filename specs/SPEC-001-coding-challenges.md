# SPEC-001: Classic Coding Challenges Library & Console Runner

## 1. Goal
Build a clean .NET 8 C# console application containing a `CodingChallenges` class with five classic interview coding challenges, verified by a comprehensive xUnit test suite.

## 2. Architecture & Tech Stack
- **Runtime:** .NET 8 (C#)
- **Projects:**
  - `src/CodingChallengesApp` (Console application containing `Program.cs` and `CodingChallenges.cs`)
  - `tests/CodingChallengesApp.Tests` (xUnit test project referencing `CodingChallengesApp`)
- **Design:** Keep all five challenge methods pure, deterministic, and easy to read inside `public class CodingChallenges`. `Program.cs` runs a short demo of all five challenges and prints their outputs to the console.

## 3. Challenge Methods & Contracts

### 3.1 `public (int First, int Second) TwoSum(int[] nums, int target)`
- Returns the 0-based indices `(First, Second)` with `First < Second` of two elements in `nums` that add up to `target`.
- Must run in O(n) time using a hash map (`Dictionary<int, int>`).
- Throws `ArgumentNullException` if `nums` is `null`.
- Throws `ArgumentException` if `nums.Length < 2` or no valid pair exists.

### 3.2 `public bool IsValidParentheses(string input)`
- Returns `true` if all bracket characters `(`, `)`, `{`, `}`, `[`, `]` in `input` are properly opened and closed in the correct order (ignoring any non-bracket characters).
- Returns `true` for an empty string `""`.
- Throws `ArgumentNullException` if `input` is `null`.

### 3.3 `public char? FirstNonRepeatingChar(string input)`
- Returns the first character in `input` that appears exactly once (case-sensitive), or `null` if the string is empty or every character repeats.
- Throws `ArgumentNullException` if `input` is `null`.

### 3.4 `public int[][] MergeIntervals(int[][] intervals)`
- Given an array of `[start, end]` intervals, merges all overlapping or touching intervals (e.g., `[1, 4]` and `[4, 5]` merge to `[1, 5]`) and returns the merged intervals sorted by `start` ascending.
- Returns an empty array if `intervals` is empty.
- Throws `ArgumentNullException` if `intervals` is `null`.
- Throws `ArgumentException` if any interval is `null`, does not have length 2, or has `start > end`.

### 3.5 `public bool IsPalindrome(string input)`
- Returns `true` if `input` reads the same forward and backward when ignoring case and all non-alphanumeric characters (e.g., `"A man, a plan, a canal: Panama"` returns `true`).
- Returns `true` for an empty string or string with only punctuation/spaces.
- Throws `ArgumentNullException` if `input` is `null`.

## 4. Non-Functional Requirements
- Clear XML doc comments on all five public methods stating time complexity.
- No external NuGet packages in `CodingChallengesApp` (standard .NET 8 BCL only).
- Clean, readable C# with explicit guard clauses for invalid inputs.

## 5. Acceptance Criteria
1. `TwoSum` returns the correct index pair in O(n) time, handles negative numbers and duplicates (e.g., `[3, 3]`, target `6` → `(0, 1)`), and throws the specified exceptions on invalid/unsolvable input.
2. `IsValidParentheses` passes balanced nested brackets (`"{[()]}"`), rejects mismatched/unclosed brackets (`"([)]"`, `"("`, `")"`), and returns `true` for `""`.
3. `FirstNonRepeatingChar` returns the first unique character (e.g., `"swiss"` → `'w'`), respects case (`"aA"` → `'a'`), and returns `null` when all characters repeat (`"aabb"`).
4. `MergeIntervals` merges overlapping and touching intervals even when input is unsorted (e.g., `[[8,10],[1,3],[2,6]]` → `[[1,6],[8,10]]`), handles empty input, and rejects malformed intervals.
5. `IsPalindrome` returns `true` for `"A man, a plan, a canal: Panama"` and `""`, and `false` for `"race a car"`.
6. Running `dotnet run --project src/CodingChallengesApp` executes cleanly and prints sample output for all five challenges.
7. `dotnet build --configuration Release` and `dotnet test --configuration Release` pass with zero errors and zero warnings.
