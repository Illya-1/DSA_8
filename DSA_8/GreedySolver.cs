namespace DSA_8;

public class GreedySolver : IVertexCoverSolver
{
    public HashSet<string> FindVertexCover(Graph graph)
    {
        Graph workingGraph = graph.Clone();
        HashSet<string> cover = new();
        
        while (workingGraph.HasEdges)
        {
            string maxCity = workingGraph.GetMaxDegreeVertex();
            
            cover.Add(maxCity);
            workingGraph.RemoveVertex(maxCity);
        }

        return cover;
    }
}