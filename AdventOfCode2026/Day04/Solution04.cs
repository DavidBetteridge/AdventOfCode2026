namespace AdventOfCode2026.Day04;

public class Solution04 : BaseSolution<int>
{
    [TestCase<int>("Sample", 16), TestCase<int>("Puzzle", 8046)]
    public override async Task<int> SolvePart1Async(string filename)
    {
        var barCodes = await File.ReadAllLinesAsync(filename);
        
        var total = 0;
        foreach (var barCode in barCodes)
        {
            // We only care about the colours used in bar code
            var colours = barCode.Where(c => c != '?').Distinct().ToList();
            if (colours.Count == 0)
            {
                total += 1;
                continue;
            }

            total += ShortestCombination("", barCode, colours);
        }
        
        return total;
    }

    private int ShortestCombination(string built, string remaining, List<char> colours)
    {
        if (remaining == "") return ShortestSubString(built);

        if (remaining[0] != '?')
            return ShortestCombination(built + remaining[0], remaining[1..], colours);

        var bestScore = int.MaxValue;
        foreach (var colour in colours)
        {
            var score = ShortestCombination(built + colour, remaining[1..], colours);
            bestScore = Math.Min(bestScore, score);
        }

        return bestScore;
    }

    private static int ShortestSubString(string str)
    {
        for (var length = 1; length < str.Length; length++)
        {
            if (IsSubString(length, str))
                return length;
        }

        return str.Length;
    }

    private static bool IsSubString(int length, string fullString)
    {
        for (var i = 0; i < fullString.Length; i++)
        {
            if (fullString[i % length] != fullString[i])
                return false;
        }

        return true;
    }
    
    private static bool IsSubStringLengthPossible(int length, string fullString)
    {
        for (var i = 0; i < fullString.Length; i++)
        {
            if ((fullString[i % length] != fullString[i]) && fullString[i] != '?' && fullString[i % length] != '?')
                return false;
        }

        return true;
    }
    

    [TestCase<int>("Sample2", 16), TestCase<int>("Puzzle", 1855)]
    public override async Task<int> SolvePart2Async(string filename)
    {
        var barCode = string.Join("", (await File.ReadAllLinesAsync(filename)));
        Console.WriteLine();
        var colours = barCode.Where(c => c != '?').Distinct().ToList();
        for (var length = 1; length < barCode.Length; length++)
        {
            if (IsSubStringLengthPossible(length, barCode))
            {
                Console.Write($"Trying {length}");
                var match = IsPossibleShortestCombinationWithKnownLength("", barCode.AsSpan(), colours, length);
                if (match)
                    return length;
                Console.WriteLine("Discounted");
            }
        }

        return 0;
    }
    
    
    private static bool IsSubString2(int length, string fullString)
    {
        for (var i = (length-1); i < fullString.Length; i++)
        {
            if (fullString[i % length] != fullString[i] && fullString[i] != '?' )
                return false;
        }

        return true;
    }
    
    private bool IsPossibleShortestCombinationWithKnownLength(string built, ReadOnlySpan<char> remaining, List<char> colours, int length)
    {
        if (built.Length == length)
            return IsSubString2(length, built+remaining.ToString());
        
        if (remaining[0] != '?')
            return IsPossibleShortestCombinationWithKnownLength(built + remaining[0], remaining[1..], colours, length);
        
        
        foreach (var colour in colours)
        {
            var score = IsPossibleShortestCombinationWithKnownLength(built + colour, remaining[1..], colours, length);
            if (score) return true;
        }

        return false;
    }
}
