## IEdgesByAngle Interface

Ordered edges by its angle relative to a node connected to it\.

```csharp
public interface IEdgesByAngle
```

| Properties | |
| :--- | :--- |
| [OrderedEdges](OrderedEdges.md 'SpatialGraph\.Metadata\.IEdgesByAngle\.OrderedEdges') | List of edges connected to a node, ordered by its angle\. |

| Methods | |
| :--- | :--- |
| [NextEdge(uint)](NextEdge(uint).md 'SpatialGraph\.Metadata\.IEdgesByAngle\.NextEdge(uint)') | The next edge of an edge in terms of its angle from its node\. |
| [PreviousEdge(uint)](PreviousEdge(uint).md 'SpatialGraph\.Metadata\.IEdgesByAngle\.PreviousEdge(uint)') | The previous edge of an edge in terms of its angle from its node\. |
