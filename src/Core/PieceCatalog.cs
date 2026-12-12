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
/// Catalog of the classic 19-piece 1010! piece shapes (no rotation).
/// Shapes are static data.
/// </summary>
public static class PieceCatalog
{
    /// <summary>Single 1x1 cell.</summary>
    public static readonly PieceShape Dot = new("dot", [(0, 0)]);

    // Horizontal bars.
    /// <summary>Horizontal 1x2.</summary>
    public static readonly PieceShape BarH2 = new("bar_h2", [(0, 0), (1, 0)]);

    /// <summary>Horizontal 1x3.</summary>
    public static readonly PieceShape BarH3 = new("bar_h3", [(0, 0), (1, 0), (2, 0)]);

    /// <summary>Horizontal 1x4.</summary>
    public static readonly PieceShape BarH4 = new("bar_h4", [(0, 0), (1, 0), (2, 0), (3, 0)]);

    /// <summary>Horizontal 1x5.</summary>
    public static readonly PieceShape BarH5 = new("bar_h5", [(0, 0), (1, 0), (2, 0), (3, 0), (4, 0)]);

    // Vertical bars.
    /// <summary>Vertical 2x1.</summary>
    public static readonly PieceShape BarV2 = new("bar_v2", [(0, 0), (0, 1)]);

    /// <summary>Vertical 3x1.</summary>
    public static readonly PieceShape BarV3 = new("bar_v3", [(0, 0), (0, 1), (0, 2)]);

    /// <summary>Vertical 4x1.</summary>
    public static readonly PieceShape BarV4 = new("bar_v4", [(0, 0), (0, 1), (0, 2), (0, 3)]);

    /// <summary>Vertical 5x1.</summary>
    public static readonly PieceShape BarV5 = new("bar_v5", [(0, 0), (0, 1), (0, 2), (0, 3), (0, 4)]);

    // Squares.
    /// <summary>2x2 square.</summary>
    public static readonly PieceShape Square2x2 = new("square2", [(0, 0), (1, 0), (0, 1), (1, 1)]);

    /// <summary>3x3 square.</summary>
    public static readonly PieceShape Square3x3 = new("square3",
    [
        (0, 0), (1, 0), (2, 0),
        (0, 1), (1, 1), (2, 1),
        (0, 2), (1, 2), (2, 2),
    ]);

    // Small 3-cell L corners inside a 2x2 box, all 4 orientations.
    /// <summary>Small corner missing top-left cell.</summary>
    public static readonly PieceShape CornerSmallTL = new("corner_small_tl", [(1, 0), (0, 1), (1, 1)]);

    /// <summary>Small corner missing top-right cell.</summary>
    public static readonly PieceShape CornerSmallTR = new("corner_small_tr", [(0, 0), (0, 1), (1, 1)]);

    /// <summary>Small corner missing bottom-left cell.</summary>
    public static readonly PieceShape CornerSmallBL = new("corner_small_bl", [(0, 0), (1, 0), (1, 1)]);

    /// <summary>Small corner missing bottom-right cell.</summary>
    public static readonly PieceShape CornerSmallBR = new("corner_small_br", [(0, 0), (1, 0), (0, 1)]);

    // Large 5-cell L corners inside a 3x3 box, all 4 orientations.
    /// <summary>Large corner with vertical arm left and horizontal arm bottom.</summary>
    public static readonly PieceShape CornerLargeLB = new("corner_large_lb",
    [
        (0, 0), (0, 1), (0, 2),
        (1, 2), (2, 2),
    ]);

    /// <summary>Large corner with vertical arm left and horizontal arm top.</summary>
    public static readonly PieceShape CornerLargeLT = new("corner_large_lt",
    [
        (0, 0), (0, 1), (0, 2),
        (1, 0), (2, 0),
    ]);

    /// <summary>Large corner with vertical arm right and horizontal arm top.</summary>
    public static readonly PieceShape CornerLargeRT = new("corner_large_rt",
    [
        (0, 0), (1, 0), (2, 0),
        (2, 1), (2, 2),
    ]);

    /// <summary>Large corner with vertical arm right and horizontal arm bottom.</summary>
    public static readonly PieceShape CornerLargeRB = new("corner_large_rb",
    [
        (0, 2), (1, 2), (2, 2),
        (2, 0), (2, 1),
    ]);

    private static readonly PieceShape[] AllShapes =
    [
        Dot,
        BarH2, BarH3, BarH4, BarH5,
        BarV2, BarV3, BarV4, BarV5,
        Square2x2, Square3x3,
        CornerSmallTL, CornerSmallTR, CornerSmallBL, CornerSmallBR,
        CornerLargeLB, CornerLargeLT, CornerLargeRT, CornerLargeRB,
    ];

    public static IReadOnlyList<PieceShape> All => AllShapes;

    public static PieceShape GetByIndex(int index) => AllShapes[index];
}
