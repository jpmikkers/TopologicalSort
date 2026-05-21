using System;
using System.Collections.Generic;
using System.Linq;
using TopologicalSort;

List<Node> directedgraph = [
    new() { Name = "A", Dependencies = [] },
    new() { Name = "B", Dependencies = [ "A" ] },
    new() { Name = "C", Dependencies = [ "A" ] },
    new() { Name = "D", Dependencies = [ "B" ] },
    new() { Name = "E", Dependencies = [] },
    new() { Name = "F", Dependencies = [ "E" ] },
    new() { Name = "G", Dependencies = [ "D" ] },
];

var result = directedgraph.TopologicalSort(q => q.Dependencies.Select(x => directedgraph.Single(y => y.Name == x)).ToList());

foreach (var line in result)
{
    Console.WriteLine($"{string.Join(',', line)}");
}

public class Node
{
    public string Name { get; set; }
    public IEnumerable<string> Dependencies { get; set; }

    public override string ToString()
    {
        return Name;
    }
}
