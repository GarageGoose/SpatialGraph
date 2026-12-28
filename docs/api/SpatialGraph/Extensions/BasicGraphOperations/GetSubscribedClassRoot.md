## BasicGraphOperations\.GetSubscribedClassRoot Method

| Overloads | |
| :--- | :--- |
| [GetSubscribedClassRoot&lt;TGraphPlugin,TNode&gt;(this IInterceptableObservableGraph&lt;TNode&gt;)](GetSubscribedClassRoot.md#SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClassRoot_TGraphPlugin,TNode_(thisSpatialGraph.IInterceptableObservableGraph_TNode_) 'SpatialGraph\.Extensions\.BasicGraphOperations\.GetSubscribedClassRoot<TGraphPlugin,TNode>(this SpatialGraph\.IInterceptableObservableGraph<TNode>)') | Get classes subscribed to OnGraphModified directly subscribed to the base graph\. |
| [GetSubscribedClassRoot&lt;TGraphPlugin,TNode&gt;(this IReadOnlyObservableGraph&lt;TNode&gt;)](GetSubscribedClassRoot.md#SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClassRoot_TGraphPlugin,TNode_(thisSpatialGraph.IReadOnlyObservableGraph_TNode_) 'SpatialGraph\.Extensions\.BasicGraphOperations\.GetSubscribedClassRoot<TGraphPlugin,TNode>(this SpatialGraph\.IReadOnlyObservableGraph<TNode>)') | Get classes subscribed to OnGraphModified directly subscribed to the base graph\. |

<a name='SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClassRoot_TGraphPlugin,TNode_(thisSpatialGraph.IInterceptableObservableGraph_TNode_)'></a>

## BasicGraphOperations\.GetSubscribedClassRoot<TGraphPlugin,TNode>(this IInterceptableObservableGraph<TNode>) Method

Get classes subscribed to OnGraphModified directly subscribed to the base graph\.

```csharp
public static TGraphPlugin[] GetSubscribedClassRoot<TGraphPlugin,TNode>(this SpatialGraph.IInterceptableObservableGraph<TNode> graph)
    where TNode : struct, SpatialGraph.INode;
```
#### Type parameters

<a name='SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClassRoot_TGraphPlugin,TNode_(thisSpatialGraph.IInterceptableObservableGraph_TNode_).TGraphPlugin'></a>

`TGraphPlugin`

Class to find\.

<a name='SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClassRoot_TGraphPlugin,TNode_(thisSpatialGraph.IInterceptableObservableGraph_TNode_).TNode'></a>

`TNode`

Type of node the graph uses\.
#### Parameters

<a name='SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClassRoot_TGraphPlugin,TNode_(thisSpatialGraph.IInterceptableObservableGraph_TNode_).graph'></a>

`graph` [SpatialGraph\.IInterceptableObservableGraph&lt;](../../IInterceptableObservableGraph_TNode_/index.md 'SpatialGraph\.IInterceptableObservableGraph<TNode>')[TNode](index.md#SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClassRoot_TGraphPlugin,TNode_(thisSpatialGraph.IInterceptableObservableGraph_TNode_).TNode 'SpatialGraph\.Extensions\.BasicGraphOperations\.GetSubscribedClassRoot<TGraphPlugin,TNode>(this SpatialGraph\.IInterceptableObservableGraph<TNode>)\.TNode')[&gt;](../../IInterceptableObservableGraph_TNode_/index.md 'SpatialGraph\.IInterceptableObservableGraph<TNode>')

Graph to find the GraphPlugin\.

#### Returns
[TGraphPlugin](index.md#SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClassRoot_TGraphPlugin,TNode_(thisSpatialGraph.IInterceptableObservableGraph_TNode_).TGraphPlugin 'SpatialGraph\.Extensions\.BasicGraphOperations\.GetSubscribedClassRoot<TGraphPlugin,TNode>(this SpatialGraph\.IInterceptableObservableGraph<TNode>)\.TGraphPlugin')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
Classes directly subscribed to the base graph\.

<a name='SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClassRoot_TGraphPlugin,TNode_(thisSpatialGraph.IReadOnlyObservableGraph_TNode_)'></a>

## BasicGraphOperations\.GetSubscribedClassRoot<TGraphPlugin,TNode>(this IReadOnlyObservableGraph<TNode>) Method

Get classes subscribed to OnGraphModified directly subscribed to the base graph\.

```csharp
public static TGraphPlugin[] GetSubscribedClassRoot<TGraphPlugin,TNode>(this SpatialGraph.IReadOnlyObservableGraph<TNode> graph)
    where TNode : struct, SpatialGraph.INode;
```
#### Type parameters

<a name='SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClassRoot_TGraphPlugin,TNode_(thisSpatialGraph.IReadOnlyObservableGraph_TNode_).TGraphPlugin'></a>

`TGraphPlugin`

Class to find\.

<a name='SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClassRoot_TGraphPlugin,TNode_(thisSpatialGraph.IReadOnlyObservableGraph_TNode_).TNode'></a>

`TNode`

Type of node the graph uses\.
#### Parameters

<a name='SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClassRoot_TGraphPlugin,TNode_(thisSpatialGraph.IReadOnlyObservableGraph_TNode_).graph'></a>

`graph` [SpatialGraph\.IReadOnlyObservableGraph&lt;](../../IReadOnlyObservableGraph_TNode_/index.md 'SpatialGraph\.IReadOnlyObservableGraph<TNode>')[TNode](index.md#SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClassRoot_TGraphPlugin,TNode_(thisSpatialGraph.IReadOnlyObservableGraph_TNode_).TNode 'SpatialGraph\.Extensions\.BasicGraphOperations\.GetSubscribedClassRoot<TGraphPlugin,TNode>(this SpatialGraph\.IReadOnlyObservableGraph<TNode>)\.TNode')[&gt;](../../IReadOnlyObservableGraph_TNode_/index.md 'SpatialGraph\.IReadOnlyObservableGraph<TNode>')

Graph to find the GraphPlugin\.

#### Returns
[TGraphPlugin](index.md#SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClassRoot_TGraphPlugin,TNode_(thisSpatialGraph.IReadOnlyObservableGraph_TNode_).TGraphPlugin 'SpatialGraph\.Extensions\.BasicGraphOperations\.GetSubscribedClassRoot<TGraphPlugin,TNode>(this SpatialGraph\.IReadOnlyObservableGraph<TNode>)\.TGraphPlugin')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
Classes directly subscribed to the base graph\.