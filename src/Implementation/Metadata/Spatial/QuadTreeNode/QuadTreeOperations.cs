using System.Numerics;

namespace SpatialGraph.Metadata;

/// <summary>
/// Spatial indexing operations for a 2D node quadtree.
/// </summary>
/// <seealso cref="QuadTreeNode"/>
public static class QuadTreeNodeOperations
{
    //I am not proud of it but this is written by AI. The entire quadtree stuff is so out of my comprehension.
    //Possible rebuild.
    /// <summary>
    /// Find nearest node from a node.
    /// </summary>
    /// <param name="Quadtree">Quadtree where the node resides.</param>
    /// <param name="SourceNodeID">ID of the node to find its nearest neighbor.</param>
    /// <returns>ID of the nearest neighbor of a node. Returns the ID of the current node if the quadtree only has one node.</returns>
    public static uint FindNearest(this QuadTreeNode Quadtree, uint SourceNodeID)
    {
        // Get source node.
        IReadOnlyQuadTreeNodeCell currNodeCell = Quadtree.CurrentCellOfNode(SourceNodeID);

        Node2D SourceNode = currNodeCell.Nodes[SourceNodeID];

        // Initialize search.
        uint BestNodeID = SourceNodeID;
        float BestDistance = float.PositiveInfinity;

        // Priority queue: cells ordered by minimum possible distance.
        PriorityQueue<IReadOnlyQuadTreeNodeCell, float> Queue = new();

        IReadOnlyQuadTreeNodeCell Root = Quadtree.ParentCell();

        Queue.Enqueue(Root, MinimumDistanceSquared(SourceNode.Loc, Root));

        while (Queue.Count > 0)
        {
            // Get the most promising cell.
            IReadOnlyQuadTreeNodeCell Cell = Queue.Dequeue();

            // If this cell cannot contain a closer node, stop.
            float CellDistance = MinimumDistanceSquared(SourceNode.Loc, Cell);

            if (CellDistance >= BestDistance)
                break;

            // Leaf cell: examine actual nodes.
            if (!Cell.Subdivided)
            {
                foreach (Node2D Node in Cell.Nodes.Values)
                {
                    // Ignore the source node itself.
                    if (Node.ID == SourceNodeID)
                        continue;

                    float Distance = Vector2.DistanceSquared(
                        SourceNode.Loc,
                        Node.Loc
                    );

                    if (Distance < BestDistance)
                    {
                        BestDistance = Distance;
                        BestNodeID = Node.ID;
                    }
                }

                continue;
            }

            // Internal cell: enqueue existing children.
            EnqueueChild(Cell.UpperLeft());
            EnqueueChild(Cell.UpperRight());
            EnqueueChild(Cell.LowerLeft());
            EnqueueChild(Cell.LowerRight());

            void EnqueueChild(IReadOnlyQuadTreeNodeCell? Child)
            {
                if (Child == null)
                    return;

                float Distance = MinimumDistanceSquared(
                    SourceNode.Loc,
                    Child
                );

                if (Distance < BestDistance)
                {
                    Queue.Enqueue(Child, Distance);
                }
            }
        }

        return BestNodeID;
    }

    /// <summary>
    /// Calculates the minimum squared distance between a point
    /// and a rectangular cell.
    /// </summary>
    static float MinimumDistanceSquared(Vector2 Point, IReadOnlyQuadTreeNodeCell Cell)
    {
        float DX = MathF.Max(
            MathF.Max(Cell.West - Point.X, 0),
            Point.X - Cell.East
        );

        float DY = MathF.Max(
            MathF.Max(Cell.South - Point.Y, 0),
            Point.Y - Cell.North
        );

        return (DX * DX) + (DY * DY);
    }

