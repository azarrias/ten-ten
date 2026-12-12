using System;
using Godot;
using TenTen.Core;

namespace TenTen.Game;

public partial class Main : Node2D
{
    private readonly GameSession session = new();

    private int dragSlot = -1;
    private Vector2 dragPointer;
    private Vector2I? dragTargetCell;
    private string statusMessage = "";

    private Vector2 viewportSize;
    private Vector2 boardOrigin;
    private float boardSize;
    private float cellSize;
    private float hudHeight = 120f;
    private readonly Rect2[] trayRects = new Rect2[GameSession.TraySlots];


    public override void _Ready()
    {
        GetViewport().SizeChanged += OnViewportSizeChanged;
        UpdateLayout();
    }

    public override void _ExitTree()
    {
        GetViewport().SizeChanged -= OnViewportSizeChanged;
    }

    public override void _Input(InputEvent @event)
    {
        if (session.IsGameOver)
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            {
                session.Restart();
                dragSlot = -1;
                dragTargetCell = null;
                statusMessage = "";
                QueueRedraw();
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
            if (slot >= 0 && session.Tray[slot] is not null)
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
        var target = dragTargetCell;

        dragSlot = -1;
        dragTargetCell = null;

        if (target is { } cell && session.TryPlace(slot, cell.X, cell.Y) && session.IsGameOver)
        {
            statusMessage = "Fin del juego. Toca para reiniciar.";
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
                if (session.Board.IsOccupied(x, y))
                {
                    DrawRect(CellRect(x, y), filledColor);
                }
            }
        }

        // Drag preview and dragged piece.
        if (dragSlot >= 0 && session.Tray[dragSlot] is { } draggedPiece)
        {
            if (dragTargetCell is { } target)
            {
                Color previewColor = session.Board.CanPlace(draggedPiece, target.X, target.Y)
                    ? new Color(0.3f, 0.8f, 0.4f, 0.5f)
                    : new Color(0.9f, 0.3f, 0.3f, 0.5f);
                DrawPiecePreview(draggedPiece, target.X, target.Y, previewColor);
            }

            DrawDraggedPiece(draggedPiece);
        }

        DrawTray();
        DrawHud();

        if (session.IsGameOver)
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
        var slotWidth = (viewportSize.X - margin * 2f) / GameSession.TraySlots;
        for (int i = 0; i < GameSession.TraySlots; i++)
        {
            trayRects[i] = new Rect2(
                new Vector2(margin + slotWidth * i, trayTop),
                new Vector2(slotWidth, trayHeight - margin)
            );
        }

        QueueRedraw();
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
        for (int i = 0; i < GameSession.TraySlots; i++)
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

        for (int i = 0; i < GameSession.TraySlots; i++)
        {
            Rect2 rect = trayRects[i];
            DrawRect(rect, slotColor, filled: false, width: 2f);

            if (i == dragSlot || session.Tray[i] is not { } piece)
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
            $"Puntos: {session.Score}",
            HorizontalAlignment.Left,
            viewportSize.X - 48f,
            28,
            new Color(0.9f, 0.9f, 0.92f)
        );

        DrawString(
            font,
            new Vector2(24f, 40f),
            $"Récord: {session.BestScore}",
            HorizontalAlignment.Right,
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
        const float margin = 24f;
        float textWidth = MathF.Max(0f, viewportSize.X - margin * 2f);

        DrawString(
            font,
            new Vector2(margin, viewportSize.Y * messageY),
            "¡Fin del juego!",
            HorizontalAlignment.Center,
            textWidth,
            48,
            Colors.White
        );

        DrawString(
            font,
            new Vector2(margin, viewportSize.Y * messageY + 70f),
            "Toca en cualquier lugar para reiniciar.",
            HorizontalAlignment.Center,
            textWidth,
            28,
            new Color(0.9f, 0.9f, 0.92f)
        );
    }
}