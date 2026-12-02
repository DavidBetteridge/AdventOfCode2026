namespace AdventOfCode2026.Day02;

public class Solution02 : BaseSolution<int>
{
    [TestCase<int>("Sample", 16), TestCase<int>("Puzzle", 3585)]
    public override async Task<int> SolvePart1Async(string filename)
    {
        const string waypoints = "roygbv";
        var program = "r" + await File.ReadAllTextAsync(filename);
        var distances = program.Zip(program[1..], Distance);
        var total = distances.Sum();
        return total;
        
        int Distance(char arg1, char arg2)
        {
            var start = waypoints.IndexOf(arg1);
            var end = (waypoints + waypoints).IndexOf(arg2, start+1);
            return end - start;
        }
    }

    [TestCase<int>("Sample", 193050), TestCase<int>("Puzzle", 44242704)]
    public override async Task<int> SolvePart2Async(string filename)
    {
        await Task.Delay(1);
        return 0;
    }
}
