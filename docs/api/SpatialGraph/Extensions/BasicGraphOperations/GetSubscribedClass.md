## BasicGraphOperations\.GetSubscribedClass Method

| Overloads | |
| :--- | :--- |
| [GetSubscribedClass&lt;TGraphPlugin,TNode&gt;(this IInterceptableObservableGraph&lt;TNode&gt;)](GetSubscribedClass.md#SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClass_TGraphPlugin,TNode_(thisSpatialGraph.IInterceptableObservableGraph_TNode_) 'SpatialGraph\.Extensions\.BasicGraphOperations\.GetSubscribedClass<TGraphPlugin,TNode>(this SpatialGraph\.IInterceptableObservableGraph<TNode>)') | Get classes subscribed to OnGraphModified including classes subscribed from a plugin\. |
| [GetSubscribedClass&lt;TGraphPlugin,TNode&gt;(this IReadOnlyObservableGraph&lt;TNode&gt;)](GetSubscribedClass.md#SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClass_TGraphPlugin,TNode_(thisSpatialGraph.IReadOnlyObservableGraph_TNode_) 'SpatialGraph\.Extensions\.BasicGraphOperations\.GetSubscribedClass<TGraphPlugin,TNode>(this SpatialGraph\.IReadOnlyObservableGraph<TNode>)') | Get classes subscribed to OnGraphModified including classes subscribed from a plugin\. |

<a name='SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClass_TGraphPlugin,TNode_(thisSpatialGraph.IInterceptableObservableGraph_TNode_)'></a>

## BasicGraphOperations\.GetSubscribedClass<TGraphPlugin,TNode>(this IInterceptableObservableGraph<TNode>) Method

Get classes subscribed to OnGraphModified including classes subscribed from a plugin\.

```csharp
public static TGraphPlugin[] GetSubscribedClass<TGraphPlugin,TNode>(this SpatialGraph.IInterceptableObservableGraph<TNode> graph)
    where TNode : struct, SpatialGraph.INode;
```
#### Type parameters

<a name='SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClass_TGraphPlugin,TNode_(thisSpatialGraph.IInterceptableObservableGraph_TNode_).TGraphPlugin'></a>

`TGraphPlugin`

GraphPlugin to find\.

<a name='SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClass_TGraphPlugin,TNode_(thisSpatialGraph.IInterceptableObservableGraph_TNode_).TNode'></a>

`TNode`

Type of node the graph uses\.
#### Parameters

<a name='SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClass_TGraphPlugin,TNode_(thisSpatialGraph.IInterceptableObservableGraph_TNode_).graph'></a>

`graph` [SpatialGraph\.IInterceptableObservableGraph&lt;](../../IInterceptableObservableGraph_TNode_/index.md 'SpatialGraph\.IInterceptableObservableGraph<TNode>')[TNode](index.md#SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClass_TGraphPlugin,TNode_(thisSpatialGraph.IInterceptableObservableGraph_TNode_).TNode 'SpatialGraph\.Extensions\.BasicGraphOperations\.GetSubscribedClass<TGraphPlugin,TNode>(this SpatialGraph\.IInterceptableObservableGraph<TNode>)\.TNode')[&gt;](../../IInterceptableObservableGraph_TNode_/index.md 'SpatialGraph\.IInterceptableObservableGraph<TNode>')

Graph to find the GraphPlugin\.

#### Returns
[TGraphPlugin](index.md#SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClass_TGraphPlugin,TNode_(thisSpatialGraph.IInterceptableObservableGraph_TNode_).TGraphPlugin 'SpatialGraph\.Extensions\.BasicGraphOperations\.GetSubscribedClass<TGraphPlugin,TNode>(this SpatialGraph\.IInterceptableObservableGraph<TNode>)\.TGraphPlugin')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
Classes directly subscribed to the base graph\.

<a name='SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClass_TGraphPlugin,TNode_(thisSpatialGraph.IReadOnlyObservableGraph_TNode_)'></a>

## BasicGraphOperations\.GetSubscribedClass<TGraphPlugin,TNode>(this IReadOnlyObservableGraph<TNode>) Method

Get classes subscribed to OnGraphModified including classes subscribed from a plugin\.

```csharp
public static TGraphPlugin[] GetSubscribedClass<TGraphPlugin,TNode>(this SpatialGraph.IReadOnlyObservableGraph<TNode> graph)
    where TNode : struct, SpatialGraph.INode;
```
#### Type parameters

<a name='SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClass_TGraphPlugin,TNode_(thisSpatialGraph.IReadOnlyObservableGraph_TNode_).TGraphPlugin'></a>

`TGraphPlugin`

GraphPlugin to find\.

<a name='SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClass_TGraphPlugin,TNode_(thisSpatialGraph.IReadOnlyObservableGraph_TNode_).TNode'></a>

`TNode`

Type of node the graph uses\.
#### Parameters

<a name='SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClass_TGraphPlugin,TNode_(thisSpatialGraph.IReadOnlyObservableGraph_TNode_).graph'></a>

`graph` [SpatialGraph\.IReadOnlyObservableGraph&lt;](../../IReadOnlyObservableGraph_TNode_/index.md 'SpatialGraph\.IReadOnlyObservableGraph<TNode>')[TNode](index.md#SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClass_TGraphPlugin,TNode_(thisSpatialGraph.IReadOnlyObservableGraph_TNode_).TNode 'SpatialGraph\.Extensions\.BasicGraphOperations\.GetSubscribedClass<TGraphPlugin,TNode>(this SpatialGraph\.IReadOnlyObservableGraph<TNode>)\.TNode')[&gt;](../../IReadOnlyObservableGraph_TNode_/index.md 'SpatialGraph\.IReadOnlyObservableGraph<TNode>')

Graph to find the GraphPlugin\.

#### Returns
[TGraphPlugin](index.md#SpatialGraph.Extensions.BasicGraphOperations.GetSubscribedClass_TGraphPlugin,TNode_(thisSpatialGraph.IReadOnlyObservableGraph_TNode_).TGraphPlugin 'SpatialGraph\.Extensions\.BasicGraphOperations\.GetSubscribedClass<TGraphPlugin,TNode>(this SpatialGraph\.IReadOnlyObservableGraph<TNode>)\.TGraphPlugin')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
Classes directly subscribed to the base graph\.