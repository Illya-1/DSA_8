namespace DSA_8;

public static class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Graph bangladeshGraph = CreateBangladeshGraph();
        
        IVertexCoverSolver greedySolver = new GreedySolver();
        IVertexCoverSolver approxSolver = new ApproxSolver();

        Console.WriteLine("=== РЕЗУЛЬТАТИ ТЕСТУВАННЯ АЛГОРИТМІВ ===");
        Console.WriteLine();
        
        HashSet<string> greedyCover = greedySolver.FindVertexCover(bangladeshGraph);
        HashSet<string> approxCover = approxSolver.FindVertexCover(bangladeshGraph);
        
        Console.WriteLine("1. Жадібний пошук:");
        Console.WriteLine($"Покриття: {string.Join(", ", greedyCover)}, Розмірність: {greedyCover.Count}");
        
        Console.WriteLine(new string('-', 50));
        
        Console.WriteLine("2. Метод апроксимації (Approx Vertex Cover):");
        Console.WriteLine($"Покриття: {string.Join(", ", approxCover)}, Розмірність: {approxCover.Count}");
    }
    
    private const string Dhaka = "Dhaka";
    private const string Chittagong = "Chittagong";
    private const string Khulna = "Khulna";
    private const string Rajshahi = "Rajshahi";
    private const string Sylhet = "Sylhet";
    private const string Barisal = "Barisal";
    private const string Rangpur = "Rangpur";
    private const string Mymensingh = "Mymensingh";
    private const string Comilla = "Comilla";
    private const string Narayanganj = "Narayanganj";
    private const string Gazipur = "Gazipur";
    private const string Bogra = "Bogra";
    private const string Jessore = "Jessore";
    private const string Dinajpur = "Dinajpur";
    private const string CoxsBazar = "Cox's Bazar";
    
    private static Graph CreateBangladeshGraph()
    {
        Graph graph = new Graph();
        
        var roads = new (string From, string To)[]
        {
            (Dhaka, Chittagong),
            (Dhaka, Sylhet),
            (Dhaka, Mymensingh),
            (Dhaka, Rajshahi),
            (Dhaka, Khulna),
            (Dhaka, Barisal),
            (Dhaka, Gazipur),
            (Dhaka, Narayanganj),
            (Chittagong, CoxsBazar),
            (Chittagong, Comilla),
            (Comilla, Narayanganj),
            (Mymensingh, Sylhet),
            (Mymensingh, Bogra),
            (Rajshahi, Bogra),
            (Rajshahi, Jessore),
            (Khulna, Jessore),
            (Khulna, Barisal),
            (Bogra, Rangpur),
            (Rangpur, Dinajpur),
            (Rajshahi, Dinajpur)
        };

        foreach (var road in roads)
        {
            graph.AddEdge(road.From, road.To);
        }

        return graph;
    }
}