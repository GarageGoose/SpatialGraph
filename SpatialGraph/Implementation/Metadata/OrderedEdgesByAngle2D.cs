using System.Security.Principal;
using SpatialGraph.Extensions;
namespace SpatialGraph.Metadata;

/// <summary>
/// Records the order and adjacency of edges in a node.
/// </summary>
public class OrderedEdgesByAngle2D : GraphReadOnlyPlugin<Node2D>
{
    //In order: node id, edge id, angle from node
    Dictionary<uint, EdgesByAngle> SortedEdges = new();

    /// <summary>
    /// Returns a dictionary of connected edges from a node with its angle relative to the node. Keyed by ID, returns node in radians.
    /// </summary>
    /// <param name="nodeID">ID of the node to get its connected edges.</param>
    /// <returns>Dictionary of connected edges.</returns>
    public IEdgesByAngle EdgesAnglesOnNode(uint nodeID) => SortedEdges[nodeID];

    /// <summary>
    /// Records the order and adjacency of edges in a node including the angles between them in a graph.
    /// </summary>
    /// <param name="baseGraph">Graph to create the data from.</param>
    public OrderedEdgesByAngle2D(IReadOnlyObservableGraph<Node2D> baseGraph) : base(baseGraph)
    {
        foreach(Node2D node in baseGraph.Nodes.Values)
        {
            SortedEdges.Add(node.ID , new());
        }
        foreach(Edge edge in Edges.Values)
        {
            AddEdge(edge);
        }
    }

    /// <inheritdoc/>
    protected override void OnGraphUpdate(object? sender, IReadOnlyModificationLog<Node2D> modLog)
    {
        foreach(ElementAdded<Node2D> node in modLog.NewNodes.Values)
        {
            SortedEdges.Add(node.ID , new());
        } 

        foreach(ElementAdded<Edge> edge in modLog.NewEdges.Values)
        {
            AddEdge(edge.Element);
        }

        foreach(ElementModified<Edge> edge in modLog.ModifiedEdges.Values)
        {
            RemoveEdge(edge.OldElement);
            AddEdge(edge.NewElement);
        }

        foreach(ElementRemoved<Edge> edge in modLog.RemovedEdges.Values)
        {
            RemoveEdge(edge.Element);
        }

        foreach(ElementRemoved<Node2D> node in modLog.RemovedNodes.Values)
        {
            SortedEdges.Remove(node.ID);
        }
    }

    void AddEdge(Edge edge)
    {
        SortedEdges[edge.NodeID1].AddEdge(edge.ID, this.EdgeAngleFromNode(edge.ID, edge.NodeID1));
        SortedEdges[edge.NodeID2].AddEdge(edge.ID, this.EdgeAngleFromNode(edge.ID, edge.NodeID2));
    }

    void RemoveEdge(Edge edge)
    {
        SortedEdges[edge.NodeID1].RemoveEdge(edge.ID);
        SortedEdges[edge.NodeID2].RemoveEdge(edge.ID);
    }
}

/// <summary>
/// Stores the angle of an edge from a node.
/// </summary>
/// <param name="Angle">Angle of the edge.</param>
/// <param name="ID">ID of the edge.</param>
public readonly record struct AngleIDPair(float Angle, uint ID) : IComparable<AngleIDPair>
{
    /// <inheritdoc/>
    public int CompareTo(AngleIDPair other)
    {
        int angleComp = Angle.CompareTo(other.Angle);
        if(angleComp != 0)
        {
            return angleComp;
        }
        return ID.CompareTo(other.ID);
    }
}

internal class EdgesByAngle : IEdgesByAngle
{
    List<AngleIDPair> orderedEdges = new();
    public IReadOnlyList<AngleIDPair> OrderedEdges {get;}
    Dictionary<uint, int> edgeIndex = new();
    public EdgesByAngle()
    {
        OrderedEdges = orderedEdges;
    }

    public void AddEdge(uint ID, float Angle)
    {
        AngleIDPair angleIDPair = new(Angle, ID);
        int index = orderedEdges.BinarySearch(new(Angle, ID));
        if(index < 0)
        {
            index = ~index;
        }
        orderedEdges.Insert(index, angleIDPair);
        edgeIndex[ID] = index;
        for(int i = index + 1; i < orderedEdges.Count; i++)
        {
            edgeIndex[orderedEdges[i].ID]++;
        }
    }
    public void RemoveEdge(uint ID)
    {
        int index = edgeIndex[ID];
        if(index >= 0)
        {
            orderedEdges.RemoveAt(index);
            edgeIndex.Remove(ID);
            for(int i = index; i < orderedEdges.Count; i++)
            {
                edgeIndex[orderedEdges[i].ID]--;
            }
        }
    }

    public uint NextEdge(uint EdgeID)
    {
        int index = edgeIndex[EdgeID];
        if(index == orderedEdges.Count - 1)
        {
            return orderedEdges[0].ID;
        }
        return orderedEdges[index + 1].ID;
    }

    public uint PreviousEdge(uint EdgeID)
    {
        int index = edgeIndex[EdgeID];
        if(index == 0)
        {
            return orderedEdges[orderedEdges.Count - 1].ID;
        }
        return orderedEdges[index - 1].ID;
    }
}

/// <summary>
/// Ordered edges by its angle relative to a node connected to it.
/// </summary>
public interface IEdgesByAngle
{
    /// <summary>
    /// List of edges connected to a node, ordered by its angle.
    /// </summary>
    public IReadOnlyList<AngleIDPair> OrderedEdges {get;}

    /// <summary>
    /// The next edge of an edge in terms of its angle from its node.
    /// </summary>
    /// <param name="EdgeID">ID of the edge to get its next edge.</param>
    /// <returns>ID of the edge.</returns>
    public uint NextEdge(uint EdgeID);

    /// <summary>
    /// The previous edge of an edge in terms of its angle from its node.
    /// </summary>
    /// <param name="EdgeID">ID of the edge to get the previous edge.</param>
    /// <returns>ID of the edge.</returns>
    public uint PreviousEdge(uint EdgeID);
}