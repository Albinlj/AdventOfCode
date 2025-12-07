
namespace _2025;

public class Day05
{
    [Fact]
    public void Test1()
    {
        Assert.Equal(3, Part1("05-example.txt"));
        Assert.Equal(821, Part1("05.txt"));
        Assert.Equal(14, Part2("05-example.txt"));
        Assert.Equal(344771884978261, Part2("05.txt"));
    }



    public double Part1(string inputfile)
    {
        var sections = Utils.ReadInput(inputfile).Split("\n\n");
        var ranges = sections[0].Split("\n").Select(line =>
        {
            var nums = line.Split("-").Select(long.Parse).ToArray();
            return (start: nums[0], end: nums[1]);
        }).OrderBy(range => range.start);
        var ingredients = sections[1].Split("\n").Select(long.Parse);

        return ingredients.Count(ingredient => ranges.Any(range => ingredient >= range.start && ingredient <= range.end));
    }


    public double Part2(string inputfile)
    {
        var (ranges, _) = ParseInput(inputfile);
        var start = 0;

        var didMerge = false;
        do
        {
            didMerge = false;
            for (int i = start; i < ranges.Count - 1; i++)
            {
                start = i;
                var rangeA = ranges[i];
                var rangeB = ranges[i + 1];
                if (rangeA.end >= rangeB.start)
                {
                    ranges[i] = (rangeA.start, Math.Max(rangeA.end, rangeB.end));
                    ranges.RemoveAt(i + 1);
                    didMerge = true;
                    break;
                }
            }
        } while (didMerge);
        return ranges.Sum(range => range.end - range.start + 1);
    }
}