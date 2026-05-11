using Silk.NET.SDL;
using System.IO;
using System.Collections.Generic;

namespace TheAdventure;

public enum GameState
{
    MainMenu,
    Playing,
    Settings,
    Exiting
}

public class MenuSystem
{
    private GameState _currentState = GameState.MainMenu;
    private int _selectedOption = 0;
    private bool _useKeyboard = true;
    private float _menuAnimation = 0f;
    
    private int _logoTextureId = -1;
    private int _menuBackgroundId = -1;
    
    private List<UIButton> _mainMenuButtons = new List<UIButton>();
    private SettingsMenu _settingsMenu = null!;
    
    private bool _texturesLoaded = false;
    private int _windowWidth = 800, _windowHeight = 800;
    
    public GameState CurrentState => _currentState;
    
    public void LoadTextures(GameRenderer renderer)
    {
        try
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string uiPath = Path.Combine(basePath, "Content", "UI");
            if (!Directory.Exists(uiPath))
            {
                return;
            }
            
            string logoPath = Path.Combine(uiPath, "menu_buttons_bg.png");
            if (File.Exists(logoPath))
                _logoTextureId = renderer.LoadTexture(logoPath, out _);
            
            string bgPath = Path.Combine(uiPath, "menu_bg.png");
            if (File.Exists(bgPath))
                _menuBackgroundId = renderer.LoadTexture(bgPath, out _);
            
            string startPath = Path.Combine(uiPath, "button_start.png");
            string settingsPath = Path.Combine(uiPath, "button_settings.png");
            string exitPath = Path.Combine(uiPath, "button_exit.png");
            string backPath = Path.Combine(uiPath, "Back_button.png");
            
            int startId = -1, settingsId = -1, exitId = -1, backId = -1;
            if (File.Exists(startPath)) startId = renderer.LoadTexture(startPath, out _);
            if (File.Exists(settingsPath)) settingsId = renderer.LoadTexture(settingsPath, out _);
            if (File.Exists(exitPath)) exitId = renderer.LoadTexture(exitPath, out _);
            if (File.Exists(backPath)) backId = renderer.LoadTexture(backPath, out _);
            
            _mainMenuButtons.Clear();
            _mainMenuButtons.Add(new UIButton("start", startId, 0, 0, 0, 0, () => _currentState = GameState.Playing));
            _mainMenuButtons.Add(new UIButton("settings", settingsId, 0, 0, 0, 0, () => { _currentState = GameState.Settings; _selectedOption = 0; _useKeyboard = true; }));
            _mainMenuButtons.Add(new UIButton("exit", exitId, 0, 0, 0, 0, () => _currentState = GameState.Exiting));
            
            _settingsMenu = new SettingsMenu();
            _settingsMenu.LoadTextures(renderer);
            _settingsMenu.OnBack += () => _currentState = GameState.MainMenu;
            _settingsMenu.OnApply += () => _currentState = GameState.MainMenu;
            _settingsMenu.OnExit += () => _currentState = GameState.MainMenu;
            
            _texturesLoaded = true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Eroare texturi: {ex.Message}");
            _texturesLoaded = false;
        }
    }
    
    private void UpdateLayout(int windowWidth, int windowHeight)
    {
        _windowWidth = windowWidth;
        _windowHeight = windowHeight;
        
        float scaleX = windowWidth / 800f;
        float scaleY = windowHeight / 800f;
        
        int buttonWidth = (int)(250 * scaleX);
        int buttonHeight = (int)(60 * scaleY);
        int buttonX = (windowWidth - buttonWidth) / 2;
        int startY = (int)(350 * scaleY);
        int spacing = (int)(80 * scaleY);
        
        for (int i = 0; i < _mainMenuButtons.Count; i++)
        {
            var btn = _mainMenuButtons[i];
            btn.Width = buttonWidth;
            btn.Height = buttonHeight;
            btn.X = buttonX;
            btn.Y = startY + i * spacing;
        }
        
        _settingsMenu?.Show(windowWidth, windowHeight);
    }
    
    public void Update(float dt, InputLogic input)
    {
        _menuAnimation += dt * 2f;
        
        UpdateLayout(_windowWidth, _windowHeight);
        
        if (_currentState == GameState.MainMenu)
        {
            bool anyHover = false;
            foreach (var btn in _mainMenuButtons)
                if (btn.IsHovered) anyHover = true;
            
            if (anyHover)
                _useKeyboard = false;
            else if (input.MoveUp || input.MoveDown)
                _useKeyboard = true;
            
            foreach (var btn in _mainMenuButtons)
            {
                btn.Update(input.MouseX, input.MouseY, input.IsMouseDown, input.WasMouseDown);
            }
            
            if (_useKeyboard)
            {
                if (input.MoveUp)
                {
                    _selectedOption--;
                    if (_selectedOption < 0) _selectedOption = _mainMenuButtons.Count - 1;
                    System.Threading.Thread.Sleep(100);
                }
                if (input.MoveDown)
                {
                    _selectedOption = (_selectedOption + 1) % _mainMenuButtons.Count;
                    System.Threading.Thread.Sleep(100);
                }
                if (input.Shoot)
                {
                    if (_selectedOption >= 0 && _selectedOption < _mainMenuButtons.Count)
                    {
                        var btn = _mainMenuButtons[_selectedOption];
                        var field = typeof(UIButton).GetField("_onClick", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                        var action = field?.GetValue(btn) as System.Action;
                        action?.Invoke();
                    }
                    System.Threading.Thread.Sleep(200);
                }
            }
            else
            {
                for (int i = 0; i < _mainMenuButtons.Count; i++)
                {
                    if (_mainMenuButtons[i].IsHovered)
                    {
                        _selectedOption = i;
                        break;
                    }
                }
            }
        }
        else if (_currentState == GameState.Settings)
        {
            _settingsMenu?.Update(input);
        }
    }
    
    public void Draw(GameRenderer renderer, GameLogic gameLogic, InputLogic input, int windowWidth, int windowHeight)
    {
        UpdateLayout(windowWidth, windowHeight);
        
        if (_currentState == GameState.MainMenu)
            DrawMainMenu(renderer);
        else if (_currentState == GameState.Settings)
            _settingsMenu?.Draw(renderer);
    }
    
    private void DrawMainMenu(GameRenderer renderer)
    {
        if (_texturesLoaded && _menuBackgroundId != -1)
            renderer.DrawTexture(_menuBackgroundId, 0, 0, _windowWidth, _windowHeight);
        else
            renderer.DrawFilledRect(0, 0, _windowWidth, _windowHeight, 20, 20, 40, 255);
        
        float scaleX = _windowWidth / 800f;
        float scaleY = _windowHeight / 800f;
        
        int logoWidth = (int)(1000 * scaleX);
        int logoHeight = (int)(800 * scaleY);
        int logoX = (_windowWidth - logoWidth) / 2;
        int logoY = (int)(30 * scaleY);
        if (_texturesLoaded && _logoTextureId != -1)
            renderer.DrawTexture(_logoTextureId, logoX, logoY, logoWidth, logoHeight);
        
        for (int i = 0; i < _mainMenuButtons.Count; i++)
        {
            var btn = _mainMenuButtons[i];
            btn.Draw(renderer, _useKeyboard && _selectedOption == i);
        }
    }
    
    public void ResetToPlaying()
    {
        _currentState = GameState.Playing;
    }
    
    public bool ShouldExit() => _currentState == GameState.Exiting;
}