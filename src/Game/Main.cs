using System;
using Godot;
using TenTen.Core;

namespace TenTen.Game;

public partial class Main : Node2D
{
    private const int TraySlots = 3;

    private readonly BoardState board = new();
    private readonly Random random = new();
    private readonly PieceShape?[] tray = new PieceShape?[TraySlots];

    private int dragSlot = -1;
    private Vector2 dragPointer;
    private Vector2I? dragTargetCell;
    private bool gameOver;
    private string statusMessage = "";
    private int score;

    private Vector2 viewportSize;
    private Vector2 boardOrigin;
    private float boardSize;
    private float cellSize;
    private float hudHeight = 120f;
    private readonly Rect2[] trayRects = new Rect2[TraySlots];


    public override void _Ready()
    {
        GetViewport().SizeChanged += OnViewportSizeChanged;
        UpdateLayout();
        RefillTray();
    }

    public override void _ExitTree()
    {
        GetViewport().SizeChanged -= OnViewportSizeChanged;
    }

    public override void _Input(InputEvent @event)
    {
        if (gameOver)
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            {
                Restart();
            }

            return;
        }

        if (@event is InputEventMouseMotion motion)
        {
            if (dragSlot < 0)
            {
                return;
            }

            dragPointer = motion.Position;
            UpdateDragTarget();
            QueueRedraw();
            return;
        }

        if (@event is not InputEventMouseButton { ButtonIndex: MouseButton.Left } button)
        {
            return;
        }

