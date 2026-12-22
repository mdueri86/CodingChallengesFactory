var challenges = new CodingChallenges();

var twoSum = challenges.TwoSum([2, 7, 11, 15], 9);
Console.WriteLine($"TwoSum([2, 7, 11, 15], 9) => ({twoSum.First}, {twoSum.Second})");

Console.WriteLine($"IsValidParentheses(\"{{[()]}}\") => {challenges.IsValidParentheses("{[()]}")}");
Console.WriteLine($"IsValidParentheses(\"([)]\") => {challenges.IsValidParentheses("([)]")}");

var firstUnique = challenges.FirstNonRepeatingChar("swiss");
Console.WriteLine($"FirstNonRepeatingChar(\"swiss\") => {firstUnique}");

var merged = challenges.MergeIntervals([[8, 10], [1, 3], [2, 6]]);
Console.WriteLine($"MergeIntervals([[8,10],[1,3],[2,6]]) => {FormatIntervals(merged)}");

Console.WriteLine($"IsPalindrome(\"A man, a plan, a canal: Panama\") => {challenges.IsPalindrome("A man, a plan, a canal: Panama")}");
Console.WriteLine($"IsPalindrome(\"race a car\") => {challenges.IsPalindrome("race a car")}");

static string FormatIntervals(int[][] intervals)
{
    return "[" + string.Join(",", intervals.Select(interval => $"[{interval[0]},{interval[1]}]")) + "]";
}
