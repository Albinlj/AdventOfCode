namespace _2025;

public static class Utils
{
    public static string[] ReadInputLines(string filename)
    {
        // Try multiple possible locations for the project root
        var baseDir = AppContext.BaseDirectory;
        var possibleRoots = new[]
        {
            Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "..")), // RID-specific: bin/Debug/net10.0/osx-x64 -> project root
            Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..")),      // Normal: bin/Debug/net10.0 -> project root
            Path.GetFullPath(Path.Combine(baseDir, "..", "..")),            // Alternative
            baseDir                                                           // Current directory
        };
        
        foreach (var projectRoot in possibleRoots)
        {
            var inputPath = Path.Combine(projectRoot, "inputs", filename);
            if (File.Exists(inputPath))
            {
                return File.ReadAllLines(inputPath)
                    .Where(line => !string.IsNullOrWhiteSpace(line))
                    .ToArray();
            }
        }
        
        throw new FileNotFoundException($"Could not find input file: {filename}");
    }

    public static string ReadInput(string fileName)
    {
        // Try multiple possible locations for the project root
        var baseDir = AppContext.BaseDirectory;
        var possibleRoots = new[]
        {
            Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "..")), // RID-specific: bin/Debug/net10.0/osx-x64 -> project root
            Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..")),      // Normal: bin/Debug/net10.0 -> project root
            Path.GetFullPath(Path.Combine(baseDir, "..", "..")),            // Alternative
            baseDir                                                           // Current directory
        };
        
        foreach (var projectRoot in possibleRoots)
        {
            var inputPath = Path.Combine(projectRoot, "inputs", fileName);
            if (File.Exists(inputPath))
            {
                return File.ReadAllText(inputPath).Trim();
            }
        }
        
        throw new FileNotFoundException($"Could not find input file: {fileName}");
    }

    public static IEnumerable<IEnumerable<T>> Transpose<T>(this IEnumerable<IEnumerable<T>> source)
    {
        var rows = source.Select(row => row.ToArray()).ToArray();
        if (rows.Length == 0) yield break;

        var maxCols = rows.Max(row => row.Length);
        for (int col = 0; col < maxCols; col++)
        {
            yield return Enumerable.Range(0, rows.Length)
                .Select(row => col < rows[row].Length ? rows[row][col] : default(T)!);
        }
    }

    public static IEnumerable<IEnumerable<T>> TransposeReversed<T>(this IEnumerable<IEnumerable<T>> source)
    {
        return source.Transpose().Select(row => row.ToArray()).ToArray().Reverse();
    }

    public static IEnumerable<IEnumerable<T>> Rotate90Clockwise<T>(this IEnumerable<IEnumerable<T>> source)
    {
        return source.Transpose().Select(row => row.Reverse());
    }

    public static IEnumerable<IEnumerable<T>> Rotate90CounterClockwise<T>(this IEnumerable<IEnumerable<T>> source)
    {
        return source.Select(row => row.Reverse()).Transpose();
    }

    public static IEnumerable<IEnumerable<T>> ChunkWhen<T>(this IEnumerable<T> source, Func<T, bool> predicate)
    {
        var chunk = new List<T>();
        foreach (var item in source)
        {
            if (predicate(item))
            {
                if (chunk.Count > 0)
                {
                    yield return chunk;
                    chunk = new List<T>();
                }
            }
            else
            {
                chunk.Add(item);
            }
        }
        if (chunk.Count > 0)
        {
            yield return chunk;
        }
    }

    public static (T, T, T) ToTuple3<T>(this IEnumerable<T> source)
    {
        var arr = source.Take(3).ToArray();
        return (arr[0], arr[1], arr[2]);
    }

    public static int Product(this IEnumerable<int> source) => source.Aggregate(1, (acc, x) => acc * x);
    public static long Product(this IEnumerable<long> source) => source.Aggregate(1L, (acc, x) => acc * x);
    public static double Product(this IEnumerable<double> source) => source.Aggregate(1.0, (acc, x) => acc * x);

    public static IEnumerable<(T, T)> Pairs<T>(this IEnumerable<T> source)
    {
        return source.SelectMany((item1, i) => source.Skip(i + 1).Select(item2 => (item1, item2)));
    }

    public static IEnumerable<IEnumerable<T>> Window<T>(this IEnumerable<T> source, int size, bool wrap = false)
    {
        var list = source.ToList();
        if (list.Count == 0) yield break;
        
        var maxIterations = wrap ? list.Count : Math.Max(0, list.Count - size + 1);
        for (int i = 0; i < maxIterations; i++)
        {
            yield return Enumerable.Range(0, size).Select(j => wrap ? list[(i + j) % list.Count] : list[i + j]);
        }
    }

    public static bool IsBetween<T>(this T value, T min, T max) where T : IComparable<T>
    {
        return value.CompareTo(min) > 0 && value.CompareTo(max) < 0;
    }

    public static IEnumerable<IEnumerable<T>> Combinations<T>(this IEnumerable<T> source)
    {
        var items = source.ToList();
        var count = items.Count;
        var total = 1L << count; // 2^count
        
        for (int size = 0; size <= count; size++)
        {
            for (long i = 0; i < total; i++)
            {
                var bits = Enumerable.Range(0, count)
                    .Where(j => (i & (1L << j)) != 0)
                    .ToList();
                
                if (bits.Count == size)
                {
                    yield return bits.Select(j => items[j]);
                }
            }
        }
    }
}



