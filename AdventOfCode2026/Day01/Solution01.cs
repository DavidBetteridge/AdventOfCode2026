namespace AdventOfCode2026.Day01;

public class Solution01 : BaseSolution<int>
{
    [TestCase<int>("Part1_Sample", 2), TestCase<int>("Part1", 1)]
    public override async Task<int> SolvePart1Async(string filename)
    {
        var lines = await File.ReadAllLinesAsync(filename);
        
        return lines.Length;
    }

    [TestCase<int>("Part2_Sample", 2), TestCase<int>("Part2", 30)]
    public override async Task<int> SolvePart2Async(string filename)
    {
        var lines = await File.ReadAllLinesAsync(filename);
        
        return lines.Length;
    }
}