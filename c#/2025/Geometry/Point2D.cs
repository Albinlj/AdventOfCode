using System.Numerics;

public class Point2D<TCoord> : IEquatable<Point2D<TCoord>>
    where TCoord : INumber<TCoord>
{
    public TCoord X { get; }
    public TCoord Y { get; }

    public Point2D(TCoord x, TCoord y)
    {
        X = x;
        Y = y;
    }

    public Point2D<TCoord> Add(TCoord dx, TCoord dy) => new(X + dx, Y + dy);

    public bool Equals(Point2D<TCoord>? other)
    {
        if (other == null) return false;
        return X == other.X && Y == other.Y;
    }

    public override bool Equals(object? obj) => Equals(obj as Point2D<TCoord>);

    public override int GetHashCode() => HashCode.Combine(X, Y);

    public override string ToString() => $"({X}, {Y})";
}

public class Point2DTests
{
    [Fact]
    public void Constructor_CreatesCoordCorrectly()
    {
        var coord = new Point2D<int>(5, 10);
        Assert.Equal(5, coord.X);
        Assert.Equal(10, coord.Y);
    }

    [Fact]
    public void Equals_ReturnsTrue_ForSameCoords()
    {
        var coord1 = new Point2D<int>(5, 10);
        var coord2 = new Point2D<int>(5, 10);
        Assert.True(coord1.Equals(coord2));
    }

    [Fact]
    public void Equals_ReturnsFalse_ForDifferentCoords()
    {
        var coord1 = new Point2D<int>(5, 10);
        var coord2 = new Point2D<int>(5, 11);
        Assert.False(coord1.Equals(coord2));
    }

    [Fact]
    public void Add_ReturnsNewCoord()
    {
        var coord = new Point2D<int>(5, 10);
        var result = coord.Add(3, -2);
        Assert.Equal(8, result.X);
        Assert.Equal(8, result.Y);
        Assert.Equal(5, coord.X); // Original unchanged
        Assert.Equal(10, coord.Y);
    }

    [Fact]
    public void ToString_FormatsCorrectly()
    {
        var coord = new Point2D<int>(5, 10);
        Assert.Equal("(5, 10)", coord.ToString());
    }
}
