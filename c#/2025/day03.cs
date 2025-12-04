using System.Text.Json;

namespace _2025;

public class Day03
{
    [Fact]
    public void Test1()
    {
        Assert.Equal(357, Part1("03-example.txt"));
        Assert.Equal(21139440284, Part1("03.txt"));
        Assert.Equal(3121910778619, Part2("03-example.txt"));
        Assert.Equal(171846613143331, Part2("03.txt"));
    }

    private static double[][] ParseBatteries(string inputfile)
    {
        return Utils.ReadInputLines(inputfile).Select(line => line.Select(char.GetNumericValue).ToArray())
            .ToArray();
    }

    public double Part1(string inputfile)
    {
        var banks = ParseBatteries(inputfile);

        return banks.Sum(bank =>
        {
            var a = bank.SkipLast(1).Max();
            var indexOfA = bank.IndexOf(a);
            var b = bank.Skip(indexOfA + 1).Max();
            return a * 10 + b;
        });
    }


    public double Part2(string inputfile)
    {
        var banks = ParseBatteries(inputfile);

        return banks.Sum((bank) =>
        {
            var sum = 0L;
            var skip = 0;

            for (var i = 12; i > 0; i--)
            {
                var allowedBatteries = bank.Skip(skip).SkipLast(i - 1).ToList();
                var maxAvailable = allowedBatteries.Max();
                skip += allowedBatteries.IndexOf(maxAvailable) + 1;
                sum += (long)(maxAvailable * Math.Pow(10, i - 1));
            }

            return sum;
        });
    }
}