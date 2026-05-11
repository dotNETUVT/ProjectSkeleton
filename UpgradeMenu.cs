using System;
using System.Collections.Generic;
using System.IO;
using System.Drawing;

namespace TheAdventure;

public class UpgradeMenu
{
    private List<Ability> _abilities = null!;
    private int _selectedIndex = 0;
    private bool _active = false;
    private int _windowWidth, _windowHeight;

    private int _frameTexId = -1;
    private int _bgUiTextureId = -1;
    
    private Dictionary<string, int> _iconTextures = new Dictionary<string, int>();
    
    private const float IconSizePercent = 0.80f; 

    private Dictionary<Ability, CachedText> _textCache = new();
    private int _pressedIndex = -1;

    private struct CachedText
    {
        public int TextureId;
        public int Width;
        public int Height;
    }

    public bool IsActive => _active;

    public void LoadTextures(GameRenderer renderer)
    {
        try
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string bgUiPath = Path.Combine(baseDir, "Content", "UI", "Bg_Ui.png");
            if (File.Exists(bgUiPath))
                _bgUiTextureId = renderer.LoadTexture(bgUiPath, out _);
            else
                Console.WriteLine($"Nu sa gsit: {bgUiPath}");
            
            string framePath = Path.Combine(baseDir, "Content", "Upgrades", "Upgrade_Frame.png");
            if (File.Exists(framePath))
            {
                _frameTexId = renderer.LoadTexture(framePath, out _);
            }
            else
            {
                Console.WriteLine($"Nu sa gasit: {framePath}");
            }
            string iconsFolder = Path.Combine(baseDir, "Content", "Upgrades", "Ability");
            if (Directory.Exists(iconsFolder))
            {
                foreach (string file in Directory.GetFiles(iconsFolder, "*.png"))
                {
                    string fileName = Path.GetFileNameWithoutExtension(file);
                    int texId = renderer.LoadTextureFromPath(file, out _);
                    if (texId != -1)
                    {
                        _iconTextures[fileName] = texId;
                    }
                }
            }
            else
            {
                Console.WriteLine($"Folder nu sa gasit: {iconsFolder}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Eroare incarcare: {ex.Message}");
        }
    }

    public void Show(List<Ability> abilities, int windowWidth, int windowHeight)
    {
        if (abilities == null || abilities.Count == 0)
        {
            _active = false;
            return;
        }

        _textCache.Clear();
        _abilities = abilities;
        _selectedIndex = 0;
        _active = true;
        _windowWidth = windowWidth;
        _windowHeight = windowHeight;
        _pressedIndex = -1;
    }

    public void Update(InputLogic input)
    {
        if (!_active || _abilities == null) return;

        if (input.Key1) SelectAbility(0);
        else if (input.Key2) SelectAbility(1);
        else if (input.Key3) SelectAbility(2);

        var cardRects = GetCardRectangles();

        if (input.IsMouseDown && !input.WasMouseDown)
        {
            for (int i = 0; i < cardRects.Count; i++)
            {
                if (cardRects[i].Contains(input.MouseX, input.MouseY))
                {
                    _pressedIndex = i;
                    break;
                }
            }
        }

        if (!input.IsMouseDown && input.WasMouseDown && _pressedIndex != -1)
        {
            if (_pressedIndex < cardRects.Count && cardRects[_pressedIndex].Contains(input.MouseX, input.MouseY))
                SelectAbility(_pressedIndex);
            _pressedIndex = -1;
        }

        if (_pressedIndex != -1 && !input.IsMouseDown)
            _pressedIndex = -1;
    }

    private void SelectAbility(int index)
    {
        if (index < 0 || index >= _abilities.Count) return;
        var selected = _abilities[index];
        if (selected != null)
        {
            _active = false;
            _pressedIndex = -1;
            OnAbilitySelected?.Invoke(selected);
        }
    }

    private List<Rectangle> GetCardRectangles()
    {
        var rects = new List<Rectangle>();
        float scale = Math.Min(_windowWidth, _windowHeight) / 800f;
        int cardWidth = (int)(280 * scale);
        int cardHeight = (int)(350 * scale);
        int spacing = (int)(40 * scale);
        int totalWidth = cardWidth * 3 + spacing * 2;
        int startX = (_windowWidth - totalWidth) / 2;
        int startY = (_windowHeight - cardHeight) / 2;

        for (int i = 0; i < _abilities.Count && i < 3; i++)
        {
            int cardX = startX + i * (cardWidth + spacing);
            int cardY = startY;
            rects.Add(new Rectangle(cardX, cardY, cardWidth, cardHeight));
        }
        return rects;
    }

