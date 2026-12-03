namespace AdventOfCode2026.Day03;

public class Solution03 : BaseSolution<int>
{
    [TestCase<int>("Sample", 30), TestCase<int>("Puzzle", 357)]
    public override async Task<int> SolvePart1Async(string filename)
    {
        var rows = await File.ReadAllLinesAsync(filename);
        var width = rows[0].Length;
        var height = rows.Length;
        var boxCount = 0;
        
        for (var xStart = 0; xStart < (width-1); xStart++)
        {
            var maxWidth = width - xStart;
            
            for (var yStart = 0; yStart < (height-1); yStart++)
            {
                if (rows[yStart][xStart] == '#')
                {
                    var maxHeight = height - yStart;
                    var maxBox = Math.Min(maxWidth, maxHeight);

                    for (var boxSize = 1; boxSize < maxBox; boxSize++)
                    {
                        if ((rows[yStart][xStart + boxSize] == '#') &&
                            (rows[yStart + boxSize][xStart ] == '#') &&
                            (rows[yStart + boxSize][xStart + boxSize] == '#'))
                        {
                            boxCount++;
                        }
                    }
                }
            }
        }
        
        return boxCount;
    }

    [TestCase<int>("Sample2", 9999), TestCase<int>("Puzzle", 9999)]
    public override async Task<int> SolvePart2Async(string filename)
    {
        await Task.Delay(1);
        return 1;
    }
}
