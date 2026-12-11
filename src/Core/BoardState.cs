using System;
using System.Collections.Generic;

namespace TenTen.Core;

/// <summary>
/// Pure C# 10x10 board state for 1010!.
/// Tracks occupied cells and provides placement and line-clearing logic.
/// No Godot dependency.
/// </summary>
public sealed class BoardState
{
    public const int GridSize = 10;

    private readonly bool[,] cells = new bool[GridSize, GridSize];

    /// <summary>
    /// Gets whether the cell at (x, y) is occupied.
    /// </summary>
    public bool IsOccupied(int x, int y) => cells[x, y];

    /// <summary>
    /// Gets a snapshot of the current board state (copy).
    /// </summary>
    public bool[,] GetSnapshot()
    {
        var copy = new bool[GridSize, GridSize];
        Array.Copy(cells, copy, cells.Length);
        return copy;
    }

    /// <summary>
    /// Checks if a piece can be placed at the given origin without overlapping occupied cells
    /// or going out of bounds.
    /// </summary>
    public bool CanPlace(PieceShape piece, int originX, int originY)
    {
        ArgumentNullException.ThrowIfNull(piece);

        // Bounds check: all cells must fit within the grid.
        if (originX < 0 || originY < 0)
        {
            return false;
        }

        if (originX + piece.Width > GridSize ||
            originY + piece.Height > GridSize)
        {
            return false;
        }

        // Overlap check: no cell can be on top of an occupied one.
        foreach (var (dx, dy) in piece.Cells)
        {
            if (cells[originX + dx, originY + dy])
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Places the piece at the given origin and clears all full rows and columns
    /// simultaneously based on the board state right after placement.
    /// Returns the total number of rows and columns cleared.
    /// Throws if the piece cannot be placed.
    /// </summary>
    public int Place(PieceShape piece, int originX, int originY)
    {
        ArgumentNullException.ThrowIfNull(piece);

        if (!CanPlace(piece, originX, originY))
        {
            throw new InvalidOperationException(
                $"Cannot place piece '{piece.Id}' at ({originX}, {originY}).");
        }

        // Place the piece.
        foreach (var (dx, dy) in piece.Cells)
        {
            cells[originX + dx, originY + dy] = true;
        }

        // Detect all full rows and full columns before clearing anything,
        // so row+column intersections clear simultaneously.
        var fullRows = new List<int>();
        var fullColumns = new List<int>();

        for (int y = 0; y < GridSize; y++)
        {
            bool full = true;
            for (int x = 0; x < GridSize; x++)
            {
                if (!cells[x, y])
                {
                    full = false;
                    break;
                }
            }

            if (full)
            {
                fullRows.Add(y);
            }
        }

        for (int x = 0; x < GridSize; x++)
        {
            bool full = true;
            for (int y = 0; y < GridSize; y++)
            {
                if (!cells[x, y])
                {
                    full = false;
                    break;
                }
            }

            if (full)
            {
                fullColumns.Add(x);
            }
        }

        // Clear all detected rows and columns.
        foreach (int y in fullRows)
        {
            for (int x = 0; x < GridSize; x++)
            {
                cells[x, y] = false;
            }
        }

        foreach (int x in fullColumns)
        {
            for (int y = 0; y < GridSize; y++)
            {
                cells[x, y] = false;
            }
        }

        return fullRows.Count + fullColumns.Count;
    }

    /// <summary>
    /// Checks if any piece from the given list can be placed somewhere on the board.
    /// </summary>
    public bool HasAnyValidMove(IReadOnlyList<PieceShape> pieces)
    {
        ArgumentNullException.ThrowIfNull(pieces);

        foreach (var piece in pieces)
        {
            for (int y = 0; y < GridSize; y++)
            {
                for (int x = 0; x < GridSize; x++)
                {
                    if (CanPlace(piece, x, y))
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }

    /// <summary>
    /// Clears the entire board.
    /// </summary>
    public void Clear()
    {
        Array.Clear(cells);
    }
}
