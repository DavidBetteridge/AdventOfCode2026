namespace AdventOfCode2026.Day04;

public class Solution04 : BaseSolution<int>
{
    [TestCase<int>("Sample", 16), TestCase<int>("Puzzle", 8046)]
    public override async Task<int> SolvePart1Async(string filename)
    {
        var barCodes = await File.ReadAllLinesAsync(filename);
        return barCodes.Sum(ShortestSubStringLength);
    }
    
    [TestCase<int>("Sample2", 16), TestCase<int>("Puzzle", 1855)]
    public override async Task<int> SolvePart2Async(string filename)
    {
        var barCode = string.Join("", (await File.ReadAllLinesAsync(filename)));
        return Enumerable.Range(1, (barCode.Length - 1))
            .FirstOrDefault(length => IsSubStringLengthPossible(length, barCode), barCode.Length);
    }
    
    private static int ShortestSubStringLength(string barCode) =>
        Enumerable.Range(1, (barCode.Length - 1))
                         .FirstOrDefault(length => IsSubStringLengthPossible(length, barCode), barCode.Length);
    
    private static bool IsSubStringLengthPossible(int length, string fullString) =>
        Enumerable.Range(0, length).All(i =>
            Enumerable.Range(0, fullString.Length)
                    .Where(ind => ind % length == i)
                    .Select(ind => fullString[ind])
                    .Where(ch => ch != '?')
                    .Distinct()
                    .Count() <= 1
        );
}
