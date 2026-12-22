public class CodingChallengesTests
{
    private readonly CodingChallenges _challenges = new();

    [Fact]
    public void TwoSum_ReturnsIndicesInAscendingOrder()
    {
        var result = _challenges.TwoSum([2, 7, 11, 15], 9);

        Assert.Equal((0, 1), result);
    }

    [Fact]
    public void TwoSum_HandlesNegativeNumbersAndDuplicates()
    {
        var duplicates = _challenges.TwoSum([3, 3], 6);
        var negatives = _challenges.TwoSum([-3, 4, 3, 90], 0);

        Assert.Equal((0, 1), duplicates);
        Assert.Equal((0, 2), negatives);
    }

    [Fact]
    public void TwoSum_NullInput_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _challenges.TwoSum(null!, 1));
    }

    [Theory]
    [InlineData(new int[] { })]
    [InlineData(new[] { 1 })]
    public void TwoSum_FewerThanTwoNumbers_ThrowsArgumentException(int[] nums)
    {
        Assert.Throws<ArgumentException>(() => _challenges.TwoSum(nums, 1));
    }

    [Fact]
    public void TwoSum_NoValidPair_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => _challenges.TwoSum([1, 2, 3], 100));
    }

    [Fact]
    public void IsValidParentheses_BalancedNestedBrackets_ReturnsTrue()
    {
        Assert.True(_challenges.IsValidParentheses("{[()]}"));
    }

    [Theory]
    [InlineData("([)]")]
    [InlineData("(")]
    [InlineData(")")]
    public void IsValidParentheses_MismatchedOrUnclosedBrackets_ReturnsFalse(string input)
    {
        Assert.False(_challenges.IsValidParentheses(input));
    }

    [Fact]
    public void IsValidParentheses_EmptyString_ReturnsTrue()
    {
        Assert.True(_challenges.IsValidParentheses(""));
    }

    [Fact]
    public void IsValidParentheses_IgnoresNonBracketCharacters()
    {
        Assert.True(_challenges.IsValidParentheses("a(b)c"));
    }

    [Fact]
    public void IsValidParentheses_NullInput_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _challenges.IsValidParentheses(null!));
    }

    [Fact]
    public void FirstNonRepeatingChar_ReturnsFirstUniqueCharacter()
    {
        Assert.Equal('w', _challenges.FirstNonRepeatingChar("swiss"));
    }

    [Fact]
    public void FirstNonRepeatingChar_IsCaseSensitive()
    {
        Assert.Equal('a', _challenges.FirstNonRepeatingChar("aA"));
    }

    [Theory]
    [InlineData("aabb")]
    [InlineData("")]
    public void FirstNonRepeatingChar_NoUniqueCharacter_ReturnsNull(string input)
    {
        Assert.Null(_challenges.FirstNonRepeatingChar(input));
    }

    [Fact]
    public void FirstNonRepeatingChar_NullInput_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _challenges.FirstNonRepeatingChar(null!));
    }

    [Fact]
    public void MergeIntervals_MergesOverlappingUnsortedIntervals()
    {
        var result = _challenges.MergeIntervals([[8, 10], [1, 3], [2, 6]]);

        Assert.Equal(2, result.Length);
        Assert.Equal([1, 6], result[0]);
        Assert.Equal([8, 10], result[1]);
    }

    [Fact]
    public void MergeIntervals_MergesTouchingIntervals()
    {
        var result = _challenges.MergeIntervals([[1, 4], [4, 5]]);

        Assert.Single(result);
        Assert.Equal([1, 5], result[0]);
    }

    [Fact]
    public void MergeIntervals_EmptyInput_ReturnsEmptyArray()
    {
        Assert.Empty(_challenges.MergeIntervals([]));
    }

    [Fact]
    public void MergeIntervals_NullInput_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _challenges.MergeIntervals(null!));
    }

    [Fact]
    public void MergeIntervals_MalformedIntervals_ThrowArgumentException()
    {
        Assert.Throws<ArgumentException>(() => _challenges.MergeIntervals([null!]));
        Assert.Throws<ArgumentException>(() => _challenges.MergeIntervals([[1]]));
        Assert.Throws<ArgumentException>(() => _challenges.MergeIntervals([[5, 1]]));
    }

    [Fact]
    public void IsPalindrome_IgnoresCaseAndPunctuation()
    {
        Assert.True(_challenges.IsPalindrome("A man, a plan, a canal: Panama"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(".,!")]
    public void IsPalindrome_EmptyOrPunctuationOnly_ReturnsTrue(string input)
    {
        Assert.True(_challenges.IsPalindrome(input));
    }

    [Fact]
    public void IsPalindrome_NonPalindrome_ReturnsFalse()
    {
        Assert.False(_challenges.IsPalindrome("race a car"));
    }

    [Fact]
    public void IsPalindrome_NullInput_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _challenges.IsPalindrome(null!));
    }
}
