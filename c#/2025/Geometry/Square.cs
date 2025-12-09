using System.Numerics;

public class Square<TCoord> : IEquatable<Square<TCoord>>
    where TCoord : INumber<TCoord>
{
    public Point2D<TCoord> A { get; }
    public Point2D<TCoord> B { get; }

    public Square(Point2D<TCoord> a, Point2D<TCoord> b)
    {
        A = a;
        B = b;
    }
    public double Area => (Math.Abs(double.CreateChecked(A.X - B.X)) + 1) * (Math.Abs(double.CreateChecked(A.Y - B.Y)) + 1);

    public TCoord MinX => TCoord.Min(A.X, B.X);
    public TCoord MaxX => TCoord.Max(A.X, B.X);
    public TCoord MinY => TCoord.Min(A.Y, B.Y);
    public TCoord MaxY => TCoord.Max(A.Y, B.Y);

    public Line<TCoord>[] Edges =>
    [
        new Line<TCoord>(new Point2D<TCoord>(MinX, MinY), new Point2D<TCoord>(MaxX, MinY)), // Top edge
        new Line<TCoord>(new Point2D<TCoord>(MinX, MaxY), new Point2D<TCoord>(MaxX, MaxY)), // Bottom edge
        new Line<TCoord>(new Point2D<TCoord>(MinX, MinY), new Point2D<TCoord>(MinX, MaxY)), // Left edge
        new Line<TCoord>(new Point2D<TCoord>(MaxX, MinY), new Point2D<TCoord>(MaxX, MaxY))  // Right edge
    ];

    public Square<TCoord> Dilate(TCoord amount)
    {
        // Dilate the square by the given amount
        // Positive amount expands outward, negative amount shrinks inward
        var newMinX = MinX - amount;
        var newMaxX = MaxX + amount;
        var newMinY = MinY - amount;
        var newMaxY = MaxY + amount;
        
        return new Square<TCoord>(
            new Point2D<TCoord>(newMinX, newMinY),
            new Point2D<TCoord>(newMaxX, newMaxY)
        );
    }

    public bool Intersects(Line<TCoord> line)
    {
        var coordA = line.A;
        var coordB = line.B;

        if (coordA.X == coordB.X)
        {
            var lineX = coordA.X;
            // Exclude lines on the edge (MinX or MaxX)
            if (lineX <= MinX || lineX >= MaxX) return false;

            var minLineY = TCoord.Min(coordA.Y, coordB.Y);
            var maxLineY = TCoord.Max(coordA.Y, coordB.Y);
            // Check if line's Y range overlaps with square's interior (excluding edges)
            if (minLineY.CompareTo(MinY) > 0 && minLineY.CompareTo(MaxY) < 0) return true;
            if (maxLineY.CompareTo(MinY) > 0 && maxLineY.CompareTo(MaxY) < 0) return true;
            if (minLineY.CompareTo(MinY) < 0 && maxLineY.CompareTo(MaxY) > 0) return true;
            return false;
        }

        if (coordA.Y == coordB.Y)
        {
            var lineY = coordA.Y;
            // Exclude lines on the edge (MinY or MaxY)
            if (lineY <= MinY || lineY >= MaxY) return false;

            var minLineX = TCoord.Min(coordA.X, coordB.X);
            var maxLineX = TCoord.Max(coordA.X, coordB.X);

            // Check if line's X range overlaps with square's interior (excluding edges)
            if (minLineX.CompareTo(MinX) > 0 && minLineX.CompareTo(MaxX) < 0) return true;
            if (maxLineX.CompareTo(MinX) > 0 && maxLineX.CompareTo(MaxX) < 0) return true;
            if (minLineX.CompareTo(MinX) < 0 && maxLineX.CompareTo(MaxX) > 0) return true;

            return false;
        }
        throw new Exception("Invalid line");
    }

    public bool Equals(Square<TCoord>? other)
    {
        if (other == null) return false;
        return A.Equals(other.A) && B.Equals(other.B);
    }

    public override bool Equals(object? obj) => Equals(obj as Square<TCoord>);

    public override int GetHashCode() => HashCode.Combine(A, B);

    public override string ToString() => $"Square({A}, {B})";
}

public class SquareTests
{
    [Fact]
    public void Constructor_CreatesSquareCorrectly()
    {
        var a = new Point2D<long>(0, 0);
        var b = new Point2D<long>(5, 10);
        var square = new Square<long>(a, b);
        Assert.Equal(a, square.A);
        Assert.Equal(b, square.B);
    }

    [Fact]
    public void MinX_MaxX_MinY_MaxY_CalculatedCorrectly()
    {
        var square = new Square<long>(new Point2D<long>(10, 20), new Point2D<long>(5, 15));
        Assert.Equal(5, square.MinX);
        Assert.Equal(10, square.MaxX);
        Assert.Equal(15, square.MinY);
        Assert.Equal(20, square.MaxY);
    }

    [Fact]
    public void Area_CalculatedCorrectly()
    {
        var square = new Square<long>(new Point2D<long>(0, 0), new Point2D<long>(4, 3));
        Assert.Equal(20.0, square.Area); // (Math.Abs(0-4) + 1) * (Math.Abs(0-3) + 1) = 5 * 4 = 20
    }


    [Fact]
    public void Area_IsOne_ForSingleUnitSquare()
    {
        var square = new Square<long>(new Point2D<long>(0, 0), new Point2D<long>(0, 0));
        Assert.Equal(1.0, square.Area);
    }

