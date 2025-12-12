
using System.Security.Cryptography.X509Certificates;

namespace _2025;

public partial class Day12
{

    [Fact]
    public void Test1()
    {
        Assert.NotEqual(477, Part1("12.txt")); // too low
        Assert.Equal(708, Part1("12.txt"));
        // Assert.Equal(2, Part2("12-example-2.txt"));
        // Assert.Equal(545394698933400, Part2("12.txt"));
    }



    public static double Part1(string inputfile)
    {
        List<int> pieceSizes = [7, 5, 7, 6, 7, 7];
        var things = Utils.ReadInputLines(inputfile).Skip(30).Select(line =>
        {
            var parts = line.Split(": ");
            var area = parts[0].Split('x').Select(int.Parse).Product();
            var counts = parts[1].Split(' ').Select(int.Parse).ToArray();

            return (area, counts);
        });

        return things.Count((thing) => thing.counts.Select((count, index) => count * pieceSizes[index]).Sum() <= thing.area);
    }




}