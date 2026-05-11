using System;

namespace TheAdventure;


public class UIButton
{
    public string Id { get; }
    public int TextureId { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public bool IsHovered { get; private set; }
    public bool IsPressed { get; private set; }

    private Action _onClick;

    public UIButton(string id, int textureId, int x, int y, int width, int height, Action onClick)
    {
        Id = id;
        TextureId = textureId;
        X = x;
        Y = y;
        Width = width;
        Height = height;
        _onClick = onClick;
    }

    public bool Update(int mouseX, int mouseY, bool isMouseDown, bool wasMouseDown)
    {
        IsHovered = (mouseX >= X && mouseX <= X + Width && mouseY >= Y && mouseY <= Y + Height);
        
        if (IsHovered && !wasMouseDown && isMouseDown)
            IsPressed = true;
        else if (!isMouseDown)
            IsPressed = false;

        bool clicked = false;
        if (IsHovered && !isMouseDown && wasMouseDown)
        {
            clicked = true;
            _onClick?.Invoke();
        }
        return clicked;
    }

    public void Draw(GameRenderer renderer, bool isSelected = false)
    {
        if (TextureId != -1)
        {
            if (IsHovered || isSelected)
            {
                renderer.DrawTextureColored(TextureId, X, Y, Width, Height, 180, 180, 180, 255);
            }
            else
            {
                renderer.DrawTexture(TextureId, X, Y, Width, Height);
            }
        }
    }

    public void DrawHighlight(GameRenderer renderer)
    {

    }
}