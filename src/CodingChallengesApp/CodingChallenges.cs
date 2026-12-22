/// <summary>
/// Classic interview coding challenges. Each method is pure and deterministic.
/// </summary>
public class CodingChallenges
{
    /// <summary>
    /// Returns the 0-based indices of two numbers that add up to <paramref name="target"/>.
    /// </summary>
    /// <remarks>
    /// Time complexity: O(n). A dictionary stores each value's index so the complement
    /// can be found in constant time during a single pass.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="nums"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="nums"/> has fewer than two items, or no pair sums to the target.</exception>
    public (int First, int Second) TwoSum(int[] nums, int target)
    {
        ArgumentNullException.ThrowIfNull(nums);

        if (nums.Length < 2)
        {
            throw new ArgumentException("At least two numbers are required.", nameof(nums));
        }

        var indexByValue = new Dictionary<int, int>();
        for (var i = 0; i < nums.Length; i++)
        {
            var complement = target - nums[i];
            if (indexByValue.TryGetValue(complement, out var firstIndex))
            {
                return (firstIndex, i);
            }

            // Keep the earliest index for a value so a later duplicate can still pair with it.
            indexByValue.TryAdd(nums[i], i);
        }

        throw new ArgumentException("No two numbers add up to the target.", nameof(nums));
    }

    /// <summary>
    /// Returns whether bracket characters in <paramref name="input"/> are opened and closed in the correct order.
    /// Non-bracket characters are ignored.
    /// </summary>
    /// <remarks>
    /// Time complexity: O(n). Each character is examined once, and each bracket is pushed or popped at most once.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="input"/> is <c>null</c>.</exception>
    public bool IsValidParentheses(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var expectedClosers = new Stack<char>();
        foreach (var character in input)
        {
            switch (character)
            {
                case '(':
                    expectedClosers.Push(')');
                    break;
                case '{':
                    expectedClosers.Push('}');
                    break;
                case '[':
                    expectedClosers.Push(']');
                    break;
                case ')':
                case '}':
                case ']':
                    if (expectedClosers.Count == 0 || expectedClosers.Pop() != character)
                    {
                        return false;
                    }

                    break;
            }
        }

        return expectedClosers.Count == 0;
    }

    /// <summary>
    /// Returns the first character that appears exactly once, or <c>null</c> if none exists.
    /// Comparison is case-sensitive.
    /// </summary>
    /// <remarks>
    /// Time complexity: O(n). One pass counts characters and a second pass finds the first unique character.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="input"/> is <c>null</c>.</exception>
    public char? FirstNonRepeatingChar(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var counts = new Dictionary<char, int>();
        foreach (var character in input)
        {
            counts[character] = counts.GetValueOrDefault(character) + 1;
        }

        foreach (var character in input)
        {
            if (counts[character] == 1)
            {
                return character;
            }
        }

        return null;
    }

    /// <summary>
    /// Merges overlapping or touching intervals and returns them sorted by start ascending.
    /// </summary>
    /// <remarks>
    /// Time complexity: O(n log n). Sorting dominates; the subsequent merge pass is linear.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="intervals"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">An interval is null, not length 2, or has start greater than end.</exception>
    public int[][] MergeIntervals(int[][] intervals)
    {
        ArgumentNullException.ThrowIfNull(intervals);

        if (intervals.Length == 0)
        {
            return [];
        }

        var normalized = new int[intervals.Length][];
        for (var i = 0; i < intervals.Length; i++)
        {
            var interval = intervals[i];
            if (interval is null || interval.Length != 2 || interval[0] > interval[1])
            {
                throw new ArgumentException("Each interval must be a [start, end] pair with start less than or equal to end.", nameof(intervals));
            }

            normalized[i] = [interval[0], interval[1]];
        }

        Array.Sort(normalized, (left, right) => left[0].CompareTo(right[0]));

        var merged = new List<int[]> { normalized[0] };
        for (var i = 1; i < normalized.Length; i++)
        {
            var current = normalized[i];
            var last = merged[^1];

            // Touching endpoints count as overlapping, so [1, 4] and [4, 5] become [1, 5].
            if (current[0] <= last[1])
            {
                last[1] = Math.Max(last[1], current[1]);
            }
            else
            {
                merged.Add(current);
            }
        }

        return [.. merged];
    }

    /// <summary>
    /// Returns whether <paramref name="input"/> is a palindrome after ignoring case and non-alphanumeric characters.
    /// </summary>
    /// <remarks>
    /// Time complexity: O(n). Two pointers scan the string once from both ends.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="input"/> is <c>null</c>.</exception>
    public bool IsPalindrome(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var left = 0;
        var right = input.Length - 1;
        while (left < right)
        {
            while (left < right && !char.IsLetterOrDigit(input[left]))
            {
                left++;
            }

            while (left < right && !char.IsLetterOrDigit(input[right]))
            {
                right--;
            }

            if (char.ToLowerInvariant(input[left]) != char.ToLowerInvariant(input[right]))
            {
                return false;
            }

            left++;
            right--;
        }

        return true;
    }
}
