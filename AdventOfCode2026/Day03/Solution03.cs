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

    [TestCase<int>("Sample2", 6), TestCase<int>("Sample3", 196), TestCase<int>("Puzzle", 1588)]
    public override async Task<int> SolvePart2Async(string filename)
    {
        var rows = await File.ReadAllLinesAsync(filename);
        var width = rows[0].Length;
        var height = rows.Length;
        var boxCount = 0;
        
        // Line 1 (Same as part 1)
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
        
        // Rotations
        for (var xStart = 0; xStart < (width); xStart++)
        {
            for (var yStart = 0; yStart < (height); yStart++)
            {
                if (rows[yStart][xStart] == '#')
                {
                    for (var boxWidth = 1; boxWidth < width; boxWidth++)
                    {
                        for (var boxHeight = 1; boxHeight < height; boxHeight++)
                        {
                            var c2 = (x: xStart + boxWidth, y: yStart + boxHeight);
                            var c3 = (x: c2.x - boxHeight, y: c2.y + boxWidth);
                            var c4 = (x: c3.x - boxWidth, y: c3.y - boxHeight);
                            
                            if (c2.x>=0 && c3.x >= 0 && c4.x>=0 &&
                                c2.y>=0 && c3.y >= 0 && c4.y>=0 &&
                                c2.x < width && c3.x < width && c4.x < width &&
                                c2.y < height && c3.y < height && c4.y < height)
                            {
                                if ((rows[c2.y][c2.x] == '#') &&
                                    (rows[c3.y][c3.x] == '#') &&
                                    (rows[c4.y][c4.x] == '#'))
                                {
                                    boxCount++;
                                }
                            }
                        }
                    }
           
                }
            }
        }

        return boxCount;
    }
}
