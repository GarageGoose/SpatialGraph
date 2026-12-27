namespace SpatialGraph;

/// <summary>
/// Graph which can modify incoming changes and track changed within it. A graph stores <see cref="INode"/> and <see cref="Edge"/> within it, identified by their IDs.
/// Observable graphs returns read only modification logs when it is modified by adding, modifying, and removing any of its elements.
/// </summary>
/// <typeparam name="TNode">Type of node to be used in the graph.</typeparam>
public class InterceptableObservableGraph<TNode> : Graph<TNode>, IInterceptableObservableGraph<TNode> where TNode : struct, INode
{
    /// <inheritdoc/>
    public event EventHandler<IReadOnlyModificationLog<TNode>>? OnGraphModified;

    /// <inheritdoc/>
    public event EventHandler<GraphChangeLog<TNode>>? OnGraphModificationInit;

    /// <summary>
    /// Start an empty graph.
    /// </summary>
    public InterceptableObservableGraph() : base()
    {
    }

    /// <summary>
    /// Start graph from a pre-existing graph.
    /// </summary>
    /// <param name="graph">Graph to replicate from.</param>
    public InterceptableObservableGraph(IReadOnlyGraph<TNode> graph) : base(graph)
    {
    }

    /// <summary>
    /// Start a graph from pre-existing dictionaries of nodes and edges.
    /// </summary>
    public InterceptableObservableGraph(Dictionary<uint, TNode> nodes, Dictionary<uint, Edge> edges) : base(nodes, edges)
    {
    }

    /// <inheritdoc/>
    public virtual IEnumerable<Delegate> OnGraphModifiedInvocationList() => OnGraphModified?.GetInvocationList() ?? [];

    /// <inheritdoc/>
    public virtual IEnumerable<Delegate> OnGraphModificationInitInvocationList() => OnGraphModificationInit?.GetInvocationList() ?? [];

    /// <inheritdoc/>
    public override void ApplyChangeSet(GraphChangeSet<TNode> mods) => ApplyBatchedModifications(new(this, mods));

    private void ApplyBatchedModifications(GraphChangeLog<TNode> log)
    {
        OnGraphModificationInit?.Invoke(this, log);
        
        foreach(TNode node in log.NodeUpserts())
        {
            _Nodes[node.ID] = node;
        }
        
        foreach(Edge edge in log.EdgeUpserts())
        {
            _Edges[edge.ID] = edge;
        }

        foreach(uint nodeID in log.NodeRemovals())
        {
            //Undo log if operation failed
            if (!_Nodes.Remove(nodeID))
            {
                log.UnlogNode(nodeID);
            }
        }

        foreach(uint edgeID in log.EdgeRemovals())
        {
            //Undo log if operation failed
            if (!_Edges.Remove(edgeID))
            {
                log.UnlogEdge(edgeID);
            }
        }

        OnGraphModified?.Invoke(this, log);
    }

    /// <inheritdoc/>
    public override bool RemoveEdge(uint ID)
    {
        bool IsEdgeRemoved = _Edges.ContainsKey(ID);
        GraphChangeLog<TNode> log = new(this);
        log.EdgeRemoval(ID);
        ApplyChangeSet(log);

        //wth
        return IsEdgeRemoved == true ? _Edges.ContainsKey(ID) ? false : true : false; 
    }

    /// <inheritdoc/>
    public override bool RemoveNode(uint ID)
    {
        bool IsNodeRemoved = _Nodes.ContainsKey(ID);
        GraphChangeLog<TNode> log = new(this);
        log.NodeRemoval(ID);
        ApplyChangeSet(log);

        //wth
        return IsNodeRemoved == true ? _Edges.ContainsKey(ID) ? false : true : false; 
    }

    /// <inheritdoc/>
    public override void UpsertEdge(Edge edge)
    {
        GraphChangeLog<TNode> log = new(this);
        log.EdgeUpsert(edge);
        ApplyChangeSet(log);
    }

    /// <inheritdoc/>
    public override void UpsertNode(TNode Node)
    {
        GraphChangeLog<TNode> log = new(this);
        log.NodeUpsert(Node);
        ApplyChangeSet(log);
    }
}