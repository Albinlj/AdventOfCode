namespace _2025;

public static class Day01
{
    [Fact]
    public static void Test1()
    {
        Assert.Equal(3, Part1("01-example.txt"));
        Assert.Equal(1177, Part1("01.txt"));
        Assert.Equal(6, Part2("01-example.txt"));
        Assert.Equal(6768, Part2("01.txt"));
    }

    public static (int direction, int steps)[] ParseInstructions(string inputfile)
    {
        var lines = Utils.ReadInputLines(inputfile);
        return lines.Select(line =>
        {
            var direction = line[0] == 'L' ? -1 : 1;
            var steps = int.Parse(line[1..]);
            return (direction, steps);
        }).ToArray();
    }

    public static int Part1(string inputfile)
    {
        var lines = ParseInstructions(inputfile);
        var count = 0;
        var dial = 50;

        foreach (var (direction, steps) in lines)
        {
            dial = (dial + direction * steps) % 100;
            if (dial == 0)
                count++;
        }
        return count;
    }

    public static int Part2(string inputfile)
    {
        var lines = ParseInstructions(inputfile);
        var count = 0;
        var dial = 50;

        foreach (var (direction, steps) in lines)
            for (int i = 0; i < steps; i++)
            {
                dial = (dial + direction) % 100;
                if (dial == 0)
                    count++;
            }
        return count;
    }
}
