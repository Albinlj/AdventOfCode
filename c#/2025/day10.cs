using System.Collections;
using System.IO;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Z3;
using Newtonsoft.Json.Schema;
using Xunit;
using Xunit.Abstractions;

namespace _2025;

public partial class Day10
{

    [Fact]
    public void Test1()
    {
        Assert.Equal(2, SolveButtons1("[.##.] (3) (1,3) (2) (2,3) (0,2) (0,1) {3,5,4,7}"));
        Assert.Equal(3, SolveButtons1("[...#.] (0,2,3,4) (2,3) (0,4) (0,1,2) (1,2,3,4) {7,5,12,7,2}"));
        Assert.Equal(2, SolveButtons1("[.###.#] (0,1,2,3,4) (0,3,4) (0,1,2,4,5) (1,2) {10,11,11,5,10,5}"));
        Assert.Equal(7, Part1("10-example.txt"));
        Assert.Equal(550, Part1("10.txt"));

        Assert.Equal(10, SolveButtons2("[.##.] (3) (1,3) (2) (2,3) (0,2) (0,1) {3,5,4,7}"));
        Assert.Equal(12, SolveButtons2("[...#.] (0,2,3,4) (2,3) (0,4) (0,1,2) (1,2,3,4) {7,5,12,7,2}"));
        Assert.Equal(11, SolveButtons2("[.###.#] (0,1,2,3,4) (0,3,4) (0,1,2,4,5) (1,2) {10,11,11,5,10,5}"));
        Assert.Equal(138, SolveButtons2("[#..#.] (3,4) (2,3) (0,2) (1,2,4) (1,2,3) (1) {103,34,138,16,19}"));
        Assert.Equal(32, SolveButtons2("[#.#..#] (1,2,4,5) (0,1,2,4,5) (1,2) (1,3) (1,2,3,4) {11,32,30,9,24,17}"));
        Assert.Equal(33, Part2("10-example.txt"));

        Assert.Equal(20042, Part2("10.txt"));
    }



    public static double Part1(string inputfile) =>
        Utils.ReadInputLines(inputfile).Select(SolveButtons1).Sum();

    public static double Part2(string inputfile) =>
        Utils.ReadInputLines(inputfile).Select(SolveButtons2).Sum();

    private static double SolveButtons1(string line)
    {
        var lightInt = Regex.Match(line, @"\[([.#]+)\]").Groups[1].Value
            .Select((c, i) => c == '#' ? 1 << i : 0)
            .Aggregate(0, (acc, x) => acc | x);

        var buttonInts = Regex.Matches(line, @"\(([^)]+)\)")
            .Select(m => m.Groups[1].Value.Split(',').Select(int.Parse)
            .Aggregate(0, (acc, x) => acc | (1 << x)));

        return buttonInts.Combinations().First(combo => combo.Aggregate(0, (acc, x) => acc ^ x) == lightInt).Count();
    }


    private static double SolveButtons2(string line)
    {
        var buttons = Regex.Matches(line, @"\(([^)]+)\)")
            .Select(m => m.Groups[1].Value.Split(',').Select(int.Parse).ToList())
            .ToList();

        var joltages = Regex.Match(line, @"\{([0-9,]+)\}").Groups[1].Value.Split(',').Select(int.Parse).ToList();

        using var ctx = new Context();
        using var opt = ctx.MkOptimize();

        var presses = buttons.Select((_, i) => ctx.MkIntConst($"p_{i}")).ToArray();
        presses.ToList().ForEach(p => opt.Add(ctx.MkGe(p, ctx.MkInt(0))));

        for (int pos = 0; pos < joltages.Count; pos++)
        {
            var affecting = buttons.Select((btn, i) => btn.Contains(pos) ? presses[i] : null)
                .Where(p => p != null).Cast<ArithExpr>().ToArray();
            if (affecting.Length == 0 && joltages[pos] > 0) return 0;
            if (affecting.Length > 0) opt.Add(ctx.MkEq(ctx.MkAdd(affecting), ctx.MkInt(joltages[pos])));
        }

        opt.MkMinimize(ctx.MkAdd(presses.Cast<ArithExpr>().ToArray()));
        if (opt.Check() == Status.SATISFIABLE)
            return presses.Sum(p => ((IntNum)opt.Model.Evaluate(p)).Int);
        return 0;
    }
}