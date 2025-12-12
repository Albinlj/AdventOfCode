#!/usr/bin/env python3

def simplify_directed(graph, terminals):
    """Simplify a directed graph by removing dead-end nodes and doing series reduction."""
    simplified = {node: set(neighbors) for node, neighbors in graph.items()}
    changed = True
    
    while changed:
        changed = False
        
        # Build incoming edges map
        incoming_edges = {}
        for from_node, to_nodes in simplified.items():
            for to_node in to_nodes:
                if to_node not in incoming_edges:
                    incoming_edges[to_node] = set()
                incoming_edges[to_node].add(from_node)
        
        to_remove = []
        
        # Remove nodes with no outgoing edges (dead ends) that aren't terminals
        for node, neighbors in list(simplified.items()):
            if node in terminals:
                continue
            if len(neighbors) == 0:
                # Remove this node from all nodes that point to it
                if node in incoming_edges:
                    for from_node in incoming_edges[node]:
                        simplified[from_node].discard(node)
                to_remove.append(node)
                changed = True
        
        # Remove the dead-end nodes
        for node in to_remove:
            del simplified[node]
        
        # Series reduction: A -> B -> C where B has exactly one incoming and one outgoing edge
        if not changed:  # Only do series reduction if we didn't remove dead ends
            to_remove = []
            incoming_edges = {}
            for from_node, to_nodes in simplified.items():
                for to_node in to_nodes:
                    if to_node not in incoming_edges:
                        incoming_edges[to_node] = set()
                    incoming_edges[to_node].add(from_node)
            
            for node, neighbors in list(simplified.items()):
                if node in terminals:
                    continue
                incoming_count = len(incoming_edges.get(node, set()))
                
                # Only simplify if exactly one incoming and one outgoing edge
                if len(neighbors) == 1 and incoming_count == 1:
                    outgoing = list(neighbors)[0]
                    incoming = list(incoming_edges[node])[0]
                    
                    # Critical: If the edge incoming->outgoing already exists, simplifying would
                    # collapse two distinct paths into one, changing the path count.
                    # So we skip simplification in this case.
                    if outgoing in simplified.get(incoming, set()):
                        continue
                    
                    # Connect incoming -> outgoing directly (skip B)
                    simplified[incoming].add(outgoing)
                    simplified[incoming].discard(node)
                    
                    to_remove.append(node)
                    changed = True
            
            # Remove series nodes
            for node in to_remove:
                del simplified[node]
    
    return {node: list(neighbors) for node, neighbors in simplified.items()}

# Read input
with open('inputs/11.txt') as f:
    lines = f.readlines()

graph = {}
for line in lines:
    parts = line.strip().split(': ')
    if len(parts) != 2:
        continue
    from_node = parts[0]
    to_nodes = parts[1].split()
    graph[from_node] = to_nodes

terminals = {'svr', 'dac', 'fft', 'out'}
simplified = simplify_directed(graph, terminals)

print(f"Simplified graph: {len(simplified)} nodes (was {len(graph)})")

# Write DOT file
with open('11-simplified.dot', 'w') as f:
    f.write('digraph G {\n')
    f.write('    rankdir=LR;\n')
    f.write('    node [shape=circle];\n')
    f.write('\n')
    
    for from_node in sorted(simplified.keys()):
        for to_node in sorted(simplified[from_node]):
            f.write(f'    {from_node} -> {to_node};\n')
    
    f.write('\n')
    f.write('    // Highlight terminals\n')
    for term in sorted(terminals):
        color = 'lightgreen' if term in ['svr', 'out'] else 'lightblue'
        f.write(f'    {term} [style=filled, fillcolor={color}];\n')
    f.write('}\n')

print("DOT file created: 11-simplified.dot")
