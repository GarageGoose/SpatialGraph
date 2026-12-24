using System.Security.Principal;
using SpatialGraph.Extensions;
namespace SpatialGraph.Metadata;

/// <summary>
/// Records the order and adjacency of edges in a node including the angles between them.
/// </summary>
public class OrderedEdgesByAngle2D : GraphReadOnlyPlugin<Node2D>
{
    //In order: node id, edge id, angle from node
    Dictionary<uint, SortedSet<AngleIDPair>> SortedEdges = new();

    /// <summary>
    /// Returns a dictionary of connected edges from a node with its angle relative to the node. Keyed by ID, returns node in radians.
    /// </summary>
    /// <param name="nodeID">ID of the node to get its connected edges.</param>
    /// <returns>Dictionary of connected edges.</returns>
    public IReadOnlyDictionary<uint, float> EdgesAnglesOnNode(uint nodeID) => SortedEdges[nodeID];

    /// <summary>
    /// Get the next adjacent edge from a specified edge.
    /// </summary>
    /// <param name="nodeID">ID of the node on where to find the next adjecent edge.</param>
    /// <param name="edgeID">ID of the specified edge.</param>
    /// <returns>Next adjacent edge from a specified edge.</returns>
    /// <seealso cref="PreviousEdgeFromEdge"/>
    public uint NextEdgeFromEdge(uint nodeID, uint edgeID)
    {
        int EdgeIndex = SortedEdges[nodeID].IndexOfKey(edgeID);
        if(EdgeIndex != SortedEdges.Count - 1)
        {
            return (uint)EdgeIndex + 1;
        }
        return 0;
    }

    /// <summary>
    /// Get the previous adjacent edge from a specified edge.
    /// </summary>
    /// <param name="nodeID">ID of the node on where to find the next adjecent edge.</param>
    /// <param name="edgeID">ID of the specified edge.</param>
    /// <returns>Next previous edge from a specified edge.</returns>
    /// /// <seealso cref="NextEdgeFromEdge"/>
    public uint PreviousEdgeFromEdge(uint nodeID, uint edgeID)
    {
        int EdgeIndex = SortedEdges[nodeID].IndexOfKey(edgeID);
        if(EdgeIndex != 0)
        {
            return (uint)EdgeIndex - 1;
        }
        return (uint)SortedEdges.Count - 1;
    }

    /// <summary>
    /// Get the angle in rads between the target edge and the next adjacent edge in a node.
    /// </summary>
    /// <param name="nodeID">ID of the specified node.</param>
    /// <param name="edgeID">ID of the specified edge.</param>
    /// <returns>Angle in rads between the target edge and the next adjacent edge in a node.</returns>
    public float AngleBetweenNextEdge(uint nodeID, uint edgeID)
    {
        uint NextEdgeID = NextEdgeFromEdge(nodeID, edgeID);
        float radBetweenEdge = MathF.Abs(EdgesAnglesOnNode(nodeID)[edgeID] - EdgesAnglesOnNode(nodeID)[NextEdgeID]);
        return MathF.Min(radBetweenEdge, 2 * MathF.PI - radBetweenEdge);
    }

    /// <summary>
    /// Get the angle in rads between the target edge and the previous adjacent edge in a node.
    /// </summary>
    /// <param name="nodeID">ID of the specified node.</param>
    /// <param name="edgeID">ID of the specified edge.</param>
    /// <returns>Angle in rads between the target edge and the previous adjacent edge in a node.</returns>
    public float AngleBetweenPreviousEdge(uint nodeID, uint edgeID)
    {
        uint PrevEdgeID = PreviousEdgeFromEdge(nodeID, edgeID);
        float radBetweenEdge = MathF.Abs(EdgesAnglesOnNode(nodeID)[edgeID] - EdgesAnglesOnNode(nodeID)[PrevEdgeID]);
        return MathF.Min(radBetweenEdge, 2 * MathF.PI - radBetweenEdge);
    }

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
        foreach(ElementRemoved<Node2D> node in modLog.RemovedNodes.Values)
        {
            SortedEdges.Remove(node.ID);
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
    }

    void AddEdge(Edge edge)
    {
        SortedEdges[edge.NodeID1].Add(edge.ID, this.EdgeAngleFromNode(edge.ID, edge.NodeID1));
        SortedEdges[edge.NodeID2].Add(edge.ID, this.EdgeAngleFromNode(edge.ID, edge.NodeID2));
    }

    void RemoveEdge(Edge edge)
    {
        SortedEdges[edge.NodeID1].Remove(edge.ID);
        SortedEdges[edge.NodeID2].Remove(edge.ID);
    }
}

internal readonly record struct AngleIDPair(float Angle, uint ID) : IComparable<AngleIDPair>
{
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