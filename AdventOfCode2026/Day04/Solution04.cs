namespace AdventOfCode2026.Day04;

public class Solution04 : BaseSolution<int>
{
    [TestCase<int>("Sample", 16), TestCase<int>("Puzzle", 8046)]
    public override async Task<int> SolvePart1Async(string filename)
    {
        var barCodes = await File.ReadAllLinesAsync(filename);
        return barCodes.Sum(ShortestCombination);
    }

    private static int ShortestCombination(string barCode)
    {
        return Enumerable.Range(1, (barCode.Length - 1))
                         .FirstOrDefault(length => IsSubStringLengthPossible(length, barCode), barCode.Length);
    }
    
    private static bool IsSubStringLengthPossible(int length, string fullString)
    {
        // Every ith position has to be either a ? or the same.
        var allowed = new char[length];
        for (var i = 0; i < length; i++)
            allowed[i] = fullString[i];
        
        for (var i = 0; i < fullString.Length; i++)
        {
            if (allowed[i % length] == '?')
                allowed[i % length] = fullString[i];
            
            if (allowed[i % length] != '?' &&
                fullString[i] != '?' &&
                allowed[i % length] != fullString[i])
                return false;
        }

        return true;
    }
    

    [TestCase<int>("Sample2", 16), TestCase<int>("Puzzle", 1855)]
    public override async Task<int> SolvePart2Async(string filename)
    {
        var barCode = string.Join("", (await File.ReadAllLinesAsync(filename)));
        for (var length = 1; length < barCode.Length; length++)
        {
            if (IsSubStringLengthPossible(length, barCode))
                return length;
        }

        return 0;
    }

}
