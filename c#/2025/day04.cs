namespace _2025;

public class Day04
{
    [Fact]
    public void Test1()
    {
        Assert.Equal(13, Part1("04-example.txt"));
        Assert.Equal(1474, Part1("04.txt"));
        Assert.Equal(43, Part2("04-example.txt"));
        Assert.Equal(8910, Part2("04.txt"));
    }


    public double Part1(string inputfile)
    {
        var grid = new Grid<int, int?>(
            Utils.ReadInput(inputfile),
            new Grid<int, int?>.Config { ValueParser = ch => ch is '.' ? null : ch });

        var myThink = grid.GetCell(4, 3);


        var lol = grid.Cells.ToList()[^1];
        Console.WriteLine(lol);

        return grid.Cells.Keys .Count(coord => grid.GetNeighbors(coord).Count() < 4);
    }

    public double Part2(string inputfile)
    {
        var grid = new Grid<int, int?>(
            Utils.ReadInput(inputfile),
            new Grid<int, int?>.Config { ValueParser = ch => ch is '.' ? null : ch });


        var count = 0;
        while (true)
        {
            var toRemove = grid.Cells.Keys
                .Where(coord => grid.GetNeighbors(coord).Count() < 4)
                .ToList();

            if (toRemove.Count == 0)
                return count;

            count += toRemove.Count;
            foreach (var coord in toRemove)
                grid.Cells.Remove(coord);
        }
    }
}