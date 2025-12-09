using System.Collections;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;

namespace _2025;

public partial class Day09
{
    [Fact]
    public void Test1()
    {
        // Assert.Equal(50, Part1("09-example.txt"));
        // Assert.NotEqual(2147417425, Part1("09.txt"));
        // Assert.Equal(0, Part1("09.txt"));
        Assert.Equal(24, Part2("09-example.txt"));
        Assert.NotEqual(4525319552, Part2("09.txt")); // too high
        Assert.NotEqual(4579260480, Part2("09.txt")); // not correct
        Assert.NotEqual(4629432496, Part2("09.txt")); // not correct
        Assert.NotEqual(1516798690, Part2("09.txt")); // too low
        // Assert.NotEqual(1613305596, Part2("09.txt")); // too low
        Assert.Equal(0, Part2("09.txt"));
    }


    private static Point2D<long>[] ParsePoints(string inputfile) =>
     Utils.ReadInputLines(inputfile)
        .Select(line => line.Split(',').Select(long.Parse).ToArray())
        .Select(coord => new Point2D<long>(coord[0], coord[1])).ToArray();

    public static double Part1(string inputfile) =>
        ParsePoints(inputfile)
            .Pairs()
            .Select(pair => new Square<long>(pair.Item1, pair.Item2))
            .Max(square => square.Area);

    public static double Part2(string inputfile)
    {
        var points = ParsePoints(inputfile);
        var lines = points
                    .Window(2, true)
                    .Select(window => new Line<long>(window.First(), window.Last()))
                    .ToList();

        var squares = points
                    .Pairs()
                    .Select(pair => new Square<long>(pair.Item1, pair.Item2))
                    .OrderByDescending(square => square.Area);

        var biggestSquare = squares.First(square =>
        {
            var dilated = square.Dilate(-1);
            return !lines.Any(line => dilated.Intersects(line));
        });

        return biggestSquare.Area;
    }
}