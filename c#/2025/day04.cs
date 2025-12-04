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
            t => ((t.Item1, t.Item2), t.Item3 is '.' ? null : t.Item3));


        return grid.Cells.Keys
            .Count(cell => grid.GetNeighbors(cell.Item1, cell.Item2).Count() < 4);
    }

    public double Part2(string inputfile)
    {
        var grid = new Grid<int, int?>(
            Utils.ReadInput(inputfile),
            t => ((t.Item1, t.Item2), t.Item3 is '.' ? null : t.Item3));


        var count = 0;
        while (true)
        {
            var toRemove = grid.Cells.Keys
                .Where(cell => grid.GetNeighbors(cell.Item1, cell.Item2).Count() < 4)
                .ToList();
            
            if (toRemove.Count == 0)
                return count;
            
            count += toRemove.Count;
            foreach (var cell in toRemove)
                grid.Cells.Remove(cell);
        }
    }
}