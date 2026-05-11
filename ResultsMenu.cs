using System;
using System.Collections.Generic;
using System.Drawing;
using TheAdventure;

namespace TheAdventure;

public class ResultsMenu
{
    private bool _isActive = false;
    private int _windowWidth, _windowHeight;
    private int _backgroundTextureId = -1;
    private int _playTextureId = -1;
    private int _exitTextureId = -1;
    private UIButton _playButton = null!;
    private UIButton _exitButton = null!;
    private GameStats _stats = null!;
    
    private UIText _levelText = null!;
    private UIText _wavesText = null!;
    private UIText _enemiesText = null!;
    private UIText _damageText = null!;
    private UIText _xpText = null!;
    private UIText _timeText = null!;
    private UIText _scoreText = null!;
    private UIText _rankText = null!;
    private UIText _bestScoreText = null!;
    private UIText _newBestText = null!;
    
    public bool IsActive => _isActive;
    public event Action OnPlayAgain = null!;
    public event Action OnExit = null!;
    
    public void LoadTextures(GameRenderer renderer)
    {
        _backgroundTextureId = renderer.LoadTexture("Content/UI/Results_Frame.png", out _);
        _playTextureId = renderer.LoadTexture("Content/UI/button_start.png", out _);
        _exitTextureId = renderer.LoadTexture("Content/UI/button_exit.png", out _);
    }
    
    public void Show(GameStats stats, int windowWidth, int windowHeight)
    {
        _stats = stats;
        _windowWidth = windowWidth;
        _windowHeight = windowHeight;
        _isActive = true;
        UpdateLayout();
        CreateTexts();
    }
    
    public void Hide() => _isActive = false;
    
    public void SetWindowSize(int width, int height)
    {
        if (!_isActive) return;
        _windowWidth = width;
        _windowHeight = height;
        UpdateLayout();
        CreateTexts();
    }
    // AI-generated
    private void CreateTexts()
    {
        float scaleX = _windowWidth / 800f;
        float scaleY = _windowHeight / 800f;
        
        int fontSize = (int)(32 * Math.Min(scaleX, scaleY));
        if (fontSize < 16) fontSize = 16;
        if (fontSize > 80) fontSize = 80;
        
        int rankFontSize = (int)(48 * Math.Min(scaleX, scaleY));
        if (rankFontSize < 24) rankFontSize = 24;
    
        int levelOffsetX = -50;  
        int levelOffsetY = 95; 
        int levelX = _windowWidth / 2 - (int)(180 * scaleX) + (int)(levelOffsetX * scaleX);
        int levelY = (int)(150 * scaleY) + (int)(levelOffsetY * scaleY);
        _levelText = new UIText(_stats.LevelAtDeath.ToString(), levelX, levelY, fontSize, Color.Yellow);
        
        int wavesOffsetX = 190; 
        int wavesOffsetY = 95;
        int wavesX = _windowWidth / 2 - (int)(180 * scaleX) + (int)(wavesOffsetX * scaleX);
        int wavesY = (int)(150 * scaleY) + (int)(wavesOffsetY * scaleY);
        _wavesText = new UIText(_stats.WavesCompleted.ToString(), wavesX, wavesY, fontSize, Color.Yellow);
        
        int enemiesOffsetX = -70;
        int enemiesOffsetY = 235;
        int enemiesX = _windowWidth / 2 - (int)(180 * scaleX) + (int)(enemiesOffsetX * scaleX);
        int enemiesY = (int)(150 * scaleY) + (int)(enemiesOffsetY * scaleY);
        _enemiesText = new UIText(_stats.EnemiesDefeated.ToString(), enemiesX, enemiesY, fontSize, Color.Yellow);
        
        int damageOffsetX = 150;
        int damageOffsetY = 235;
        int damageX = _windowWidth / 2 - (int)(180 * scaleX) + (int)(damageOffsetX * scaleX);
        int damageY = (int)(150 * scaleY) + (int)(damageOffsetY * scaleY);
        _damageText = new UIText(_stats.TotalDamageDealt.ToString(), damageX, damageY, fontSize, Color.Yellow);
        
        int xpOffsetX = -62;
        int xpOffsetY = 385;
        int xpX = _windowWidth / 2 - (int)(180 * scaleX) + (int)(xpOffsetX * scaleX);
        int xpY = (int)(150 * scaleY) + (int)(xpOffsetY * scaleY);
        _xpText = new UIText(_stats.TotalXPCollected.ToString(), xpX, xpY, fontSize, Color.Yellow);
        
        int timeOffsetX = 380;
        int timeOffsetY = 235;
        int timeX = _windowWidth / 2 - (int)(180 * scaleX) + (int)(timeOffsetX * scaleX);
        int timeY = (int)(150 * scaleY) + (int)(timeOffsetY * scaleY);
        _timeText = new UIText(((int)_stats.TimeElapsedSeconds).ToString(), timeX, timeY, fontSize, Color.Yellow);
        
        int scoreOffsetX = 350;
        int scoreOffsetY = 385;
        int scoreX = _windowWidth / 2 - (int)(180 * scaleX) + (int)(scoreOffsetX * scaleX);
        int scoreY = (int)(150 * scaleY) + (int)(scoreOffsetY * scaleY);
        _scoreText = new UIText(_stats.FinalScore.ToString(), scoreX, scoreY, fontSize, Color.Yellow);
        
        int rankOffsetX = 490;
        int rankOffsetY = -47;
        int rankX = _windowWidth / 2 - (int)(180 * scaleX) + (int)(rankOffsetX * scaleX);
        int rankY = (int)(150 * scaleY) + (int)(rankOffsetY * scaleY);
        _rankText = new UIText(_stats.Rank, rankX, rankY, rankFontSize, Color.Yellow);

        int bestScoreOffsetX = 280;
        int bestScoreOffsetY = 95;
        int bestScoreX = _windowWidth / 2 - (int)(180 * scaleX) + (int)(bestScoreOffsetX * scaleX);
        int bestScoreY = (int)(150 * scaleY) + (int)(bestScoreOffsetY * scaleY);
        _bestScoreText = new UIText($"Best Score: {_stats.HighScore}", bestScoreX, bestScoreY, fontSize, Color.Cyan);

        if (_stats.IsNewHighScore)
        {
            int newBestOffsetX = 280;
            int newBestOffsetY = 65;
            int newBestX = _windowWidth / 2 - (int)(180 * scaleX) + (int)(newBestOffsetX * scaleX);
            int newBestY = (int)(150 * scaleY) + (int)(newBestOffsetY * scaleY);
            _newBestText = new UIText("NEW BEST SCORE!", newBestX, newBestY, fontSize + 10, Color.Gold);
        }
        else
        {
            _newBestText = null!;
        }
    }// end AI-generated
    