    private CachedText GetOrCreateTextTexture(GameRenderer renderer, Ability ability)
    {
        if (_textCache.TryGetValue(ability, out CachedText cached))
            return cached;

        string displayText = ability.Name ?? "Unknown";
        float scale = Math.Min(_windowWidth, _windowHeight) / 800f;
        int maxChars = (int)(22 * scale);
        if (displayText.Length > maxChars && maxChars > 5)
            displayText = displayText.Substring(0, maxChars - 3) + "...";

        int fontSize = (int)(16 * scale);
        if (fontSize < 10) fontSize = 10;
        if (fontSize > 32) fontSize = 32;

        try
        {
            int texId = TextRenderer.RenderTextToTexture(renderer, displayText, fontSize, Color.White);
            if (texId != -1 && renderer.TryGetTextureSize(texId, out int w, out int h))
                cached = new CachedText { TextureId = texId, Width = w, Height = h };
            else
                cached = new CachedText { TextureId = texId, Width = (int)(displayText.Length * fontSize * 0.6f), Height = fontSize + 4 };
            _textCache[ability] = cached;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Eroare randare text: {ex.Message}");
            cached = new CachedText { TextureId = -1, Width = 0, Height = 0 };
        }
        return cached;
    }

    public void Draw(GameRenderer renderer)
    {
        if (!_active || _abilities == null || _abilities.Count == 0)
            return;

        if (_bgUiTextureId != -1)
            renderer.DrawTexture(_bgUiTextureId, 0, 0, _windowWidth, _windowHeight);
        else
            renderer.DrawFilledRect(0, 0, _windowWidth, _windowHeight, 0, 0, 0, 255);

        float scale = Math.Min(_windowWidth, _windowHeight) / 800f;
        int cardWidth = (int)(280 * scale);
        int cardHeight = (int)(350 * scale);
        int spacing = (int)(40 * scale);
        int totalWidth = cardWidth * 3 + spacing * 2;
        int startX = (_windowWidth - totalWidth) / 2;
        int startY = (_windowHeight - cardHeight) / 2;

        for (int i = 0; i < _abilities.Count && i < 3; i++)
        {
            var ability = _abilities[i];
            if (ability == null) continue;

            int cardX = startX + i * (cardWidth + spacing);
            int cardY = startY;
            // AI-generated
            if (!string.IsNullOrEmpty(ability.Icon) && _iconTextures.TryGetValue(ability.Icon, out int iconTexId))
            {
                int iconSize = (int)(cardWidth * IconSizePercent);
                int iconX = cardX + (cardWidth - iconSize) / 2;
                int iconY = cardY + (int)(cardHeight * 0.07f);
                renderer.DrawTexture(iconTexId, iconX, iconY, iconSize, iconSize);
            }
            else
            {
                int fallbackSize = (int)(cardWidth * 0.4f);
                int fallbackX = cardX + cardWidth/2 - fallbackSize/2;
                int fallbackY = cardY + (int)(cardHeight * 0.1f);
                renderer.DrawFilledRect(fallbackX, fallbackY, fallbackSize, fallbackSize, 200, 50, 50, 255);
            }
            if (_frameTexId != -1)
            {
                if (i == _selectedIndex && i == _pressedIndex)
                    renderer.DrawTextureColored(_frameTexId, cardX, cardY, cardWidth, cardHeight, 120, 120, 120, 255);
                else if (i == _selectedIndex)
                    renderer.DrawTextureColored(_frameTexId, cardX, cardY, cardWidth, cardHeight, 255, 255, 180, 255);
                else if (i == _pressedIndex)
                    renderer.DrawTextureColored(_frameTexId, cardX, cardY, cardWidth, cardHeight, 150, 150, 150, 255);
                else
                    renderer.DrawTexture(_frameTexId, cardX, cardY, cardWidth, cardHeight);
            }
            else
            {
                renderer.DrawFilledRect(cardX, cardY, cardWidth, cardHeight, 40, 40, 60, 200);
                if (i == _selectedIndex)
                    renderer.DrawRect(cardX, cardY, cardWidth, cardHeight, 255, 255, 0, 255);
                if (i == _pressedIndex)
                    renderer.DrawFilledRect(cardX, cardY, cardWidth, cardHeight, 80, 80, 100, 200);
            }// end AI-generated

            CachedText textCache = GetOrCreateTextTexture(renderer, ability);
            if (textCache.TextureId != -1)
            {
                int textX = cardX + (cardWidth - textCache.Width) / 2;
                int textY = cardY + cardHeight - (int)(55 * scale);
                renderer.DrawTexture(textCache.TextureId, textX, textY, textCache.Width, textCache.Height);
            }
            else
            {
                string fallbackText = ability.Name ?? "?";
                int charWidth = (int)(8 * scale);
                int startCharX = cardX + (cardWidth - fallbackText.Length * charWidth) / 2;
                int charY = cardY + cardHeight - (int)(45 * scale);
                for (int c = 0; c < fallbackText.Length; c++)
                    renderer.DrawFilledRect(startCharX + c * charWidth, charY, (int)(6 * scale), (int)(6 * scale), 255, 255, 255, 255);
            }
        }
    }

    public event Action<Ability> OnAbilitySelected = null!;
}