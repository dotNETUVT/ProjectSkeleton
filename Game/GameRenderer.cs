using HarvestRush.Models;
using HarvestRush.Rendering;

namespace HarvestRush.Game;

public sealed class GameRenderer
{
    private static readonly Rgba Grass = new(40, 104, 58);
    private static readonly Rgba PanelBg = new(22, 27, 34);
    private static readonly Rgba PanelBorder = new(48, 54, 61);
    private static readonly Rgba TextMain = new(230, 237, 243);
    private static readonly Rgba TextDim = new(139, 148, 158);
    private static readonly Rgba AccentGreen = new(126, 231, 135);
    private static readonly Rgba AccentOrange = new(255, 166, 87);
    private static readonly Rgba AccentRed = new(255, 123, 114);
    private static readonly Rgba SlotIdle = new(33, 38, 45);
    private static readonly Rgba Shade = new(0, 0, 0, 170);

    private static readonly string[] ToolIcons = { "seeds", "water", "sickle" };

    public void Render(IRenderer renderer, GameState game)
    {
        DrawBackground(renderer);

        switch (game.Phase)
        {
            case GamePhase.Start:
                DrawStartScreen(renderer, game);
                break;

            case GamePhase.Playing:
                DrawGarden(renderer, game);
                game.Player.Render(renderer);
                DrawHud(renderer, game);
                DrawInventory(renderer, game);
                break;

            case GamePhase.GameOver:
                DrawGarden(renderer, game);
                DrawHud(renderer, game);
                DrawInventory(renderer, game);
                DrawGameOverScreen(renderer, game);
                break;
        }
    }

    private static void DrawBackground(IRenderer renderer)
    {
        bool tiled = true;
        for (int y = 0; y < Layout.Height; y += 80)
        {
            for (int x = 0; x < Layout.Width; x += 80)
            {
                tiled &= renderer.TryDrawSprite("grass", x, y, 80, 80);
            }
        }

        if (!tiled)
        {
            renderer.FillRect(0, 0, Layout.Width, Layout.Height, Grass);
        }
    }

    private static void DrawGarden(IRenderer renderer, GameState game)
    {
        foreach (Plot plot in game.Grid)
        {
            plot.Render(renderer);
        }

        if (game.Phase == GamePhase.Playing)
        {
            Plot? active = game.PlotUnderPlayer();
            if (active != null)
            {
                Rgba highlight;
                if (game.SelectedTool.CanUse(active))
                {
                    highlight = AccentGreen;
                }
                else
                {
                    highlight = TextDim;
                }

                renderer.DrawRect(active.X, active.Y, active.Size, active.Size, highlight, 3);
            }
        }
    }

    private static void DrawHud(IRenderer renderer, GameState game)
    {
        renderer.FillRect(0, 0, Layout.Width, Layout.HudHeight, PanelBg);
        renderer.FillRect(0, Layout.HudHeight, Layout.Width, 2, PanelBorder);

        const int textY = 18;
        const int px = 4;

        renderer.DrawText("SCORE " + game.Score, 18, textY, px, AccentOrange);

        string time = FormatTime(game.TimeRemaining);
        renderer.DrawText("TIME " + time, 330, textY, px, AccentRed);

        string hi = "HIGH " + game.HighScore;
        renderer.DrawText(hi, Layout.Width - 18 - renderer.MeasureText(hi, px), textY, px, TextDim);
    }

    private static void DrawInventory(IRenderer renderer, GameState game)
    {
        int top = Layout.PlayBottom;
        renderer.FillRect(0, top, Layout.Width, Layout.InventoryHeight, PanelBg);
        renderer.FillRect(0, top, Layout.Width, 2, PanelBorder);

        const int slotW = 150;
        const int slotH = 60;
        const int gap = 20;
        int totalW = game.Tools.Count * slotW + (game.Tools.Count - 1) * gap;
        int startX = (Layout.Width - totalW) / 2;
        int slotY = top + (Layout.InventoryHeight - slotH) / 2;

        for (int i = 0; i < game.Tools.Count; i++)
        {
            int slotX = startX + i * (slotW + gap);
            bool selected = i == game.SelectedToolIndex;

            Rgba border;
            int thickness;
            if (selected)
            {
                border = AccentGreen;
                thickness = 3;
            }
            else
            {
                border = PanelBorder;
                thickness = 1;
            }

            renderer.FillRect(slotX, slotY, slotW, slotH, SlotIdle);
            renderer.DrawRect(slotX, slotY, slotW, slotH, border, thickness);

            int iconSize = 40;
            int iconX = slotX + 12;
            int iconY = slotY + (slotH - iconSize) / 2;
            if (!renderer.TryDrawSprite(ToolIcons[i], iconX, iconY, iconSize, iconSize))
            {
                renderer.FillRect(iconX, iconY, iconSize, iconSize, ToolColor(i));
            }

            Rgba label;
            if (selected)
            {
                label = TextMain;
            }
            else
            {
                label = TextDim;
            }

            renderer.DrawText((i + 1).ToString(), iconX + iconSize + 12, slotY + 8, 3, label);
            renderer.DrawText(game.Tools[i].Name, iconX + iconSize + 12, slotY + 30, 3, label);
        }
    }

    private static void DrawStartScreen(IRenderer renderer, GameState game)
    {
        renderer.FillRect(0, 0, Layout.Width, Layout.Height, Shade);

        DrawCentered(renderer, "HARVEST RUSH", 160, 9, AccentGreen);
        DrawCentered(renderer, "PLANT WATER HARVEST", 270, 4, TextDim);
        DrawCentered(renderer, "PRESS ENTER TO START", 390, 5, TextMain);
        DrawCentered(renderer, "HIGH SCORE " + game.HighScore, 480, 4, AccentOrange);
    }

    private static void DrawGameOverScreen(IRenderer renderer, GameState game)
    {
        renderer.FillRect(0, 0, Layout.Width, Layout.Height, Shade);

        DrawCentered(renderer, "TIME UP", 180, 9, AccentRed);
        DrawCentered(renderer, "SCORE " + game.Score, 300, 6, TextMain);

        if (game.NewHighScore)
        {
            DrawCentered(renderer, "NEW HIGH SCORE!", 380, 5, AccentGreen);
        }
        else
        {
            DrawCentered(renderer, "HIGH SCORE " + game.HighScore, 380, 4, AccentOrange);
        }

        DrawCentered(renderer, "PRESS ENTER TO PLAY AGAIN", 470, 4, TextDim);
    }

    private static void DrawCentered(IRenderer renderer, string text, int y, int px, Rgba color)
    {
        int x = (Layout.Width - renderer.MeasureText(text, px)) / 2;
        renderer.DrawText(text, x, y, px, color);
    }

    private static string FormatTime(TimeSpan time)
    {
        int total = (int)Math.Ceiling(time.TotalSeconds);
        int minutes = total / 60;
        int seconds = total % 60;
        return $"{minutes}:{seconds:00}";
    }

    private static Rgba ToolColor(int index)
    {
        if (index == 0)
        {
            return AccentOrange;
        }

        if (index == 1)
        {
            return new Rgba(121, 192, 255);
        }

        return AccentRed;
    }
}