    private void UpdateLayout()
    {
        float scaleX = _windowWidth / 800f;
        float scaleY = _windowHeight / 800f;
        int buttonWidth = (int)(200 * scaleX);
        int buttonHeight = (int)(60 * scaleY);
        int margin = (int)(40 * scaleX);
        int bottomY = _windowHeight - buttonHeight - (int)(40 * scaleY);  
        
        if (buttonWidth < 1) buttonWidth = 1;
        if (buttonHeight < 1) buttonHeight = 1;
        if (bottomY < 0) bottomY = 0;
        
        int playX = _windowWidth - buttonWidth - margin;
        if (playX < 0) playX = 0;
        int exitX = margin;
        if (exitX < 0) exitX = 0;
        
        if (_playButton == null)
            _playButton = new UIButton("play", _playTextureId, playX, bottomY, buttonWidth, buttonHeight, () => OnPlayAgain?.Invoke());
        else
        {
            _playButton.X = playX;
            _playButton.Y = bottomY;
            _playButton.Width = buttonWidth;
            _playButton.Height = buttonHeight;
        }
        
        if (_exitButton == null)
            _exitButton = new UIButton("exit", _exitTextureId, exitX, bottomY, buttonWidth, buttonHeight, () => OnExit?.Invoke());
        else
        {
            _exitButton.X = exitX;
            _exitButton.Y = bottomY;
            _exitButton.Width = buttonWidth;
            _exitButton.Height = buttonHeight;
        }
    }
    
    public void Update(InputLogic input)
    {
        if (!_isActive) return;
        _playButton?.Update(input.MouseX, input.MouseY, input.IsMouseDown, input.WasMouseDown);
        _exitButton?.Update(input.MouseX, input.MouseY, input.IsMouseDown, input.WasMouseDown);
    }
    
    public void Draw(GameRenderer renderer)
    {
        if (!_isActive) return;
        
        renderer.DrawFilledRect(0, 0, _windowWidth, _windowHeight, 0, 0, 0, 200);
        if (_backgroundTextureId != -1)
            renderer.DrawTexture(_backgroundTextureId, 0, 0, _windowWidth, _windowHeight);
        
        DrawText(renderer, _levelText);
        DrawText(renderer, _wavesText);
        DrawText(renderer, _enemiesText);
        DrawText(renderer, _damageText);
        DrawText(renderer, _xpText);
        DrawText(renderer, _timeText);
        DrawText(renderer, _scoreText);
        DrawText(renderer, _rankText);
        DrawText(renderer, _bestScoreText);
        if (_newBestText != null)
            DrawText(renderer, _newBestText);
        
        _playButton?.Draw(renderer);
        _exitButton?.Draw(renderer);
    }
    
    private void DrawText(GameRenderer renderer, UIText text)
    {
        if (text == null || !text.IsVisible) return;
        int texId = text.GetOrCreateTexture(renderer);
        if (texId != -1 && renderer.TryGetTextureSize(texId, out int w, out int h))
            renderer.DrawTexture(texId, text.X, text.Y, w, h);
    }
}