namespace AdventOfCode2026.Day01;

public class Solution01 : BaseSolution<int>
{
    [TestCase<int>("Sample", 186276), TestCase<int>("Puzzle", 26547168)]
    public override async Task<int> SolvePart1Async(string filename)
    {
        var result = (await File.ReadAllLinesAsync(filename))
            .Select(int.Parse)
            .GroupBy(id => id)
            .OrderByDescending(group => group.Count())
            .Take(3)
            .Select(group => group.Key)
            .Aggregate(1, (current, val) => current * val);

        return result;
    }

    [TestCase<int>("Sample", 193050), TestCase<int>("Puzzle", 44242704)]
    public override async Task<int> SolvePart2Async(string filename)
    {
        var result = (await File.ReadAllLinesAsync(filename))
            .Select(int.Parse)
            .GroupBy(id => id)
            .OrderBy(group => group.Count())
            .Take(3)
            .Select(group => group.Key)
            .Aggregate(1, (current, val) => current * val);

        return result;
    }
}
