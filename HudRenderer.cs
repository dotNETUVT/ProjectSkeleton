using TheAdventure.Models;

namespace TheAdventure;

public sealed class HudRenderer
{
    private const int DigitZeroColumn = 0;
    private const int PearlColumn = 10;
    private const int HeartColumn = 11;
    private const int TrophyColumn = 12;

    private readonly SpriteSheet _hudSpriteSheet;

    public HudRenderer(SpriteSheet hudSpriteSheet)
    {
        _hudSpriteSheet = hudSpriteSheet;
    }

    //AI- generated
    public void Render(GameRenderer renderer, GameState gameState)
    {
        const int margin = 16;
        const int iconSize = 32;
        const int digitWidth = 22;
        const int digitHeight = 32;
        const int gap = 6;

        _hudSpriteSheet.RenderFrameOnScreen(renderer, 0, PearlColumn, margin, margin, iconSize, iconSize);
        RenderNumber(renderer, gameState.Score, margin + iconSize + gap, margin, digitWidth, digitHeight);

        RenderLives(renderer, gameState.Lives, renderer.ViewportWidth / 2 - 40, margin, iconSize, gap);

        var highScoreText = gameState.HighScore.ToString();
        var highScoreWidth = iconSize + gap + highScoreText.Length * digitWidth;
        var highScoreX = renderer.ViewportWidth - margin - highScoreWidth;

        _hudSpriteSheet.RenderFrameOnScreen(renderer, 0, TrophyColumn, highScoreX, margin, iconSize, iconSize);
        RenderNumber(renderer, gameState.HighScore, highScoreX + iconSize + gap, margin, digitWidth, digitHeight);
    }
    // end AI-generated
    private void RenderLives(
        GameRenderer renderer,
        int lives,
        int x,
        int y,
        int iconSize,
        int gap)
    {
        for (var index = 0; index < lives; index++)
        {
            _hudSpriteSheet.RenderFrameOnScreen(
                renderer,
                0,
                HeartColumn,
                x + index * (iconSize + gap),
                y,
                iconSize,
                iconSize
            );
        }
    }

    private void RenderNumber(
        GameRenderer renderer,
        int number,
        int x,
        int y,
        int digitWidth,
        int digitHeight)
    {
        var text = number.ToString();

        for (var index = 0; index < text.Length; index++)
        {
            var digit = text[index] - '0';

            _hudSpriteSheet.RenderFrameOnScreen(
                renderer,
                0,
                DigitZeroColumn + digit,
                x + index * digitWidth,
                y,
                digitWidth,
                digitHeight
            );
        }
    }
}