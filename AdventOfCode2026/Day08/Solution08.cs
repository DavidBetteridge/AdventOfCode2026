namespace AdventOfCode2026.Day08;

public class Solution08 : BaseSolution<int>
{
    //gvhjrvqpmrhjqpmg
    [TestCase<int>("Sample", 1), TestCase<int>("Puzzle", 1)]
    public override async Task<int> SolvePart1Async(string filename)
    {
        var lines = await File.ReadAllLinesAsync(filename);
        var seed = lines[0].Split(' ')[1];
        var passwordStart = int.Parse(lines[1].Split(": ")[1]);
        var passwordLength = int.Parse(lines[2].Split(": ")[1]);

        var password = seed;
        var step = 1;
        while (password.Length < passwordStart + passwordLength)
        {
            var toCopy = password.Substring(step - 1, step);
            for (var i = toCopy.Length - 1; i >= 0; i--)
                password += toCopy[i];
           
            step++;
        }

        var solution = password.Substring(passwordStart-1, passwordLength);
        Console.WriteLine();
        Console.WriteLine(solution);

        return 1;

    }

    [TestCase<int>("Sample2", 9999), TestCase<int>("Puzzle", 9999)]
    public override async Task<int> SolvePart2Async(string filename)
    {
        await Task.Delay(1);
        return 1;
    }
}
