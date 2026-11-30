namespace AdventOfCode2026;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public class TestCaseAttribute<T>(string filename, T expectedResult) : Attribute
{
    public string Filename { get; set; } = filename;
    public T ExpectedResult { get; set; } = expectedResult;
}