using System.Collections;
using System.Numerics;


public interface IGrid
{
}

public class Grid<TCoord, TValue> : IGrid
    where TCoord : IBinaryInteger<TCoord>
{
    public int Width { get; }
    public int Height { get; }

    public Dictionary<Coord2D<TCoord>, Cell<TValue>> Cells { get; init; }

    public Grid(
        string multiLineInput,
        Func<char, TValue?> valueParser,
        Func<int, int, (int x, int y)>? coordParser = null
    )
    {
        coordParser ??= (x, y) => (x, y);
        var rawCells = multiLineInput
            .Trim()
            .Split('\n')
            .SelectMany((line, y) => line.ToCharArray().Select((ch, x) =>
            {
                var (parsedX, parsedY) = coordParser(x, y);
                var value = valueParser(ch);
                return (x: parsedX, y: parsedY, value);
            }))
            .ToList();

        Width = rawCells.Max(c => c.x) + 1;
        Height = rawCells.Max(c => c.y) + 1;

        Cells = rawCells
            .Where(c => c.value != null)
            .ToDictionary(
                c => new Coord2D<TCoord>(TCoord.CreateChecked(c.x), TCoord.CreateChecked(c.y)),
                c => new Cell<TValue>(this, c.value!)
            );
    }

    public Cell<TValue>? GetCell(Coord2D<TCoord> coord) => Cells.GetValueOrDefault(coord);

    public Cell<TValue>? GetCell(TCoord x, TCoord y) => GetCell(new Coord2D<TCoord>(x, y));

    public IEnumerable<Cell<TValue>> GetNeighbors(Coord2D<TCoord> coord)
    {
        for (int i = -1; i <= 1; i++)
            for (int j = -1; j <= 1; j++)
            {
                if (i == 0 && j == 0) continue;
                var neighbor = GetCell(coord.Add(TCoord.CreateChecked(i), TCoord.CreateChecked(j)));
                if (neighbor == null) continue;
                yield return neighbor;
            }
    }

    public IEnumerable<Cell<TValue>> GetNeighbors(TCoord x, TCoord y) => GetNeighbors(new Coord2D<TCoord>(x, y));

    public IEnumerable<Coord2D<TCoord>> GetAllCoordinates()
    {
        for (int y = 0; y <= Height; y++)
            for (int x = 0; x <= Width; x++)
                yield return new Coord2D<TCoord>(TCoord.CreateChecked(x), TCoord.CreateChecked(y));
    }
}

public class Cell<TValue>
{
    public IGrid Grid { get; init; }

    public Cell(IGrid grid, TValue value)
    {
        Grid = grid;
        Value = value;
    }

    public TValue Value { get; init; }
}


public class Coord2D<TCoord> : IEquatable<Coord2D<TCoord>>
    where TCoord : IBinaryInteger<TCoord>
{
    public TCoord X { get; }
    public TCoord Y { get; }

    public Coord2D(TCoord x, TCoord y)
    {
        X = x;
        Y = y;
    }

    public Coord2D<TCoord> Add(TCoord dx, TCoord dy) => new(X + dx, Y + dy);

    public bool Equals(Coord2D<TCoord>? other)
    {
        if (other == null) return false;
        return X == other.X && Y == other.Y;
    }

    public override bool Equals(object? obj) => Equals(obj as Coord2D<TCoord>);

    public override int GetHashCode() => HashCode.Combine(X, Y);

    public override string ToString() => $"({X}, {Y})";
}