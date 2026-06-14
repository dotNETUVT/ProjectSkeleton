namespace TheAdventure;

public class Document
{
    public int X { get; set; }
    public int Y { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }

    public byte R { get; set; }
    public byte G { get; set; }
    public byte B { get; set; }

    public Document(int x, int y, int width, int height, byte r, byte g, byte b)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
        R = r;
        G = g;
        B = b;
    }

    public bool ContainsPoint(int mouseX, int mouseY)
    {
        return mouseX >= X && mouseX <= X + Width &&
               mouseY >= Y && mouseY <= Y + Height;
    }
}