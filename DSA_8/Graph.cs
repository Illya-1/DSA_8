namespace DSA_8;

public class Graph
{
    private readonly Dictionary<string, HashSet<string>> _adjacencyList = new();
    
    public bool HasEdges => _adjacencyList.Any(v => v.Value.Count > 0);
    
    public IEnumerable<string> Vertices => _adjacencyList.Keys;
    
    public void AddEdge(string from, string to)
    {
        if (!_adjacencyList.ContainsKey(from))
        {
            _adjacencyList[from] = new HashSet<string>();
        }
        
        if (!_adjacencyList.ContainsKey(to))
        {
            _adjacencyList[to] = new HashSet<string>();
        }
        
        _adjacencyList[from].Add(to);
        _adjacencyList[to].Add(from);
    }
    
    public void RemoveVertex(string vertex)
    {
        if (!_adjacencyList.ContainsKey(vertex))
        {
            return;
        }

        foreach (var neighbor in _adjacencyList[vertex])
        {
            _adjacencyList[neighbor].Remove(vertex);
        }

        _adjacencyList[vertex].Clear();
    }
    
    public string GetMaxDegreeVertex()
    {
        return _adjacencyList
            .Where(v => v.Value.Count > 0)
            .MaxBy(v => v.Value.Count).Key;
    }
    
    public (string CityA, string CityB) GetFirstAvailableEdge()
    {
        var pair = _adjacencyList.First(v => v.Value.Count > 0);
        string cityA = pair.Key;
        string cityB = pair.Value.First();
        
        return (cityA, cityB);
    }

    public Graph Clone()
    {
        var clone = new Graph();
        foreach (var pair in _adjacencyList)
        {
            clone._adjacencyList[pair.Key] = new HashSet<string>(pair.Value);
        }
        return clone;
    }
}