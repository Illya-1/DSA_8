namespace DSA_8;

public class ApproxSolver : IVertexCoverSolver
{
    public HashSet<string> FindVertexCover(Graph graph)
    {
        Graph workingGraph = graph.Clone();
        HashSet<string> cover = new();
        
        while (workingGraph.HasEdges)
        {
            var (cityA, cityB) = workingGraph.GetFirstAvailableEdge();
            
            cover.Add(cityA);
            cover.Add(cityB);
            
            workingGraph.RemoveVertex(cityA);
            workingGraph.RemoveVertex(cityB);
        }

        return cover;
    }
}