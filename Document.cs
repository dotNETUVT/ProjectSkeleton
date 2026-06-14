namespace TheAdventure;

public enum DocumentType
{
    CerereTip,
    CopieBuletin,
    DosarCuSina,
    BuletinOriginal
}

public class Document
{
    public DocumentType Type { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }

    public byte R { get; set; }
    public byte G { get; set; }
    public byte B { get; set; }

    public bool AreCerere { get; set; }
    public bool AreBuletin { get; set; }
    public bool AreStampila { get; set; }

    public Document(DocumentType type, int x, int y, int width, int height, byte r, byte g, byte b)
    {
        Type = type;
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

    public bool Intersects(Document other)
    {
        return X < other.X + other.Width &&
               X + Width > other.X &&
               Y < other.Y + other.Height &&
               Y + Height > other.Y;
    }
}