    /// <summary>
    /// Find nodes within a circle in a quadtree.
    /// </summary>
    /// <param name="Quadtree">Quadtree where the nodes resides.</param>
    /// <param name="Location">Center point of the circle.</param>
    /// <param name="Radius">Radius of the circle</param>
    /// <returns>Nodes within a circle.</returns>
    public static IEnumerable<uint> QueryCircle(
        this QuadTreeNode Quadtree,
        Vector2 Location,
        float Radius)
    {
        if (Radius < 0)
            throw new ArgumentOutOfRangeException(nameof(Radius));

        float RadiusSquared = Radius * Radius;

        // Start searching from the root cell.
        foreach (uint ID in SearchCell(Quadtree.ParentCell()))
            yield return ID;

        IEnumerable<uint> SearchCell(IReadOnlyQuadTreeNodeCell Cell)
        {
            // Ignore cells that cannot intersect the circle.
            if (!IntersectsCircle(Location, RadiusSquared, Cell))
                yield break;

            if (Cell.Subdivided)
            {
                if (Cell.UpperLeft() is { } UL)
                    foreach (uint ID in SearchCell(UL))
                        yield return ID;

                if (Cell.UpperRight() is { } UR)
                    foreach (uint ID in SearchCell(UR))
                        yield return ID;

                if (Cell.LowerLeft() is { } LL)
                    foreach (uint ID in SearchCell(LL))
                        yield return ID;

                if (Cell.LowerRight() is { } LR)
                    foreach (uint ID in SearchCell(LR))
                        yield return ID;
            }
            else
            {
                foreach (Node2D Node in Cell.Nodes.Values)
                {
                    if (Vector2.DistanceSquared(Location, Node.Loc)
                        <= RadiusSquared)
                    {
                        yield return Node.ID;
                    }
                }
            }
        }
    }

    /// <summary>
    /// Checks whether a circle intersects a rectangular cell.
    /// </summary>
    static bool IntersectsCircle(
        Vector2 Location,
        float RadiusSquared,
        IReadOnlyQuadTreeNodeCell Cell)
    {
        float ClosestX = Math.Clamp(
            Location.X, Cell.West, Cell.East);

        float ClosestY = Math.Clamp(
            Location.Y, Cell.South, Cell.North);

        float DX = Location.X - ClosestX;
        float DY = Location.Y - ClosestY;

        return DX * DX + DY * DY <= RadiusSquared;
    }


    /// <summary>
    /// Find nodes withn an axis aligned bounding box in a 2D quadtree.
    /// </summary>
    /// <param name="Quadtree">Quadtree where the nodes resides.</param>
    /// <param name="TopLeftCorner">Top left boundary of the AABB.</param>
    /// <param name="Width">Width of the AABB.</param>
    /// <param name="Height">Height of the AABB.</param>
    /// <returns>Nodes within an AABB.</returns>
    public static IEnumerable<uint> QueryAABB(this QuadTreeNode Quadtree, Vector2 TopLeftCorner, float Width, float Height)
    {
        if (Width < 0)
            throw new ArgumentOutOfRangeException(nameof(Width));

        if (Height < 0)
            throw new ArgumentOutOfRangeException(nameof(Height));

        float West = TopLeftCorner.X;
        float East = West + Width;
        float North = TopLeftCorner.Y;
        float South = North - Height;

        // Start searching from the root cell.
        foreach (uint ID in SearchCell(Quadtree.ParentCell()))
            yield return ID;

        IEnumerable<uint> SearchCell(IReadOnlyQuadTreeNodeCell Cell)
        {
            // Ignore cells that don't overlap the search rectangle.
            if (!IntersectsAABB(West, East, South, North, Cell))
                yield break;

            if (Cell.Subdivided)
            {
                if (Cell.UpperLeft() is { } UL)
                    foreach (uint ID in SearchCell(UL))
                        yield return ID;

                if (Cell.UpperRight() is { } UR)
                    foreach (uint ID in SearchCell(UR))
                        yield return ID;

                if (Cell.LowerLeft() is { } LL)
                    foreach (uint ID in SearchCell(LL))
                        yield return ID;

                if (Cell.LowerRight() is { } LR)
                    foreach (uint ID in SearchCell(LR))
                        yield return ID;
            }
            else
            {
                foreach (Node2D Node in Cell.Nodes.Values)
                {
                    Vector2 Loc = Node.Loc;

                    if (Loc.X >= West && Loc.X <= East &&
                        Loc.Y >= South && Loc.Y <= North)
                    {
                        yield return Node.ID;
                    }
                }
            }
        }
    }

    /// <summary>
    /// Checks whether two axis-aligned rectangles overlap.
    /// </summary>
    static bool IntersectsAABB(float West, float East, float South, float North, IReadOnlyQuadTreeNodeCell Cell)
    {
        return West <= Cell.East && East >= Cell.West && South <= Cell.North && North >= Cell.South;
    }
}