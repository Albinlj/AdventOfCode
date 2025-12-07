namespace _2025;

using Xunit;

public class UtilsTests
{
    [Fact]
    public void Rotate90CounterClockwise_3x3SquareMatrix_RotatesCorrectly()
    {
        // Arrange: abc
        //          def
        //          ghi
        var input = new[] 
        { 
            new[] { 'a', 'b', 'c' },
            new[] { 'd', 'e', 'f' },
            new[] { 'g', 'h', 'i' }
        };
        
        // Act
        var result = input.Rotate90CounterClockwise().Select(row => row.ToArray()).ToArray();
        
        // Assert: Expected result after 90° CCW rotation:
        //         cfi
        //         beh
        //         adg
        Assert.Equal(3, result.Length);
        Assert.Equal(new[] { 'c', 'f', 'i' }, result[0]);
        Assert.Equal(new[] { 'b', 'e', 'h' }, result[1]);
        Assert.Equal(new[] { 'a', 'd', 'g' }, result[2]);
    }

    [Fact]
    public void Rotate90CounterClockwise_StringArray_RotatesCorrectly()
    {
        // Arrange
        var input = new[] { "abc", "def", "ghi" };
        
        // Act - treating strings as IEnumerable<char>
        var result = input.Rotate90CounterClockwise()
            .Select(row => new string(row.ToArray()))
            .ToArray();
        
        // Assert
        Assert.Equal(new[] { "cfi", "beh", "adg" }, result);
    }

    [Fact]
    public void Rotate90CounterClockwise_2x3RectangularMatrix_RotatesCorrectly()
    {
        // Arrange: ab
        //          cd
        //          ef
        var input = new[] { "ab", "cd", "ef" };
        
        // Act
        var result = input.Rotate90CounterClockwise()
            .Select(row => new string(row.ToArray()))
            .ToArray();
        
        // Assert: Expected result after 90° CCW rotation:
        //         bdf
        //         ace
        Assert.Equal(new[] { "bdf", "ace" }, result);
    }

    [Fact]
    public void Rotate90CounterClockwise_3x2RectangularMatrix_RotatesCorrectly()
    {
        // Arrange: abc
        //          def
        var input = new[] { "abc", "def" };
        
        // Act
        var result = input.Rotate90CounterClockwise()
            .Select(row => new string(row.ToArray()))
            .ToArray();
        
        // Assert: Expected result after 90° CCW rotation:
        //         cf
        //         be
        //         ad
        Assert.Equal(new[] { "cf", "be", "ad" }, result);
    }

    [Fact]
    public void Rotate90CounterClockwise_SingleRow_BecomesColumn()
    {
        // Arrange: abc
        var input = new[] { "abc" };
        
        // Act
        var result = input.Rotate90CounterClockwise()
            .Select(row => new string(row.ToArray()))
            .ToArray();
        
        // Assert: Expected result after 90° CCW rotation:
        //         c
        //         b
        //         a
        Assert.Equal(new[] { "c", "b", "a" }, result);
    }

    [Fact]
    public void Rotate90CounterClockwise_SingleColumn_BecomesRow()
    {
        // Arrange: a
        //          b
        //          c
        var input = new[] { "a", "b", "c" };
        
        // Act
        var result = input.Rotate90CounterClockwise()
            .Select(row => new string(row.ToArray()))
            .ToArray();
        
        // Assert: Expected result after 90° CCW rotation:
        //         abc
        Assert.Single(result);
        Assert.Equal("abc", result[0]);
    }

    [Fact]
    public void Rotate90CounterClockwise_EmptyInput_ReturnsEmpty()
    {
        // Arrange
        var input = Array.Empty<string>();
        
        // Act
        var result = input.Rotate90CounterClockwise().ToArray();
        
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public void Rotate90CounterClockwise_SingleElement_ReturnsSingleElement()
    {
        // Arrange: x
        var input = new[] { "x" };
        
        // Act
        var result = input.Rotate90CounterClockwise()
            .Select(row => new string(row.ToArray()))
            .ToArray();
        
        // Assert: x
        Assert.Single(result);
        Assert.Equal("x", result[0]);
    }

    [Fact]
    public void Rotate90CounterClockwise_IntegerMatrix_RotatesCorrectly()
    {
        // Arrange: 1 2 3
        //          4 5 6
        var input = new[] 
        { 
            new[] { 1, 2, 3 },
            new[] { 4, 5, 6 }
        };
        
        // Act
        var result = input.Rotate90CounterClockwise()
            .Select(row => row.ToArray())
            .ToArray();
        
        // Assert: Expected result after 90° CCW rotation:
        //         3 6
        //         2 5
        //         1 4
        Assert.Equal(3, result.Length);
        Assert.Equal(new[] { 3, 6 }, result[0]);
        Assert.Equal(new[] { 2, 5 }, result[1]);
        Assert.Equal(new[] { 1, 4 }, result[2]);
    }

    [Fact]
    public void Rotate90CounterClockwise_FourRotations_ReturnsOriginal()
    {
        // Arrange
        var input = new[] { "abc", "def", "ghi" };
        
        // Act - rotate 4 times (360 degrees)
        var result = input
            .Rotate90CounterClockwise()
            .Rotate90CounterClockwise()
            .Rotate90CounterClockwise()
            .Rotate90CounterClockwise()
            .Select(row => new string(row.ToArray()))
            .ToArray();
        
        // Assert - should be back to original
        Assert.Equal(input, result);
    }

    [Fact]
    public void Rotate90CounterClockwise_WithNumbers_VisualTest()
    {
        // This test helps visualize the rotation with numbers
        // Arrange: 1 2
        //          3 4
        var input = new[] 
        { 
            new[] { 1, 2 },
            new[] { 3, 4 }
        };
        
        // Act
        var result = input.Rotate90CounterClockwise()
            .Select(row => row.ToArray())
            .ToArray();
        
        // Assert: Expected result after 90° CCW rotation:
        //         2 4
        //         1 3
        Assert.Equal(2, result.Length);
        Assert.Equal(new[] { 2, 4 }, result[0]);
        Assert.Equal(new[] { 1, 3 }, result[1]);
    }

    [Fact]
    public void Rotate90CounterClockwise_HelloWorld_RotatesCorrectly()
    {
        // This test shows what happens with ["hello", "world"]
        // Arrange: hello
        //          world
        var input = new[] { "hello", "world" };
        
        // Act
        var result = input.Rotate90CounterClockwise()
            .Select(row => new string(row.ToArray()))
            .ToArray();
        
        // Assert: Expected result after 90° CCW rotation:
        //         od
        //         rl
        //         lr
        //         lo
        //         ew
        Assert.Equal(5, result.Length);
        Assert.Equal("od", result[0]);
        Assert.Equal("ll", result[1]);
        Assert.Equal("lr", result[2]);
        Assert.Equal("eo", result[3]);
        Assert.Equal("hw", result[4]);
    }
}