    [Fact]
    public void Area_CalculatedCorrectly_ForHorizontalLine()
    {
        var square = new Square<long>(new Point2D<long>(0, 0), new Point2D<long>(5, 0));
        Assert.Equal(6.0, square.Area); // (Math.Abs(0-5) + 1) * (Math.Abs(0-0) + 1) = 6 * 1 = 6
    }

    [Fact]
    public void Area_CalculatedCorrectly_ForVerticalLine()
    {
        var square = new Square<long>(new Point2D<long>(0, 0), new Point2D<long>(0, 5));
        Assert.Equal(6.0, square.Area); // (Math.Abs(0-0) + 1) * (Math.Abs(0-5) + 1) = 1 * 6 = 6
    }

    [Fact]
    public void Area_CalculatedCorrectly_ForReversedPoints()
    {
        var square1 = new Square<long>(new Point2D<long>(0, 0), new Point2D<long>(3, 2));
        var square2 = new Square<long>(new Point2D<long>(3, 2), new Point2D<long>(0, 0));
        Assert.Equal(square1.Area, square2.Area);
        Assert.Equal(12.0, square1.Area); // (Math.Abs(0-3) + 1) * (Math.Abs(0-2) + 1) = 4 * 3 = 12
    }

    [Fact]
    public void Area_CalculatedCorrectly_WithNegativeCoordinates()
    {
        var square = new Square<long>(new Point2D<long>(-5, -3), new Point2D<long>(-2, -1));
        Assert.Equal(12.0, square.Area); // (Math.Abs(-5-(-2)) + 1) * (Math.Abs(-3-(-1)) + 1) = 4 * 3 = 12
    }

    [Fact]
    public void Area_CalculatedCorrectly_ForLargeSquare()
    {
        var square = new Square<long>(new Point2D<long>(0, 0), new Point2D<long>(10, 10));
        Assert.Equal(121.0, square.Area); // (Math.Abs(0-10) + 1) * (Math.Abs(0-10) + 1) = 11 * 11 = 121
    }

    [Fact]
    public void Area_CalculatedCorrectly_ForRectangle()
    {
        var square = new Square<long>(new Point2D<long>(1, 2), new Point2D<long>(4, 6));
        Assert.Equal(20.0, square.Area); // (Math.Abs(1-4) + 1) * (Math.Abs(2-6) + 1) = 4 * 5 = 20
    }


    [Fact]
    public void Intersects_ReturnsTrue_ForVerticalLineInside()
    {
        var square = new Square<long>(new Point2D<long>(0, 0), new Point2D<long>(5, 5));
        var line = new Line<long>(new Point2D<long>(2, 1), new Point2D<long>(2, 4));
        Assert.True(square.Intersects(line));
    }

    [Fact]
    public void Intersects_ReturnsTrue_ForHorizontalLineInside()
    {
        var square = new Square<long>(new Point2D<long>(0, 0), new Point2D<long>(5, 5));
        var line = new Line<long>(new Point2D<long>(1, 2), new Point2D<long>(4, 2));
        Assert.True(square.Intersects(line));
    }

    [Fact]
    public void Intersects_ReturnsTrue_ForLineSpanningSquare()
    {
        var square = new Square<long>(new Point2D<long>(2, 2), new Point2D<long>(4, 4));
        var line = new Line<long>(new Point2D<long>(1, 3), new Point2D<long>(5, 3)); // Horizontal line spanning
        Assert.True(square.Intersects(line));
    }

    [Fact]
    public void Intersects_ReturnsFalse_ForLineOutside()
    {
        var square = new Square<long>(new Point2D<long>(2, 2), new Point2D<long>(4, 4));
        var line1 = new Line<long>(new Point2D<long>(1, 1), new Point2D<long>(1, 2)); // Vertical line left of square
        var line2 = new Line<long>(new Point2D<long>(5, 3), new Point2D<long>(5, 4)); // Vertical line right of square
        Assert.False(square.Intersects(line1));
        Assert.False(square.Intersects(line2));
    }

    [Fact]
    public void Intersects_ReturnsTrue_ForLineWithEndpointInside()
    {
        var square = new Square<long>(new Point2D<long>(2, 2), new Point2D<long>(4, 4));
        var line = new Line<long>(new Point2D<long>(3, 1), new Point2D<long>(3, 3)); // Vertical line with endpoint at y=3 (inside)
        Assert.True(square.Intersects(line));
    }

    [Fact]
    public void Equals_ReturnsTrue_ForSameSquares()
    {
        var square1 = new Square<long>(new Point2D<long>(0, 0), new Point2D<long>(5, 5));
        var square2 = new Square<long>(new Point2D<long>(0, 0), new Point2D<long>(5, 5));
        Assert.True(square1.Equals(square2));
    }

    [Fact]
    public void Equals_ReturnsFalse_ForDifferentSquares()
    {
        var square1 = new Square<long>(new Point2D<long>(0, 0), new Point2D<long>(5, 5));
        var square2 = new Square<long>(new Point2D<long>(0, 0), new Point2D<long>(5, 6));
        Assert.False(square1.Equals(square2));
    }

    [Fact]
    public void ToString_FormatsCorrectly()
    {
        var square = new Square<long>(new Point2D<long>(0, 0), new Point2D<long>(5, 5));
        Assert.Equal("Square((0, 0), (5, 5))", square.ToString());
    }
}