        if (button.Pressed)
        {
            if (dragSlot >= 0)
            {
                return;
            }

            int slot = SlotAtPosition(button.Position);
            if (slot >= 0 && tray[slot] is not null)
            {
                StartDrag(slot, button.Position);
            }
        }
        else if (dragSlot >= 0)
        {
            EndDrag();
        }
    }

    private void StartDrag(int slot, Vector2 pointer)
    {
        dragSlot = slot;
        dragPointer = pointer;
        UpdateDragTarget();
        QueueRedraw();
    }

    private void UpdateDragTarget()
    {
        dragTargetCell = CellAtPosition(DragPieceCenter());
    }

    private Vector2 DragPieceCenter() =>
        dragPointer + Vector2.Up * (1.5f * cellSize);

    private void EndDrag()
    {
        int slot = dragSlot;
        var piece = tray[slot];
        bool placed = false;

        if (dragTargetCell is { } target && board.CanPlace(piece, target.X, target.Y))
        {
            int cleared = board.Place(piece, target.X, target.Y);
            score += piece.Cells.Count + cleared * 10;
            tray[slot] = null;
            placed = true;
        }

        dragSlot = -1;
        dragTargetCell = null;

        if (placed)
        {
            if (tray[0] is null && tray[1] is null && tray[2] is null)
            {
                RefillTray();
            }

            if (!board.HasAnyValidMove(RemainingPieces()))
            {
                gameOver = true;
                statusMessage = "Fin del juego. Toca para reiniciar.";
            }
        }

        QueueRedraw();
    }

    public override void _Draw()
    {
        DrawRect(new Rect2(Vector2.Zero, viewportSize), new Color(0.11f, 0.12f, 0.15f));
        DrawRect(new Rect2(boardOrigin, new Vector2(boardSize, boardSize)), new Color(0.16f, 0.18f, 0.22f));

        var gridColor = new Color(0.25f, 0.28f, 0.34f);
        for (int i = 0; i <= BoardState.GridSize; i++)
        {
            float offset = i * cellSize;

            DrawLine(
                boardOrigin + new Vector2(offset, 0f),
                boardOrigin + new Vector2(offset, boardSize),
                gridColor,
                1f
            );

            DrawLine(
                boardOrigin + new Vector2(0f, offset),
                boardOrigin + new Vector2(boardSize, offset),
                gridColor,
                1f
            );
        }

        // Occupied cells.
        var filledColor = new Color(0.95f, 0.65f, 0.2f);
        for (int y = 0; y < BoardState.GridSize; y++)
        {
            for (int x = 0; x < BoardState.GridSize; x++)
            {
                if (board.IsOccupied(x, y))
                {
                    DrawRect(CellRect(x, y), filledColor);
                }
            }
        }

        // Drag preview and dragged piece.
        if (dragSlot >= 0 && tray[dragSlot] is { } draggedPiece)
        {
            if (dragTargetCell is { } target)
            {
                Color previewColor = board.CanPlace(draggedPiece, target.X, target.Y)
                    ? new Color(0.3f, 0.8f, 0.4f, 0.5f)
                    : new Color(0.9f, 0.3f, 0.3f, 0.5f);
                DrawPiecePreview(draggedPiece, target.X, target.Y, previewColor);
            }

            DrawDraggedPiece(draggedPiece);
        }

        DrawTray();
        DrawHud();

        if (gameOver)
        {
            DrawGameOverOverlay();
        }
    }

    private void OnViewportSizeChanged()
    {
        UpdateLayout();
    }

    private void UpdateLayout()
    {
        viewportSize = GetViewportRect().Size;

        const float margin = 24f;
        hudHeight = 120f;
        const float trayHeight = 240f;

        var maxBoardW = MathF.Max(0f, viewportSize.X - margin * 2f);
        var maxBoardH = MathF.Max(0f, viewportSize.Y - hudHeight - trayHeight - margin * 3f);
        boardSize = MathF.Min(maxBoardW, maxBoardH);
        cellSize = boardSize / BoardState.GridSize;

        boardOrigin = new Vector2(
            (viewportSize.X - boardSize) * 0.5f,
            hudHeight + (viewportSize.Y - hudHeight - trayHeight - boardSize) * 0.5f
        );

        var trayTop = boardOrigin.Y + boardSize + margin;
        var slotWidth = (viewportSize.X - margin * 2f) / TraySlots;
        for (int i = 0; i < TraySlots; i++)
        {
            trayRects[i] = new Rect2(
                new Vector2(margin + slotWidth * i, trayTop),
                new Vector2(slotWidth, trayHeight - margin)
            );
        }

        QueueRedraw();
    }

    private void RefillTray()
    {
        for (int i = 0; i < TraySlots; i++)
        {
            tray[i] = PieceCatalog.GetByIndex(random.Next(PieceCatalog.All.Count));
        }
    }

    private void Restart()
    {
        board.Clear();
        dragSlot = -1;
        dragTargetCell = null;
        gameOver = false;
        statusMessage = "";
        score = 0;
        RefillTray();
        QueueRedraw();
    }

    private System.Collections.Generic.List<PieceShape> RemainingPieces()
    {
        var pieces = new System.Collections.Generic.List<PieceShape>();
        foreach (var piece in tray)
        {
            if (piece is not null)
            {
                pieces.Add(piece);
            }
        }

        return pieces;
    }

    private Rect2 CellRect(int x, int y) =>
        new(boardOrigin + new Vector2(x, y) * cellSize, new Vector2(cellSize, cellSize));

    private Vector2I? CellAtPosition(Vector2 position)
    {
        var local = position - boardOrigin;
        if (local.X < 0 || local.Y < 0 || local.X >= boardSize || local.Y >= boardSize)
        {
            return null;
        }

        int cellX = Math.Clamp((int)(local.X / cellSize), 0, BoardState.GridSize - 1);
        int cellY = Math.Clamp((int)(local.Y / cellSize), 0, BoardState.GridSize - 1);
        return new Vector2I(cellX, cellY);
    }

    private int SlotAtPosition(Vector2 position)
    {
        for (int i = 0; i < TraySlots; i++)
        {
            if (trayRects[i].HasPoint(position))
            {
                return i;
            }
        }

        return -1;
    }

    private void DrawPiecePreview(PieceShape piece, int originX, int originY, Color color)
    {
        foreach (var (dx, dy) in piece.Cells)
        {
            DrawRect(CellRect(originX + dx, originY + dy), color);
        }
    }

    private void DrawDraggedPiece(PieceShape piece)
    {
        Vector2 pieceCenter = DragPieceCenter();
        Vector2 topLeft = pieceCenter - new Vector2(piece.Width, piece.Height) * (cellSize * 0.5f);
        var pieceColor = new Color(0.95f, 0.65f, 0.2f);

        foreach (var (dx, dy) in piece.Cells)
        {
            DrawRect(
                new Rect2(
                    topLeft + new Vector2(dx, dy) * cellSize + new Vector2(2f, 2f),
                    new Vector2(cellSize - 4f, cellSize - 4f)
                ),
                pieceColor
            );
        }
    }

    private void DrawTray()
    {
        var slotColor = new Color(0.16f, 0.18f, 0.22f);
        var pieceColor = new Color(0.95f, 0.65f, 0.2f);

        for (int i = 0; i < TraySlots; i++)
        {
            Rect2 rect = trayRects[i];
            DrawRect(rect, slotColor, filled: false, width: 2f);

            if (i == dragSlot || tray[i] is not { } piece)
            {
                continue;
            }

            // Fit the piece inside the slot.
            const float padding = 24f;
            float scale = MathF.Min(
                (rect.Size.X - padding * 2f) / piece.Width,
                (rect.Size.Y - padding * 2f) / piece.Height
            );
            scale = MathF.Min(scale, cellSize * 0.7f);

            float pieceW = piece.Width * scale;
            float pieceH = piece.Height * scale;
            Vector2 origin = rect.GetCenter() - new Vector2(pieceW, pieceH) * 0.5f;

            foreach (var (dx, dy) in piece.Cells)
            {
                DrawRect(
                    new Rect2(
                        origin + new Vector2(dx, dy) * scale + new Vector2(2f, 2f),
                        new Vector2(scale - 4f, scale - 4f)
                    ),
                    pieceColor
                );
            }
        }
    }

    private void DrawHud()
    {
        var font = ThemeDB.FallbackFont;
        DrawString(
            font,
            new Vector2(24f, 40f),
            $"Puntos: {score}",
            HorizontalAlignment.Left,
            viewportSize.X - 48f,
            28,
            new Color(0.9f, 0.9f, 0.92f)
        );

        if (statusMessage.Length > 0)
        {
            DrawString(
                font,
                new Vector2(24f, 80f),
                statusMessage,
                HorizontalAlignment.Left,
                viewportSize.X - 48f,
                24,
                new Color(0.9f, 0.9f, 0.92f)
            );
        }
    }

    private void DrawGameOverOverlay()
    {
        DrawRect(new Rect2(Vector2.Zero, viewportSize), new Color(0f, 0f, 0f, 0.6f));

        var font = ThemeDB.FallbackFont;
        const float messageY = 0.4f;

        DrawString(
            font,
            new Vector2(viewportSize.X * 0.5f, viewportSize.Y * messageY),
            "¡Fin del juego!",
            HorizontalAlignment.Center,
            viewportSize.X,
            48,
            Colors.White
        );

        DrawString(
            font,
            new Vector2(viewportSize.X * 0.5f, viewportSize.Y * messageY + 70f),
            "Toca en cualquier lugar para reiniciar.",
            HorizontalAlignment.Center,
            viewportSize.X,
            28,
            new Color(0.9f, 0.9f, 0.92f)
        );
    }
}