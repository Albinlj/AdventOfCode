using System;
using System.Collections;
using System.Numerics;

public class Grid<TCoord, TValue> 
    where TCoord : IBinaryInteger<TCoord>
{
    public class Config
    {
        public Func<char, TValue?>? ValueParser { get; init; }
        public Func<int, int, (int x, int y)> CoordParser { get; init; } = (x, y) => (x, y);
        public Func<TValue?, bool>? FilterFunction { get; init; }
    }

    public class Cell
    {
        public Grid<TCoord, TValue> Grid { get; init; }
        public Point2D<TCoord> Coord { get; init; }

        public Cell(Grid<TCoord, TValue> grid, TValue value, Point2D<TCoord> coord)
        {
            Grid = grid;
            Value = value;
            Coord = coord;
        }

        public TValue Value { get; init; }
    }

    public int Width { get; }
    public int Height { get; }

    public Dictionary<Point2D<TCoord>, Cell> Cells { get; init; }

    public Grid(
        string multiLineInput,
        Config config
    )
    {
        var valueParser = config.ValueParser ?? (typeof(TValue) == typeof(char)
            ? (Func<char, TValue?>)(ch => (TValue)(object)ch)
            : throw new ArgumentException("ValueParser is required when TValue is not char"));

        var rawCells = multiLineInput
            .Trim()
            .Split('\n')
            .SelectMany((line, y) => line.ToCharArray().Select((ch, x) =>
            {
                var (parsedX, parsedY) = config.CoordParser(x, y);
                var value = valueParser(ch);
                return (x: parsedX, y: parsedY, value);
            }))
            .ToList();

        Width = rawCells.Max(c => c.x) + 1;
        Height = rawCells.Max(c => c.y) + 1;

        var filter = config.FilterFunction ?? (v => v != null);
        Cells = rawCells
            .Where(c => filter(c.value))
            .ToDictionary(
                c => new Point2D<TCoord>(TCoord.CreateChecked(c.x), TCoord.CreateChecked(c.y)),
                c => new Cell(this, c.value!, new Point2D<TCoord>(TCoord.CreateChecked(c.x), TCoord.CreateChecked(c.y)))
            );
    }

    public Cell? GetCell(Point2D<TCoord> coord) => Cells.GetValueOrDefault(coord);

    public Cell? GetCell(TCoord x, TCoord y) => GetCell(new Point2D<TCoord>(x, y));

    public bool TryGetCell(Point2D<TCoord> coord, out Cell? cell)
    {
        return Cells.TryGetValue(coord, out cell);
    }

    public bool TryGetCell(TCoord x, TCoord y, out Cell? cell) => TryGetCell(new Point2D<TCoord>(x, y), out cell);

    public bool HasCell(Point2D<TCoord> coord) => Cells.ContainsKey(coord);
    public bool HasCell(TCoord x, TCoord y) => Cells.ContainsKey(new Point2D<TCoord>(x, y));

    public Cell? GetFirstCellWithValueOrDefault(TValue value)
        => Cells.Values.FirstOrDefault(cell => EqualityComparer<TValue>.Default.Equals(cell.Value, value));

    public IEnumerable<Cell> GetNeighbors(Point2D<TCoord> coord)
    {
        for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
            {
                if (x == 0 && y == 0) continue;
                var neighbor = GetCell(coord.Add(TCoord.CreateChecked(x), TCoord.CreateChecked(y)));
                if (neighbor == null) continue;
                yield return neighbor;
            }
    }

    public IEnumerable<Cell> GetNeighbors(TCoord x, TCoord y) => GetNeighbors(new Point2D<TCoord>(x, y));
}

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
