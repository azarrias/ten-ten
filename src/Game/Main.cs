using System;
using Godot;

namespace TenTen.Game;

public partial class Main : Node2D
{
    private const int GridSize = 10;

    private Vector2 viewportSize;
    private Vector2 boardOrigin;
    private float boardSize;
    private float cellSize;

    public override void _Ready()
    {
        GetViewport().SizeChanged += OnViewportSizeChanged;
        UpdateLayout();
    }

    public override void _ExitTree()
    {
        GetViewport().SizeChanged -= OnViewportSizeChanged;
    }

    public override void _Draw()
    {
        DrawRect(new Rect2(Vector2.Zero, viewportSize), new Color(0.11f, 0.12f, 0.15f));
        DrawRect(new Rect2(boardOrigin, new Vector2(boardSize, boardSize)), new Color(0.16f, 0.18f, 0.22f));

        var gridColor = new Color(0.25f, 0.28f, 0.34f);
        for (var i = 0; i <= GridSize; i++)
        {
            var offset = i * cellSize;
            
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
    }

    private void OnViewportSizeChanged()
    {
        UpdateLayout();
    }

    private void UpdateLayout()
    {
        viewportSize = GetViewportRect().Size;

        const float margin = 24f;
        const float hudHeight = 120f;
        const float trayHeight = 240f;

        var maxBoardW = MathF.Max(0f, viewportSize.X - margin * 2f);
        var maxBoardH = MathF.Max(0f, viewportSize.Y - hudHeight - trayHeight - margin * 3f);
        boardSize = MathF.Min(maxBoardW, maxBoardH);
        cellSize = boardSize / GridSize;

        boardOrigin = new Vector2(
            (viewportSize.X - boardSize) * 0.5f,
            hudHeight + (viewportSize.Y - hudHeight - trayHeight - boardSize) * 0.5f
        );

        QueueRedraw();
    }
}
