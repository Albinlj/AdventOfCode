public class GridTests
{
    private static Grid<int, char> CreateSimpleGrid(string input) =>
        new(input, new Grid<int, char>.Config());

    [Fact]
    public void Constructor_ParsesGridCorrectly()
    {
        var grid = CreateSimpleGrid("ab\ncd");

        Assert.Equal(4, grid.Cells.Count);
        Assert.Equal('a', grid.GetCell(0, 0)!.Value);
        Assert.Equal('b', grid.GetCell(1, 0)!.Value);
        Assert.Equal('c', grid.GetCell(0, 1)!.Value);
        Assert.Equal('d', grid.GetCell(1, 1)!.Value);
    }

    [Fact]
    public void GetCell_ReturnsNull_WhenOutOfBounds()
    {
        var grid = CreateSimpleGrid("ab\ncd");

        Assert.Null(grid.GetCell(5, 5));
        Assert.Null(grid.GetCell(-1, 0));
    }

    [Fact]
    public void GetCell_ReturnsCellWithGridReference()
    {
        var grid = CreateSimpleGrid("ab");

        var cell = grid.GetCell(0, 0);

        Assert.NotNull(cell);
        Assert.Same(grid, cell.Grid);
    }

    [Fact]
    public void GetNeighbors_ReturnsAllNeighbors_ForCenterCell()
    {
        var grid = CreateSimpleGrid("abc\ndef\nghi");

        var neighbors = grid.GetNeighbors(1, 1);

        Assert.Equal(8, neighbors.Count());
        var values = neighbors.Select(n => n.Value).OrderBy(v => v).ToList();
        Assert.Equal(['a', 'b', 'c', 'd', 'f', 'g', 'h', 'i'], values);
    }

    [Fact]
    public void GetNeighbors_ReturnsCornerNeighbors_ForCornerCell()
    {
        var grid = CreateSimpleGrid("ab\ncd");

        var neighbors = grid.GetNeighbors(0, 0);

        Assert.Equal(3, neighbors.Count());
        var values = neighbors.Select(n => n.Value).OrderBy(v => v).ToList();
        Assert.Equal(['b', 'c', 'd'], values);
    }

    [Fact]
    public void GetNeighbors_ReturnsEmpty_ForIsolatedCell()
    {
        var grid = CreateSimpleGrid("a");

        var neighbors = grid.GetNeighbors(0, 0);

        Assert.Empty(neighbors);
    }

    [Fact]
    public void Constructor_WorksWithCustomValueParser()
    {
        var grid = new Grid<int, int>(
            "12\n34",
            new Grid<int, int>.Config { ValueParser = ch => ch - '0' }
        );

        Assert.Equal(1, grid.GetCell(0, 0)!.Value);
        Assert.Equal(4, grid.GetCell(1, 1)!.Value);
    }

    [Fact]
    public void GetEnumerator_IteratesAllCells()
    {
        var grid = CreateSimpleGrid("ab\ncd");

        var count = grid.Cells.Values.Count();

        Assert.Equal(4, count);
    }
}
