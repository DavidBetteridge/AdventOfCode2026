namespace AdventOfCode2026;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public class TestCaseAttribute(string filename, double expectedResult) : Attribute
{
    public string Filename { get; set; } = filename;
    public double ExpectedResult { get; set; } = expectedResult;
}