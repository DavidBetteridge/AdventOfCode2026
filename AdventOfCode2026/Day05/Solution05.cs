namespace AdventOfCode2026.Day05;

public class Solution05 : BaseSolution<double>
{
    [TestCase<double>("Sample", 4268), TestCase<double>("Puzzle", 21013)]
    public override async Task<double> SolvePart1Async(string filename)
    {
        var text = await File.ReadAllTextAsync(filename);
        var buttons = text.Split(" ").Select(b => b[1..^1]).ToList();

        var outcomes = new HashSet<double>();
        var screen = 0;
        outcomes.Add(screen);
        foreach (var button in buttons)
        {
            var screen1 = PressButton(screen, button);
            outcomes.Add(screen1);

            foreach (var button2 in buttons)
            {
                var screen2 = PressButton(screen1, button2);
                outcomes.Add(screen2);
                
                foreach (var button3 in buttons)
                {
                    var screen3 = PressButton(screen2, button3);
                    outcomes.Add(screen3);
                }
                
            }

        }
        
        return outcomes.Sum();
    }

    private int PressButton(int screen, string button)
    {
        int value = 0;
        
        if (int.TryParse(button, out value))
        {
            //[x]
            if (screen == 0) return value;
            return (screen * 10) + value;
        }

        if (button.StartsWith('*'))
        {
            value = int.Parse(button[1..]);
            if (screen == 0) return 0;
            return screen * value;
        }
        
        if (button.StartsWith('/'))
        {
            value = int.Parse(button[1..]);
            if (screen == 0) return 0;
            return screen / value;
        }
        
        if (button.Contains("->"))
        {
            var sides = button.Split("->");
            var lhs = sides[0];
            var rhs = sides[1];
            var text = screen.ToString();
            text = text.Replace(lhs, rhs);
            return int.Parse(text);
        }

        if (button == "oct")
        {
            var text = Convert.ToString(screen, 8);
            return int.Parse(text);
        }

        if (button == "bksp")
        {
            return screen / 10;
        }

        return 99999;
    }

    [TestCase<double>("Sample", 35332647), TestCase<double>("Puzzle", 39895704)]
    public override async Task<double> SolvePart2Async(string filename)
    {
        var text = await File.ReadAllTextAsync(filename);
        var buttons = text.Split(" ").Select(b => b[1..^1]).ToList();

        var outcomes = new HashSet<int>();
        
        var q = new Queue<int>();
        q.Enqueue(0);
        outcomes.Add(0);

        while (q.Count > 0)
        {
            var screen = q.Dequeue();
            foreach (var button in buttons)
            {
                var screen1 = PressButton(screen, button);
                if (screen1 < 10000)
                {
                    if (outcomes.Add(screen1))
                        q.Enqueue(screen1);
                }
            }
        }
        
        return outcomes.Sum();
    }
}
