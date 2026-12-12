#nullable enable

using System;
using System.Collections.Generic;

namespace TenTen.Core;

/// <summary>
/// Pure C# game session for 1010!: owns the board, the 3-slot tray,
/// the score, the best score (kept across restarts) and the game-over state.
/// No Godot dependency.
/// </summary>
public sealed class GameSession
{
    public const int TraySlots = 3;

    private const int PointsPerCell = 1;
    private const int PointsPerClearedLine = 10;

    private readonly BoardState board = new();
    private readonly Random random = new();
    private readonly PieceShape?[] tray = new PieceShape?[TraySlots];

    /// <summary>Gets the board state.</summary>
    public BoardState Board => board;

    /// <summary>Gets the 3-slot tray.</summary>
    public IReadOnlyList<PieceShape?> Tray => tray;

    /// <summary>Gets the current score.</summary>
    public int Score { get; private set; }

    /// <summary>Gets the best score, kept across restarts.</summary>
    public int BestScore { get; private set; }

    /// <summary>Gets whether the game is over (no valid moves left).</summary>
    public bool IsGameOver { get; private set; }

    public GameSession()
    {
        RefillTray();
    }

    /// <summary>
    /// Tries to place the piece in the given tray slot at the given origin.
    /// Returns false when the placement is not possible.
    /// On success it updates the score, refills the tray when all slots are
    /// empty and flags game over when no valid move remains.
    /// </summary>
    public bool TryPlace(int slotIndex, int originX, int originY)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(slotIndex);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(slotIndex, TraySlots);

        if (IsGameOver)
        {
            throw new InvalidOperationException("Cannot place a piece after game over.");
        }

        if (tray[slotIndex] is not { } piece || !board.CanPlace(piece, originX, originY))
        {
            return false;
        }

        int cleared = board.Place(piece, originX, originY);
        tray[slotIndex] = null;
        Score += piece.Cells.Count * PointsPerCell + cleared * PointsPerClearedLine;

        if (Score > BestScore)
        {
            BestScore = Score;
        }

        if (TrayIsEmpty)
        {
            RefillTray();
        }

        IsGameOver = !board.HasAnyValidMove(RemainingPieces());

        return true;
    }

    /// <summary>
    /// Restarts the game: clears the board, resets the score and refills the tray.
    /// BestScore is kept.
    /// </summary>
    public void Restart()
    {
        board.Clear();
        Score = 0;
        IsGameOver = false;
        RefillTray();
    }

    private bool TrayIsEmpty => tray[0] is null && tray[1] is null && tray[2] is null;

    /// <summary>Fills all 3 tray slots with random pieces.</summary>
    private void RefillTray()
    {
        for (int i = 0; i < TraySlots; i++)
        {
            tray[i] = PieceCatalog.GetByIndex(random.Next(PieceCatalog.All.Count));
        }
    }

    private List<PieceShape> RemainingPieces()
    {
        var pieces = new List<PieceShape>();
        foreach (var piece in tray)
        {
            if (piece is not null)
            {
                pieces.Add(piece);
            }
        }

        return pieces;
    }
}
