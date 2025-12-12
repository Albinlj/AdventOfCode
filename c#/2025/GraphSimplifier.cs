namespace _2025;

public static class GraphSimplifier
{
    /// <summary>
    /// Simplifies a graph by removing nodes with degree 2 (series reduction).
    /// If a node only connects to two other nodes, it can be removed and those nodes connected directly.
    /// </summary>
    public static Dictionary<string, string[]> SeriesReduction(Dictionary<string, string[]> graph, HashSet<string> terminals)
    {
        var simplified = graph.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.ToHashSet());
        var toRemove = new List<string>();
        
        // Find nodes with degree 2 that aren't terminals
        foreach (var (node, neighbors) in simplified)
        {
            if (terminals.Contains(node)) continue;
            if (neighbors.Count == 2)
            {
                var (a, b) = (neighbors.First(), neighbors.Last());
                // Connect a and b directly
                simplified[a].Add(b);
                simplified[b].Add(a);
                // Remove this node from all its neighbors
                simplified[a].Remove(node);
                simplified[b].Remove(node);
                toRemove.Add(node);
            }
        }
        
        // Remove the nodes
        foreach (var node in toRemove)
        {
            simplified.Remove(node);
        }
        
        return simplified.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.ToArray());
    }
    
    /// <summary>
    /// Removes nodes with degree 1 (leaves) that aren't terminals.
    /// </summary>
    public static Dictionary<string, string[]> RemoveLeaves(Dictionary<string, string[]> graph, HashSet<string> terminals)
    {
        var simplified = graph.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.ToHashSet());
        var changed = true;
        
        while (changed)
        {
            changed = false;
            var toRemove = new List<string>();
            
            foreach (var (node, neighbors) in simplified)
            {
                if (terminals.Contains(node)) continue;
                if (neighbors.Count == 1)
                {
                    var neighbor = neighbors.First();
                    simplified[neighbor].Remove(node);
                    toRemove.Add(node);
                    changed = true;
                }
            }
            
            foreach (var node in toRemove)
            {
                simplified.Remove(node);
            }
        }
        
        return simplified.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.ToArray());
    }
    
    /// <summary>
    /// Removes duplicate edges (parallel edges).
    /// </summary>
    public static Dictionary<string, string[]> RemoveParallelEdges(Dictionary<string, string[]> graph)
    {
        return graph.ToDictionary(
            kvp => kvp.Key,
            kvp => kvp.Value.Distinct().ToArray()
        );
    }
    
    /// <summary>
    /// Applies all simplifications: removes parallel edges, leaves, then series reduction.
    /// Iterates until no more changes occur.
    /// </summary>
    public static Dictionary<string, string[]> Simplify(Dictionary<string, string[]> graph, HashSet<string> terminals)
    {
        var result = RemoveParallelEdges(graph);
        var changed = true;
        
        while (changed)
        {
            var beforeCount = result.Count;
            result = RemoveLeaves(result, terminals);
            result = SeriesReduction(result, terminals);
            changed = result.Count != beforeCount;
        }
        
        return result;
    }
    
    /// <summary>
    /// Prints the graph in the same format as input.
    /// </summary>
    public static void PrintGraph(Dictionary<string, string[]> graph)
    {
        foreach (var (node, neighbors) in graph.OrderBy(kvp => kvp.Key))
        {
            Console.WriteLine($"{node}: {string.Join(" ", neighbors.OrderBy(n => n))}");
        }
    }
}
