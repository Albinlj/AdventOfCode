using System.Numerics;

public class Line<TCoord> : IEquatable<Line<TCoord>>
    where TCoord : INumber<TCoord>
{
    public Point2D<TCoord> A { get; }
    public Point2D<TCoord> B { get; }

    public Line(Point2D<TCoord> a, Point2D<TCoord> b)
    {
        A = a;
        B = b;
    }
    public bool IsVertical => A.X == B.X;
    public bool IsHorizontal => A.Y == B.Y;


    public TCoord MaxX => TCoord.Max(A.X, B.X);
    public TCoord MinX => TCoord.Min(A.X, B.X);
    public TCoord MaxY => TCoord.Max(A.Y, B.Y);
    public TCoord MinY => TCoord.Min(A.Y, B.Y);


    public bool Equals(Line<TCoord>? other)
    {
        if (other == null) return false;
        return A.Equals(other.A) && B.Equals(other.B);
    }

    public override bool Equals(object? obj) => Equals(obj as Line<TCoord>);

    public override int GetHashCode() => HashCode.Combine(A, B);

    public override string ToString() => $"Line({A}, {B})";

    public static bool TryMergeLines(Line<TCoord> line1, Line<TCoord> line2, out Line<TCoord> merged)
    {
        merged = line1;

        // Both vertical (same X)
        if (line1.A.X == line1.B.X && line2.A.X == line2.B.X && line1.A.X == line2.A.X)
        {
            if (line1.B.Equals(line2.A))
            {
                merged = new Line<TCoord>(line1.A, line2.B);
                return true;
            }
            else if (line1.A.Equals(line2.B))
            {
                merged = new Line<TCoord>(line2.A, line1.B);
                return true;
            }
        }
        // Both horizontal (same Y)
        else if (line1.A.Y == line1.B.Y && line2.A.Y == line2.B.Y && line1.A.Y == line2.A.Y)
        {
            if (line1.B.Equals(line2.A))
            {
                merged = new Line<TCoord>(line1.A, line2.B);
                return true;
            }
            else if (line1.A.Equals(line2.B))
            {
                merged = new Line<TCoord>(line2.A, line1.B);
                return true;
            }
        }

        return false;
    }

    public static IEnumerable<Line<TCoord>> MergeLines(IEnumerable<Line<TCoord>> lines)
    {
        var lineList = lines.ToList();
        if (lineList.Count == 0) yield break;

        bool mergedAny;
        do
        {
            mergedAny = false;
            for (int i = 0; i < lineList.Count && !mergedAny; i++)
            {
                for (int j = i + 1; j < lineList.Count && !mergedAny; j++)
                {
                    if (TryMergeLines(lineList[i], lineList[j], out var merged))
                    {
                        lineList.RemoveAt(j);
                        lineList.RemoveAt(i);
                        lineList.Add(merged);
                        mergedAny = true;
                    }
                }
            }
        } while (mergedAny);

        foreach (var line in lineList)
        {
            yield return line;
        }
    }

}

public class LineTests
{
    [Fact]
    public void Constructor_CreatesLineCorrectly()
    {
        var a = new Point2D<long>(0, 0);
        var b = new Point2D<long>(5, 10);
        var line = new Line<long>(a, b);
        Assert.Equal(a, line.A);
        Assert.Equal(b, line.B);
    }

    [Fact]
    public void Equals_ReturnsTrue_ForSameLines()
    {
        var line1 = new Line<long>(new Point2D<long>(0, 0), new Point2D<long>(5, 5));
        var line2 = new Line<long>(new Point2D<long>(0, 0), new Point2D<long>(5, 5));
        Assert.True(line1.Equals(line2));
    }

    [Fact]
    public void Equals_ReturnsFalse_ForDifferentLines()
    {
        var line1 = new Line<long>(new Point2D<long>(0, 0), new Point2D<long>(5, 5));
        var line2 = new Line<long>(new Point2D<long>(0, 0), new Point2D<long>(5, 6));
        Assert.False(line1.Equals(line2));
    }

    [Fact]
    public void ToString_FormatsCorrectly()
    {
        var line = new Line<long>(new Point2D<long>(0, 0), new Point2D<long>(5, 5));
        Assert.Equal("Line((0, 0), (5, 5))", line.ToString());
    }

}