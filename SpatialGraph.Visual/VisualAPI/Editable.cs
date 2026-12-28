namespace SpatialGraph.Visual;

public interface IRuntime<TNode> where TNode : struct, INode
{
    IReadOnlyObservableGraph<TNode> graph {get;}
    void Step();
}

public interface IParameter<TNode> : IRuntime<TNode> where TNode : struct, INode
{
    // Somehow build something to expose some parameters to the viewer
    // Parameters: int, float, slider (int or float with min and max value), enum, bool, and text for some label.
}