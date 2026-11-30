using System.Reflection;
using AdventOfCode2026;
using AdventOfCode2026.Day01;

const string baseFolder = "/Users/davidbetteridge/Personal/AdventOfCode2026/AdventOfCode2026";


await RunPart1(new Solution01());
await RunPart2(new Solution01());


return;


async Task RunPart1(BaseSolution solution)
{
    var day = solution.GetType().Name.Replace("Solution", "Day");
    var method = solution.GetType().GetMethods().Single(mi => mi.Name == "SolvePart1Async");
    await RunMethod(method, day, solution, "Part1");
}

async Task RunPart2(BaseSolution solution)
{
    var day = solution.GetType().Name.Replace("Solution", "Day");
    var method = solution.GetType().GetMethods().Single(mi => mi.Name == "SolvePart2Async");
    await RunMethod(method, day, solution, "Part2");
}

async Task RunMethod(MethodInfo methodInfo, string day, BaseSolution baseSolution, string partName)
{
    var attributes = methodInfo.GetCustomAttributes<TestCaseAttribute>();
    var dayFolder = Path.Combine(baseFolder, day);
    
    foreach (TestCaseAttribute attribute in attributes)
    {
        Console.Write($"Running {day} {partName} {attribute.Filename}");
        
        var filename = Path.Combine(dayFolder, attribute.Filename + ".txt");
        if (!File.Exists(filename))
            throw new Exception($"The file {filename} for {partName} does not exist");
       
        var actualTask = methodInfo.Invoke(baseSolution, [filename]) as Task<double>;
        if (actualTask is null)
            throw new Exception($"{partName} returned null not {attribute.ExpectedResult}");
        
        var actual = await actualTask;
        if (Math.Abs(actual - attribute.ExpectedResult) > 0.001)
            throw new Exception($"{partName} ({attribute.Filename}) returned {actual} not {attribute.ExpectedResult}");
        
        Console.WriteLine($". -->  Result was {actual}    ------ Correct :-) ");
    }
}
