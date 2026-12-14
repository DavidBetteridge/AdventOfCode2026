using System.Diagnostics;
using System.Numerics;
using System.Reflection;
using AdventOfCode2026;
using AdventOfCode2026.Day01;
using AdventOfCode2026.Day02;
using AdventOfCode2026.Day03;
using AdventOfCode2026.Day04;
using AdventOfCode2026.Day05;
using AdventOfCode2026.Day06;
using AdventOfCode2026.Day07;
using AdventOfCode2026.Day08;
using AdventOfCode2026.Day09;
using AdventOfCode2026.Day10;
using AdventOfCode2026.Day11;


const string baseFolder = "/Users/davidbetteridge/Personal/AdventOfCode2026/AdventOfCode2026";

// await RunPart1(new Solution01(), timingRun: true);
// await RunPart2(new Solution01(), timingRun: true);
//
// await RunPart1(new Solution02(), timingRun: true);
// await RunPart2(new Solution02(), timingRun: true);
//
// await RunPart1(new Solution03(), timingRun: false);
// await RunPart2(new Solution03(), timingRun: true);
//
// await RunPart1(new Solution04(), timingRun: false);
// await RunPart2(new Solution04(), timingRun: false);
//
// await RunPart1(new Solution05(), timingRun: false);
// await RunPart2(new Solution05(), timingRun: false);
//
// await RunPart1(new Solution06(), timingRun: false);
// await RunPart2(new Solution06(), timingRun: false);

// await RunPart1(new Solution07(), timingRun: false);
// await RunPart2(new Solution07(), timingRun: false);

// await RunPart1(new Solution08(), timingRun: false);
// await RunPart2(new Solution08(), timingRun: false);

await RunPart1(new Solution09(), timingRun: false);
await RunPart2(new Solution09(), timingRun: false);

// await RunPart1(new Solution10(), timingRun: false);
// await RunPart2(new Solution10(), timingRun: false);

// await RunPart1(new Solution11(), timingRun: false);
// await RunPart2(new Solution11(), timingRun: false);

// await RunPart1(new Solution12(), timingRun: false);
// await RunPart2(new Solution12(), timingRun: false);


return;


async Task RunPart1<T>(BaseSolution<T> solution, string? singleTest = null, bool timingRun = false) where T : INumber<T>
{
    var day = solution.GetType().Name.Replace("Solution", "Day");
    var method = solution.GetType().GetMethods().Single(mi => mi.Name == "SolvePart1Async");
    await RunMethod(method, day, solution, "Part1", singleTest, timingRun);
}

async Task RunPart2<T>(BaseSolution<T> solution, string? singleTest = null, bool timingRun = false) where T : INumber<T>
{
    var day = solution.GetType().Name.Replace("Solution", "Day");
    var method = solution.GetType().GetMethods().Single(mi => mi.Name == "SolvePart2Async");
    await RunMethod(method, day, solution, "Part2", singleTest, timingRun);
}

async Task RunMethod<T>(MethodInfo methodInfo, string day, BaseSolution<T> baseSolution, string partName, string? singleTest, bool timingRun)
    where T : INumber<T>
{
    var testCases = methodInfo.GetCustomAttributes<TestCaseAttribute<T>>();
    var dayFolder = Path.Combine(baseFolder, day);
    
    foreach (var testCase in testCases)
    {
        if (singleTest is not null && !singleTest.Equals(testCase.Filename, StringComparison.InvariantCultureIgnoreCase) )
            continue;
        
        Console.WriteLine();
        Console.Write($"Running {day} {partName} {testCase.Filename}");
        
        var filename = Path.Combine(dayFolder, testCase.Filename + ".txt");
        if (!File.Exists(filename))
            throw new Exception($"The file {filename} for {partName} does not exist");

        if (timingRun)
        {
            // Warm up
            for (var i = 0; i < 10; i++)
            {
                var t = methodInfo.Invoke(baseSolution, [filename]) as Task<T>;
                await t!;
            }    
        }
        
        var stopwatch = Stopwatch.StartNew();
        var actualTask = methodInfo.Invoke(baseSolution, [filename]) as Task<T>;
        stopwatch.Stop();


        if (actualTask is null)
            throw new Exception($"{partName} returned null not {testCase.ExpectedResult}");
        
        var actual = await actualTask;
        if (!actual.Equals(testCase.ExpectedResult))
            throw new Exception($"{partName} ({testCase.Filename}) returned {actual} not {testCase.ExpectedResult}. Difference of { T.Abs(actual-testCase.ExpectedResult)}");
        
        Console.WriteLine($". -->  Result was {actual}    ------ Correct in {stopwatch.Elapsed.TotalMilliseconds:F4}ms :-) ");
    }
}
