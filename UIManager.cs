using Silk.NET.Maths;
using Silk.NET.SDL;

namespace NutriQuest;

public unsafe class UIManager
{
    // AI-generated
    public void DrawText(Renderer* r, Sdl sdl, string text, int startX, int startY, int pixelSize = 5)
    {
        sdl.SetRenderDrawColor(r, 255, 255, 255, 255); 
        int letterSpacing = pixelSize * 4;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c == ' ') continue; 

            if (!AssetManager.LetterFont.ContainsKey(c)) continue;
            string[] map = AssetManager.LetterFont[c];

            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    if (map[row][col] == '1')
                    {
                        Rectangle<int> rect = new Rectangle<int>(startX + (i * letterSpacing) + (col * pixelSize), startY + (row * pixelSize), pixelSize, pixelSize);
                        sdl.RenderFillRect(r, ref rect);
                    }
                }
            }
        }
    }
    
    public void DrawScore(Renderer* r, Sdl sdl, int score, int startX, int startY)
    {
        sdl.SetRenderDrawColor(r, 255, 255, 255, 255); 
        string scoreStr = score.ToString();
        int pixelSize = 5; 
        int letterSpacing = 20; 

        for (int i = 0; i < scoreStr.Length; i++)
        {
            int digitIndex = scoreStr[i] - '0';
            string[] digitMap = AssetManager.PixelFont[digitIndex];

            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    if (digitMap[row][col] == '1')
                    {
                        Rectangle<int> rect = new Rectangle<int>(startX + (i * letterSpacing) + (col * pixelSize), startY + (row * pixelSize), pixelSize, pixelSize);
                        sdl.RenderFillRect(r, ref rect);
                    }
                }
            }
        }
    }

    public void DrawMainMenu(Renderer* r, Sdl sdl)
    {
        sdl.SetRenderDrawColor(r, 20, 20, 50, 255); 
        sdl.RenderClear(r);

        // Play Button
        Rectangle<int> playBtn = new Rectangle<int>(300, 350, 200, 100);
        sdl.SetRenderDrawColor(r, 0, 150, 0, 255); 
        sdl.RenderFillRect(r, ref playBtn);
        sdl.SetRenderDrawColor(r, 255, 255, 255, 255); 
        sdl.RenderDrawRect(r, ref playBtn);
        DrawText(r, sdl, "PLAY", 360, 390);

        // Sliders
        DrawText(r, sdl, "BGM", 200, 505, 4); 
        sdl.SetRenderDrawColor(r, 80, 80, 80, 255); 
        Rectangle<int> bgmBg = new Rectangle<int>(300, 500, 200, 20);
        sdl.RenderFillRect(r, ref bgmBg);

        sdl.SetRenderDrawColor(r, 0, 200, 255, 255); 
        Rectangle<int> bgmFill = new Rectangle<int>(300, 500, (int)(200 * AudioManager.BgmVolume), 20);
        sdl.RenderFillRect(r, ref bgmFill);

        DrawText(r, sdl, "SFX", 200, 555, 4); 
        sdl.SetRenderDrawColor(r, 80, 80, 80, 255); 
        Rectangle<int> sfxBg = new Rectangle<int>(300, 550, 200, 20);
        sdl.RenderFillRect(r, ref sfxBg);

        sdl.SetRenderDrawColor(r, 255, 100, 0, 255); 
        Rectangle<int> sfxFill = new Rectangle<int>(300, 550, (int)(200 * AudioManager.SfxVolume), 20);
        sdl.RenderFillRect(r, ref sfxFill);
    }
    // end AI-generated
    public void DrawEndScreens(Renderer* r, Sdl sdl, GameState state, int score)
    {
        if (state == GameState.GameOver)
            sdl.SetRenderDrawColor(r, 100, 0, 0, 255); 
        else
            sdl.SetRenderDrawColor(r, 0, 100, 0, 255); 
            
        sdl.RenderClear(r);

        Rectangle<int> playAgainBtn = new Rectangle<int>(200, 400, 150, 100);
        sdl.SetRenderDrawColor(r, 150, 150, 0, 255);
        sdl.RenderFillRect(r, ref playAgainBtn);
        sdl.SetRenderDrawColor(r, 255, 255, 255, 255);
        sdl.RenderDrawRect(r, ref playAgainBtn);
        DrawText(r, sdl, "PLAY AGAIN", 215, 440, 3);

        Rectangle<int> menuBtn = new Rectangle<int>(450, 400, 150, 100);
        sdl.SetRenderDrawColor(r, 0, 0, 150, 255);
        sdl.RenderFillRect(r, ref menuBtn);
        sdl.SetRenderDrawColor(r, 255, 255, 255, 255); 
        sdl.RenderDrawRect(r, ref menuBtn);
        DrawText(r, sdl, "MENU", 500, 440, 4);
        DrawScore(r, sdl, score, 380, 200); 
    }
    public void DrawBossHp(Renderer* r, Sdl sdl, Boss boss)
    {
        int hpBarWidth = 400;
        int hpBarHeight = 30;
        int hpStartX = (GameSettings.ScreenWidth / 2) - (hpBarWidth / 2);
        int hpStartY = 30;

        sdl.SetRenderDrawColor(r, 100, 0, 0, 255);
        Rectangle<int> bossHpBg = new Rectangle<int>(hpStartX, hpStartY, hpBarWidth, hpBarHeight);
        sdl.RenderFillRect(r, ref bossHpBg);

        float hpPercent = (float)boss.CurrentHp / boss.MaxHp;
        int currentHpWidth = (int)(hpBarWidth * hpPercent);
        sdl.SetRenderDrawColor(r, 255, 50, 50, 255);
        Rectangle<int> bossHpFill = new Rectangle<int>(hpStartX, hpStartY, currentHpWidth, hpBarHeight);
        sdl.RenderFillRect(r, ref bossHpFill);
    }

    // AI-generated
    public void DrawRoomProgressBar(Renderer* r, Sdl sdl, int score, int currentRoom)
    {
        sdl.SetRenderDrawColor(r, 80, 80, 80, 255);
        Rectangle<int> barBg = new Rectangle<int>(580, 20, 200, 20);
        sdl.RenderFillRect(r, ref barBg);

        sdl.SetRenderDrawColor(r, 255, 215, 0, 255);
        
        int currentRoomProgress = score % 500;
        if (score >= currentRoom * 500) currentRoomProgress = 500;
        
        int fillWidth = (int)((currentRoomProgress / 500f) * 200);
        Rectangle<int> barFill = new Rectangle<int>(580, 20, fillWidth, 20);
        sdl.RenderFillRect(r, ref barFill);
    }
    // end AI-generated
}