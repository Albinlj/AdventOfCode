using System.Collections;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;

namespace _2025;

public partial class Day08
{
    [Fact]
    public void Test1()
    {
        // Assert.Equal(40, Part1("08-example.txt", 10));
        // Assert.Equal(62186, Part1("08.txt", 1000));
        Assert.Equal(25272, Part2("08-example.txt"));
        Assert.Equal(0, Part2("08.txt"));
    }


    public double Part1(string inputfile, int maxPairs)
    {
        var coords = Utils.ReadInputLines(inputfile).Select(line => line.Split(',').Select(int.Parse).ToArray()).Select(coord => new Point3D<int>(coord[0], coord[1], coord[2])).ToArray();
        var pairs = coords.Pairs().Select(pair =>
        {
            var (box1, box2) = pair;
            var distance = box1.Distance(box2);
            return (box1, box2, distance);
        }).OrderBy(pair => pair.distance).ToArray();

        var circuits = new List<HashSet<Point3D<int>>>();

        foreach (var (box1, box2, distance) in pairs.Take(maxPairs))
        {
            var subGraphA = circuits.Find(graph => graph.Contains(box1));
            var subGraphB = circuits.Find(graph => graph.Contains(box2));

            switch ((subGraphA is null, subGraphB is null))
            {
                case (true, true):
                    circuits.Add(new HashSet<Point3D<int>>() { box1, box2 });
                    break;
                case (true, false):
                    subGraphB!.Add(box1);
                    break;
                case (false, true):
                    subGraphA!.Add(box2);
                    break;
                case (false, false) when subGraphA != subGraphB:
                    subGraphA!.UnionWith(subGraphB!);
                    circuits.Remove(subGraphB!);
                    break;
            }
        }

        return circuits.Select(graph => graph.Count).OrderDescending().Take(3).Product();
    }

    public double Part2(string inputfile)
    {
        var coords = Utils.ReadInputLines(inputfile).Select(line => line.Split(',').Select(double.Parse).ToArray()).Select(coord => new Point3D<double>(coord[0], coord[1], coord[2])).ToArray();
        var pairs = coords.Pairs().Select(pair =>
        {
            var (box1, box2) = pair;
            var distance = box1.Distance(box2);
            return (box1, box2, distance);
        }).OrderBy(pair => pair.distance).ToArray();

        var circuits = new List<HashSet<Point3D<double>>>();

        foreach (var (box1, box2, distance) in pairs)
        {
            var subGraphA = circuits.Find(graph => graph.Contains(box1));
            var subGraphB = circuits.Find(graph => graph.Contains(box2));

            switch ((subGraphA is null, subGraphB is null))
            {
                case (true, true):
                    circuits.Add(new HashSet<Point3D<double>> { box1, box2 });
                    break;
                case (true, false):
                    subGraphB!.Add(box1);
                    break;
                case (false, true):
                    subGraphA!.Add(box2);
                    break;
                case (false, false) when subGraphA != subGraphB:
                    subGraphA!.UnionWith(subGraphB!);
                    circuits.Remove(subGraphB!);
                    break;
            }

            if (circuits.Count == 1 && circuits.First().Count == coords.Length)
            {
                return box1.X * box2.X;
            }
        }

        return circuits.Select(graph => graph.Count).OrderDescending().Take(3).Product();
    }

}