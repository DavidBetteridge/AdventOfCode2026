using System.Numerics;

namespace AdventOfCode2026;

public abstract class BaseSolution<T> where T : INumber<T>
{
    public abstract Task<T> SolvePart1Async(string filename);

    public abstract Task<T> SolvePart2Async(string filename);
    
}