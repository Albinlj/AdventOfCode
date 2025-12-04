namespace _2025;

public class Day02
{

    [Fact]
    public void Test1()
    {
        Assert.Equal(1227775554, Part1("02-example.txt"));
        Assert.Equal(21139440284, Part1("02.txt"));
        Assert.Equal(4174379265, Part2("02-example.txt"));
        Assert.Equal(38731915928, Part2("02.txt"));
    }


    public static (long direction, long steps)[] ParseRanges(string inputfile)
    {
        var line = Utils.ReadInputLines(inputfile)[0];
        return line.Split(',').Select(pair =>
        {
            var range = pair.Split('-').Select(long.Parse).ToArray();
            return (range[0], range[1]);
        }).ToArray();
    }


    public long Part1(string inputfile)
    {
        bool IsValidId(long id)
        {
            var str = id.ToString();
            var mid = str.Length / 2;
            var (firstHalf, secondHalf) = (str[..mid], str[mid..]);
            
            return str.Length % 2 != 0 || firstHalf != secondHalf;
        }

        var ranges = ParseRanges(inputfile);
        return SumInvalidIds(ranges, IsValidId);
    }

    public long Part2(string inputfile)
    {
        bool IsValidId(long id)
        {
            var str = id.ToString();

            var chunkSizes = Enumerable.Range(1, str.Length / 2)
                .Where(size => str.Length % size == 0);

            bool HasRepeatingPattern(int size) =>
                str.Chunk(size).Select(c => new string(c)).Distinct().Count() == 1;

            return !chunkSizes.Any(HasRepeatingPattern);
        }

        var ranges = ParseRanges(inputfile);
        return SumInvalidIds(ranges, IsValidId);
    }

    public static long SumInvalidIds((long start, long end)[] ranges, Func<long, bool> isValid)
    {
        HashSet<long> ids = new();
        foreach (var (start, end) in ranges)
            for (var id = start; id <= end; id++)
                if (!isValid(id))
                    ids.Add(id);
        return ids.Sum();
    }
}