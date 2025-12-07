using System.Text.RegularExpressions;

namespace _2025;

public partial class Day06
{
    [Fact]
    public void Test1()
    {
        // Assert.Equal(4277556, Part1("06-example.txt"));
        // Assert.Equal(821, Part1("06.txt"));
        Assert.Equal(3263827, Part2("06-example.txt"));
        Assert.Equal(344771884978261, Part2("06.txt"));
    }


    public double Part1(string inputfile)
    {
        var lines = Utils.ReadInputLines(inputfile);
        var valueLines = lines[..^1];
        var operators = lines[^1].ToCharArray().Where(ch => !char.IsWhiteSpace(ch)).Reverse().ToArray();
        var numbers = valueLines.Select(line => line.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                                    .Select(long.Parse))
                                .Transpose();
        var problems = numbers.Zip(operators);

        return problems.Select((tuple) =>
        {
            var (values, op) = tuple;
            return op switch
            {
                '+' => values.Sum(),
                '*' => values.Aggregate((a, b) => a * b),
                _ => throw new ArgumentException($"Invalid operator: {op}")
            };
        }).Sum();
    }


    public double Part2(string inputfile)
    {
        var lines = Utils.ReadInputLines(inputfile);
        var operators = lines[^1].ToCharArray().Where(ch => !char.IsWhiteSpace(ch)).Reverse().ToArray();
        var valueLines = lines[..^1];
        var transposedValueLines = valueLines.Rotate90CounterClockwise().Select(line => string.Join("", line));
        var chunked = transposedValueLines.ChunkWhen(line => string.IsNullOrWhiteSpace(line));

        return chunked.Select((chunk, chunkIndex) =>
            chunk.Select(long.Parse).Aggregate((a, b) => operators[chunkIndex] == '*' ? a * b : a + b)
        ).Sum();
    }


    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespaceRegex();
}