namespace AdventOfCode2026.Day08;

public class Solution08 : BaseSolution<int>
{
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

        //gvhjrvqpmrhjqpmg
        return 1;

    }

    private char Read(long position, string seed)
    {
        if (position - 1 < seed.Length)
            return seed[(int)(position - 1)];
        
        var growsBy = position - seed.Length;
        var tri = (Math.Sqrt((8 * growsBy) + 1) - 1) / 2;
        var stepsNeeded = (long)Math.Ceiling(tri);
        
        var stepStart = ((stepsNeeded * (stepsNeeded + 1)) / 2) + seed.Length;
        var offset = stepStart - position;
        var source = stepsNeeded + offset;

        return Read(source, seed);
    }

    [TestCase<int>("puzzle", 9999)]
    public override async Task<int> SolvePart2Async(string filename)
    {
        var lines = await File.ReadAllLinesAsync(filename);
        var seed = lines[0].Split(' ')[1];
        var passwordStart = long.Parse(lines[1].Split(": ")[1])+ 100000000000000;
        var passwordLength = int.Parse(lines[2].Split(": ")[1]);

        Console.WriteLine();
        for (var i = 0; i < passwordLength; i++)
        {
            var c = Read(passwordStart + i, seed);
            Console.Write($"{c}");
        }

        Console.WriteLine();

        //qvrmgjqpmgvhjqpr
        return 1;

    }
}
