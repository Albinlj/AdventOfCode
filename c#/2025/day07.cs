using System.Collections;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;

namespace _2025;

public partial class Day07
{
    [Fact]
    public void Test1()
    {
        // Assert.Equal(21, Part1("07-example.txt"));
        Assert.Equal(1518, Part1("07.txt"));
        // Assert.Equal(40, Part2("07-example.txt"));
        Assert.Equal(21, Part2("07.txt"));
    }


    public double Part1(string inputfile)
    {
        var grid = new Grid<int, char>(
            Utils.ReadInput(inputfile),
            new Grid<int, char>.Config { FilterFunction = v => v != '.' }
        );

        HashSet<Coord2D<int>> starts = [grid.GetFirstCellWithValueOrDefault('S')!.Coord];
        Dictionary<int, List<(int startY, int endY)>> rays = Enumerable.Range(0, grid.Width)
            .ToDictionary(x => x, _ => new List<(int startY, int endY)>());

        var splits = 0;
        while (starts.Count > 0)
        {
            var start = starts.MinBy(c => (c.Y, c.X))!;
            starts.Remove(start);
            var x = start.X;
            var xRays = rays[x];
            if (xRays.Any(ray => ray.startY <= start.Y && ray.endY >= start.Y))
                continue;

            for (int y = start.Y + 1; y <= grid.Height; y++)
            {
                if (y == grid.Height)
                {
                    rays[x].Add((start.Y, y - 1));
                    break;
                }

                if (grid.TryGetCell(x, y, out var hit))
                {
                    starts.Add(hit!.Coord.Add(1, 0));
                    starts.Add(hit!.Coord.Add(-1, 0));
                    rays[x].Add((start.Y, y - 1));
                    splits++;
                    break;
                }
            }
        }


        return splits;
    }

    public double Part2(string inputfile)
    {
        var grid = new Grid<int, char>(
            Utils.ReadInput(inputfile),
            new Grid<int, char>.Config { FilterFunction = v => v != '.' }
        );

        HashSet<Coord2D<int>> starts = [grid.GetFirstCellWithValueOrDefault('S')!.Coord];
        Dictionary<int, List<(int startY, int endY)>> rays = Enumerable.Range(0, grid.Width)
            .ToDictionary(x => x, _ => new List<(int startY, int endY)>());

        Dictionary<Coord2D<int>, double> cache = [];
        double ShootRay(Coord2D<int> start)
        {
            if (cache.TryGetValue(start, out var value)) return value;
            double timelines = 0;

            for (int y = start.Y; y >= 0; y--)
            {
                if (grid.TryGetCell(start.X, y, out var megaStart))
                {
                    if (megaStart!.Value == 'S')
                        timelines++;
                    break;
                }

                if (grid.TryGetCell(start.X - 1, y, out var hit))
                    timelines += ShootRay(hit!.Coord.Add(0, -1));
                if (grid.TryGetCell(start.X + 1, y, out var hit2))
                    timelines += ShootRay(hit2!.Coord.Add(0, -1));
            }

            cache[start] = timelines;
            return timelines;
        }

        return Enumerable.Range(0, grid.Width).Select((x) => ShootRay(new Coord2D<int>(x, grid.Height))).Sum();
    }
}