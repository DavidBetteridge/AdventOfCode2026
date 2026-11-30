using System.Diagnostics;
using System.Numerics;
using System.Reflection;
using AdventOfCode2026;
using AdventOfCode2026.Day01;

const string baseFolder = "/Users/davidbetteridge/Personal/AdventOfCode2026/AdventOfCode2026";

await RunPart1(new Solution01());
await RunPart2(new Solution01());

return;


async Task RunPart1<T>(BaseSolution<T> solution, string? singleTest = null) where T : INumber<T>
{
    var day = solution.GetType().Name.Replace("Solution", "Day");
    var method = solution.GetType().GetMethods().Single(mi => mi.Name == "SolvePart1Async");
    await RunMethod(method, day, solution, "Part1", singleTest);
}

async Task RunPart2<T>(BaseSolution<T> solution, string? singleTest = null) where T : INumber<T>
{
    var day = solution.GetType().Name.Replace("Solution", "Day");
    var method = solution.GetType().GetMethods().Single(mi => mi.Name == "SolvePart2Async");
    await RunMethod(method, day, solution, "Part2", singleTest);
}

async Task RunMethod<T>(MethodInfo methodInfo, string day, BaseSolution<T> baseSolution, string partName, string? singleTest)
    where T : INumber<T>
{
    var attributes = methodInfo.GetCustomAttributes<TestCaseAttribute<T>>();
    var dayFolder = Path.Combine(baseFolder, day);
    
    foreach (TestCaseAttribute<T> attribute in attributes)
    {
        if (singleTest is not null && !singleTest.Equals(attribute.Filename, StringComparison.InvariantCultureIgnoreCase) )
            continue;
        
        Console.WriteLine();
        Console.Write($"Running {day} {partName} {attribute.Filename}");
        
        var filename = Path.Combine(dayFolder, attribute.Filename + ".txt");
        if (!File.Exists(filename))
            throw new Exception($"The file {filename} for {partName} does not exist");
       
        var stopwatch = Stopwatch.StartNew();
        var actualTask = methodInfo.Invoke(baseSolution, [filename]) as Task<T>;
        stopwatch.Stop();
        
        if (actualTask is null)
            throw new Exception($"{partName} returned null not {attribute.ExpectedResult}");
        
        var actual = await actualTask;
        if (!actual.Equals(attribute.ExpectedResult))
            throw new Exception($"{partName} ({attribute.Filename}) returned {actual} not {attribute.ExpectedResult}. Difference of { T.Abs(actual-attribute.ExpectedResult)}");
        
        Console.WriteLine($". -->  Result was {actual}    ------ Correct in {stopwatch.Elapsed.TotalMilliseconds:F4}ms :-) ");
    }
}
