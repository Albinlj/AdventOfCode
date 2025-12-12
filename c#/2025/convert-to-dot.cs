using System;
using System.IO;
using System.Linq;

var lines = File.ReadAllLines("inputs/11.txt");
var terminals = new HashSet<string> { "svr", "dac", "fft", "out" };

Console.WriteLine("digraph G {");
Console.WriteLine("    rankdir=LR;");
Console.WriteLine("    node [shape=circle];");
Console.WriteLine();

foreach (var line in lines)
{
    var parts = line.Split(": ");
    if (parts.Length != 2) continue;
    
    var from = parts[0];
    var tos = parts[1].Split(' ');
    
    foreach (var to in tos)
    {
        Console.WriteLine($"    {from} -> {to};");
    }
}

Console.WriteLine();
Console.WriteLine("    // Highlight terminals");
foreach (var term in terminals)
{
    var color = (term == "svr" || term == "out") ? "lightgreen" : "lightblue";
    Console.WriteLine($"    {term} [style=filled, fillcolor={color}];");
}

Console.WriteLine("}");
