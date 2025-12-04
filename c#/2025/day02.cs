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
            if (str.Length % 2 != 0)
                return true;
            var firstHalf = str.Substring(0, str.Length / 2);
            var secondHalf = str.Substring(str.Length / 2);
            return firstHalf != secondHalf;
        }

        var ranges = ParseRanges(inputfile);
        return SumInvalidIds(ranges, IsValidId);
    }

    public long Part2(string inputfile)
    {
        bool IsValidId(long id)
        {
            var str = id.ToString();

            var chunkSize = str.Length / 2;
            while (chunkSize >= 1)
            {
                if (str.Length % chunkSize != 0)
                {
                    chunkSize--;
                    continue;
                }

                var parts = str.Chunk(chunkSize).Select(c => string.Join("", c)).ToHashSet();
                if (parts.Count == 1)
                    return false;

                chunkSize--;
            }

            return true;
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