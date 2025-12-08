using System;
using System.Collections;
using System.Numerics;


public interface IGrid
{
}

public class Grid<TCoord, TValue> : IGrid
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
        public Coord2D<TCoord> Coord { get; init; }

        public Cell(Grid<TCoord, TValue> grid, TValue value, Coord2D<TCoord> coord)
        {
            Grid = grid;
            Value = value;
            Coord = coord;
        }

        public TValue Value { get; init; }
    }

    public int Width { get; }
    public int Height { get; }

    public Dictionary<Coord2D<TCoord>, Cell> Cells { get; init; }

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
                c => new Coord2D<TCoord>(TCoord.CreateChecked(c.x), TCoord.CreateChecked(c.y)),
                c => new Cell(this, c.value!, new Coord2D<TCoord>(TCoord.CreateChecked(c.x), TCoord.CreateChecked(c.y)))
            );
    }

    public Cell? GetCell(Coord2D<TCoord> coord) => Cells.GetValueOrDefault(coord);

    public Cell? GetCell(TCoord x, TCoord y) => GetCell(new Coord2D<TCoord>(x, y));

    public bool TryGetCell(Coord2D<TCoord> coord, out Cell? cell)
    {
        return Cells.TryGetValue(coord, out cell);
    }

    public bool TryGetCell(TCoord x, TCoord y, out Cell? cell) => TryGetCell(new Coord2D<TCoord>(x, y), out cell);

    public bool HasCell(Coord2D<TCoord> coord) => Cells.ContainsKey(coord);
    public bool HasCell(TCoord x, TCoord y) => Cells.ContainsKey(new Coord2D<TCoord>(x, y));

    public Cell? GetFirstCellWithValueOrDefault(TValue value)
        => Cells.Values.FirstOrDefault(cell => EqualityComparer<TValue>.Default.Equals(cell.Value, value));

    public IEnumerable<Cell> GetNeighbors(Coord2D<TCoord> coord)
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

    public IEnumerable<Cell> GetNeighbors(TCoord x, TCoord y) => GetNeighbors(new Coord2D<TCoord>(x, y));

    public IEnumerable<Coord2D<TCoord>> GetAllCoordinates()
    {
        for (int y = 0; y <= Height; y++)
            for (int x = 0; x <= Width; x++)
                yield return new Coord2D<TCoord>(TCoord.CreateChecked(x), TCoord.CreateChecked(y));
    }
}


public class Coord2D<TCoord> : IEquatable<Coord2D<TCoord>>
    where TCoord : INumber<TCoord>
{
    public TCoord X { get; }
    public TCoord Y { get; }

    public Coord2D(TCoord x, TCoord y)
    {
        X = x;
        Y = y;
    }

    public Coord2D<TCoord> Add(TCoord dx, TCoord dy) => new(X + dx, Y + dy);

    public double Distance(Coord2D<TCoord> other) => Math.Sqrt(Math.Pow(double.CreateChecked(X - other.X), 2) + Math.Pow(double.CreateChecked(Y - other.Y), 2));

    public bool Equals(Coord2D<TCoord>? other)
    {
        if (other == null) return false;
        return X == other.X && Y == other.Y;
    }

    public override bool Equals(object? obj) => Equals(obj as Coord2D<TCoord>);

    public override int GetHashCode() => HashCode.Combine(X, Y);

    public override string ToString() => $"({X}, {Y})";
}

public class Coord3D<TCoord> : IEquatable<Coord3D<TCoord>>
    where TCoord : INumber<TCoord>
{
    public TCoord X { get; }
    public TCoord Y { get; }
    public TCoord Z { get; }

    public Coord3D(TCoord x, TCoord y, TCoord z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public Coord3D<TCoord> Add(TCoord dx, TCoord dy, TCoord dz) => new(X + dx, Y + dy, Z + dz);

    public double Distance(Coord3D<TCoord> other) => Math.Sqrt(Math.Pow(double.CreateChecked(X - other.X), 2) + Math.Pow(double.CreateChecked(Y - other.Y), 2) + Math.Pow(double.CreateChecked(Z - other.Z), 2));

    public bool Equals(Coord3D<TCoord>? other)
    {
        if (other == null) return false;
        return X == other.X && Y == other.Y && Z == other.Z;
    }

    public override bool Equals(object? obj) => Equals(obj as Coord3D<TCoord>);

    public override int GetHashCode() => HashCode.Combine(X, Y, Z);

    public override string ToString() => $"({X}, {Y}, {Z})";
}