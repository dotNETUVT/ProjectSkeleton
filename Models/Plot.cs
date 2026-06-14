using HarvestRush.Interfaces;
using HarvestRush.Rendering;

namespace HarvestRush.Models;

public sealed class Plot : IRenderable
{
    private static readonly Rgba SoilColor = new(94, 63, 38);
    private static readonly Rgba SoilBorder = new(60, 40, 24);
    private static readonly Rgba MatureRing = new(126, 231, 135);

    public Plot(int row, int col, int x, int y, int size)
    {
        Row = row;
        Col = col;
        X = x;
        Y = y;
        Size = size;
    }

    public int Row { get; }

    public int Col { get; }

    public int X { get; }

    public int Y { get; }

    public int Size { get; }

    public Plant? Plant { get; private set; }

    public bool IsEmpty => Plant == null;

    public void PlaceSeed(Plant plant)
    {
        Plant = plant;
    }

    public void Clear()
    {
        Plant = null;
    }

    public bool Contains(float px, float py)
    {
        return px >= X && px < X + Size && py >= Y && py < Y + Size;
    }

    public void Render(IRenderer renderer)
    {
        if (!renderer.TryDrawSprite("dirt", X, Y, Size, Size))
        {
            renderer.FillRect(X, Y, Size, Size, SoilColor);
        }

        renderer.DrawRect(X, Y, Size, Size, SoilBorder, 1);

        Plant? plant = Plant;
        if (plant != null)
        {
            DrawPlant(renderer, plant);
        }
    }

    private void DrawPlant(IRenderer renderer, Plant plant)
    {
        double scale;
        if (plant.State == PlantState.Seed)
        {
            scale = 0.2;
        }
        else
        {
            scale = Math.Max(0.35, plant.GrowthFraction);
        }

        int size = (int)(Size * 0.72 * scale);
        int cx = X + (Size - size) / 2;
        int cy = Y + (Size - size) / 2;

        byte alpha;
        if (plant.State == PlantState.Wilted)
        {
            alpha = 130;
        }
        else
        {
            alpha = 255;
        }

        string sprite;
        if (plant.Type == PlantType.Carrot)
        {
            sprite = "carrot";
        }
        else if (plant.Type == PlantType.Tomato)
        {
            sprite = "tomato";
        }
        else
        {
            sprite = "pumpkin";
        }

        if (!renderer.TryDrawSprite(sprite, cx, cy, size, size, alpha))
        {
            renderer.FillRect(cx, cy, size, size, FallbackColor(plant));
        }

        if (plant.State == PlantState.Mature)
        {
            renderer.DrawRect(X + 2, Y + 2, Size - 4, Size - 4, MatureRing, 2);
        }
    }

    private static Rgba FallbackColor(Plant plant)
    {
        if (plant.State == PlantState.Wilted)
        {
            return new Rgba(128, 128, 128);
        }

        if (plant.Type == PlantType.Carrot)
        {
            return new Rgba(255, 166, 87);
        }

        if (plant.Type == PlantType.Tomato)
        {
            return new Rgba(255, 123, 114);
        }

        return new Rgba(210, 168, 255);
    }
}
