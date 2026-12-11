using System.Collections.Generic;
using System.Linq;

namespace TenTen.Core;

/// <summary>
/// Immutable piece shape defined as cell offsets from its origin.
/// Pieces do not rotate.
/// </summary>
public sealed record PieceShape(string Id, IReadOnlyList<(int X, int Y)> Cells)
{
    public int Width { get; } = Cells.Count == 0 ? 0 : Cells.Max(c => c.X) + 1;
    public int Height { get; } = Cells.Count == 0 ? 0 : Cells.Max(c => c.Y) + 1;
}

/// <summary>
/// Catalog of the initial 8 varied piece shapes (mix of horizontal and vertical).
/// Shapes are static data, no rotation.
/// </summary>
public static class PieceCatalog
{
    /// <summary>Single 1x1 cell.</summary>
    public static readonly PieceShape Dot = new("dot", [(0, 0)]);

    /// <summary>Horizontal 1x2.</summary>
    public static readonly PieceShape DominoH = new("domino_h", [(0, 0), (1, 0)]);

    /// <summary>Horizontal 1x3.</summary>
    public static readonly PieceShape LineH3 = new("line_h3", [(0, 0), (1, 0), (2, 0)]);

    /// <summary>Vertical 3x1.</summary>
    public static readonly PieceShape LineV3 = new("line_v3", [(0, 0), (0, 1), (0, 2)]);

    /// <summary>Vertical 4x1.</summary>
    public static readonly PieceShape LineV4 = new("line_v4", [(0, 0), (0, 1), (0, 2), (0, 3)]);

    /// <summary>2x2 square.</summary>
    public static readonly PieceShape Square2x2 = new("square2", [(0, 0), (1, 0), (0, 1), (1, 1)]);

    /// <summary>L-tromino (3 cells in an L).</summary>
    public static readonly PieceShape CornerL = new("corner_l", [(0, 0), (0, 1), (1, 1)]);

    /// <summary>T-tetromino (4 cells).</summary>
    public static readonly PieceShape TeeT = new("tee_t", [(0, 0), (1, 0), (2, 0), (1, 1)]);

    private static readonly PieceShape[] AllShapes =
    [
        Dot,
        DominoH,
        LineH3,
        LineV3,
        LineV4,
        Square2x2,
        CornerL,
        TeeT,
    ];

    public static IReadOnlyList<PieceShape> All => AllShapes;

    public static PieceShape GetByIndex(int index) => AllShapes[index];
}
