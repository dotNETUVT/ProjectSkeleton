using System;
using System.Collections.Generic;
using System.Drawing;

namespace TheAdventure;

public class SettingsMenu
{
    private bool _isActive = false;
    private int _windowWidth, _windowHeight;
    
    private int _backgroundTextureId = -1;
    private int _bgUiTextureId = -1;
    private int _logsTextureId = -1;
    private int _languageTextureId = -1;
    private int _graphicsTextureId = -1;
    private int _gameSettingsTextureId = -1;
    private int _controlTextureId = -1;
    private int _audioTextureId = -1;
    private int _backTextureId = -1;
    private int _applyTextureId = -1;
    private int _exitTextureId = -1;
    
    private List<UIButton> _buttons = new List<UIButton>();
    private UIButton _backButton = null!;
    private UIButton _applyButton = null!;
    private UIButton _exitButton = null!;
    
    public bool IsActive => _isActive;
    public event Action OnBack = null!;
    public event Action OnApply = null!;
    public event Action OnExit = null!;
    
    public void LoadTextures(GameRenderer renderer)
    {
        _bgUiTextureId = renderer.LoadTexture("Content/UI/Bg_Ui.png", out _);
        _backgroundTextureId = renderer.LoadTexture("Content/UI/Settings_Frame.png", out _);
        _logsTextureId = renderer.LoadTexture("Content/UI/Logs.png", out _);
        _languageTextureId = renderer.LoadTexture("Content/UI/Language.png", out _);
        _graphicsTextureId = renderer.LoadTexture("Content/UI/Graphics_settings.png", out _);
        _gameSettingsTextureId = renderer.LoadTexture("Content/UI/Game_Settings.png", out _);
        _controlTextureId = renderer.LoadTexture("Content/UI/Control_Button.png", out _);
        _audioTextureId = renderer.LoadTexture("Content/UI/Audio_Button.png", out _);
        _backTextureId = renderer.LoadTexture("Content/UI/Back_button.png", out _);
        _applyTextureId = renderer.LoadTexture("Content/UI/Apply_button.png", out _);
        _exitTextureId = renderer.LoadTexture("Content/UI/button_exit.png", out _);
    }
    
    public void Show(int windowWidth, int windowHeight)
    {
        _isActive = true;
        _windowWidth = windowWidth;
        _windowHeight = windowHeight;
        UpdateLayout();
    }
    
    public void Hide() => _isActive = false;
    
    private void UpdateLayout()
    {
        _buttons.Clear();
        float scaleX = _windowWidth / 800f;
        float scaleY = _windowHeight / 800f;
        int buttonWidth = (int)(160 * scaleX);
        int buttonHeight = (int)(60 * scaleY);
        int spacing = (int)(20 * scaleX);
        int startX = (_windowWidth - (buttonWidth * 3 + spacing * 2)) / 2;
        int row1Y = (int)(200 * scaleY);
        int row2Y = row1Y + buttonHeight + spacing;
        
        _buttons.Add(new UIButton("logs", _logsTextureId, startX, row1Y, buttonWidth, buttonHeight, () => {}));
        _buttons.Add(new UIButton("language", _languageTextureId, startX + buttonWidth + spacing, row1Y, buttonWidth, buttonHeight, () => {}));
        _buttons.Add(new UIButton("graphics", _graphicsTextureId, startX + (buttonWidth + spacing) * 2, row1Y, buttonWidth, buttonHeight, () => {}));
        _buttons.Add(new UIButton("gameSettings", _gameSettingsTextureId, startX, row2Y, buttonWidth, buttonHeight, () => {}));
        _buttons.Add(new UIButton("control", _controlTextureId, startX + buttonWidth + spacing, row2Y, buttonWidth, buttonHeight, () => {}));
        _buttons.Add(new UIButton("audio", _audioTextureId, startX + (buttonWidth + spacing) * 2, row2Y, buttonWidth, buttonHeight, () => {}));
        
        int bottomY = _windowHeight - (int)(80 * scaleY);
        int thirdRowButtonWidth = (int)(120 * scaleX);
        int thirdRowButtonHeight = (int)(50 * scaleY);
        int margin = (int)(40 * scaleX);
        
        int leftX = margin;
        int centerX = (_windowWidth - thirdRowButtonWidth) / 2;
        int rightX = _windowWidth - thirdRowButtonWidth - margin;
        
        _backButton = new UIButton("back", _backTextureId, leftX, bottomY, thirdRowButtonWidth, thirdRowButtonHeight, () => { OnBack?.Invoke(); });
        _applyButton = new UIButton("apply", _applyTextureId, rightX, bottomY, thirdRowButtonWidth, thirdRowButtonHeight, () => { OnApply?.Invoke(); });
        
        int exitY = bottomY - (int)(40 * scaleY);
        _exitButton = new UIButton("exit", _exitTextureId, centerX, exitY, thirdRowButtonWidth, thirdRowButtonHeight, () => { OnExit?.Invoke(); });
        
        _buttons.Add(_backButton);
        _buttons.Add(_exitButton);
        _buttons.Add(_applyButton);
    }
    
    public void Update(InputLogic input)
    {
        if (!_isActive) return;
        foreach (var btn in _buttons)
            btn.Update(input.MouseX, input.MouseY, input.IsMouseDown, input.WasMouseDown);
    }
    
    public void Draw(GameRenderer renderer)
    {
        if (!_isActive) return;
        
        if (_bgUiTextureId != -1)
            renderer.DrawTexture(_bgUiTextureId, 0, 0, _windowWidth, _windowHeight);
        else
            renderer.DrawFilledRect(0, 0, _windowWidth, _windowHeight, 0, 0, 0, 255);
        
        if (_backgroundTextureId != -1)
            renderer.DrawTexture(_backgroundTextureId, 0, 0, _windowWidth, _windowHeight);
        
        foreach (var btn in _buttons)
            btn.Draw(renderer);
    }
}