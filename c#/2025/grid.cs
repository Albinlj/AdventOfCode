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

    public Dictionary<(TCoord, TCoord), Cell<TValue>> Cells { get; init; }

    public Grid(
        string multiLineInput,
        Func<(int, int, char), ((TCoord, TCoord), TValue?)> parser
    )
    {
        var raw = multiLineInput
            .Trim()
            .Split('\n')
            .SelectMany((line, y) => line.ToCharArray().Select((ch, x) => (x, y, ch)))
            .ToList();

        Width = raw.Max(t => t.x) + 1;
        Height = raw.Max(t => t.y) + 1;

        Cells = raw.Select(parser)
            .Where(t => t.Item2 != null)
            .ToDictionary(
                t => t.Item1,
                t => new Cell<TValue>(this, t.Item2!)
            );
    }

    public Cell<TValue>? GetCell(TCoord a, TCoord b) { return Cells.GetValueOrDefault((a, b)); }

    public IEnumerable<Cell<TValue>> GetNeighbors(TCoord a, TCoord b)
    {
        for (int i = -1; i <= 1; i++)
        for (int j = -1; j <= 1; j++)
        {
            if (i == 0 && j == 0) continue;
            var neighbor = GetCell(a + TCoord.CreateChecked(i), b + TCoord.CreateChecked(j));
            if (neighbor == null) continue;
            yield return neighbor;
        }
    }

    public IEnumerable<(TCoord, TCoord)> GetAllCoordinates()
    {
        for (int y = 0; y <= Height; y++)
        for (int x = 0; x <= Width; x++)
            yield return (TCoord.CreateChecked(x), TCoord.CreateChecked(y));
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