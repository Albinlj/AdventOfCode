
using System.Security.Cryptography.X509Certificates;

namespace _2025;

public partial class Day11
{

    [Fact]
    public void Test1()
    {
        Assert.Equal(5, Part1("11-example.txt"));
        Assert.Equal(708, Part1("11.txt"));
        Assert.Equal(2, Part2("11-example-2.txt"));
        Assert.Equal(545394698933400, Part2("11.txt"));
    }


    private static Dictionary<string, string[]> Parse(string inputfile) => Utils.ReadInputLines(inputfile).Select(line => line.Split(": ")).ToDictionary(pair => pair[0], pair => pair[1].Split(' '));

    public static double Part1(string inputfile)
    {
        var devices = Parse(inputfile);

        return Recurse("you", []);

        double Recurse(string currentDevice, HashSet<string> visited)
        {
            if (currentDevice == "out")
                return 1;

            return devices[currentDevice]
                .Select(next => Recurse(next, new HashSet<string>(visited) { currentDevice }))
                .Sum();
        }
    }


    public static double Part2(string inputfile)
    {
        var devices = Parse(inputfile);

        Dictionary<(string, bool, bool), double> memo = [];
        return Recurse("svr", false, false);

        double Recurse(string position, bool didVisitDAC, bool didVisitFFT)
        {
            if (memo.TryGetValue((position, didVisitDAC, didVisitFFT), out var value))
                return value;

            if (position == "out")
                return didVisitDAC && didVisitFFT ? 1 : 0;

            return memo[(position, didVisitDAC, didVisitFFT)] = devices[position]
                .Select(next => Recurse(next, didVisitDAC || position == "dac", didVisitFFT || position == "fft"))
                .Sum();
        }
    }


}