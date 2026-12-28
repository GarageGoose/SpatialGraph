## OrderedEdgesByAngle2D\.EdgesAnglesOnNode(uint) Method

Returns a dictionary of connected edges from a node with its angle relative to the node\. Keyed by ID, returns node in radians\.

```csharp
public SpatialGraph.Metadata.IEdgesByAngle EdgesAnglesOnNode(uint nodeID);
```
#### Parameters

<a name='SpatialGraph.Metadata.OrderedEdgesByAngle2D.EdgesAnglesOnNode(uint).nodeID'></a>

`nodeID` [System\.UInt32](https://learn.microsoft.com/en-us/dotnet/api/system.uint32 'System\.UInt32')

ID of the node to get its connected edges\.

#### Returns
[IEdgesByAngle](../IEdgesByAngle/index.md 'SpatialGraph\.Metadata\.IEdgesByAngle')  
Dictionary of connected edges\.