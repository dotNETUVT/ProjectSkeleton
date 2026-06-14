namespace TheAdventure.Game;

public enum  FormaPiesa
{
    I = 1,
    O,
    T,
    S,
    Z,
    J,
    L,
}


public sealed class Tetromino
{
    public  FormaPiesa Type { get; }
    public bool[,]  Celule { get; private set; }
    public int  Rand { get; set; }
    public int  Coloana { get; set; }

    public Tetromino( FormaPiesa type)
    {
        Type = type;
         Celule = FaForma(type);
    }

    private Tetromino( FormaPiesa type, bool[,] cells, int row, int col)
    {
        Type = type;
         Celule = cells;
         Rand = row;
         Coloana = col;
    }

    public int Size =>  Celule.GetLength(0);

    public Tetromino Clone() => new(Type, (bool[,]) Celule.Clone(),  Rand,  Coloana);

    public void RotesteCw()
    {
        int n = Size;
        var rotated = new bool[n, n];
        for (int r = 0; r < n; r++)
        {
            for (int c = 0; c < n; c++)
            {
                rotated[c, n - 1 - r] =  Celule[r, c];
            }
        }
         Celule = rotated;
    }

    public IEnumerable<(int  Rand, int  Coloana)> Blocks()
    {
        int n = Size;
        for (int r = 0; r < n; r++)
        {
            for (int c = 0; c < n; c++)
            {
                if ( Celule[r, c])
                {
                    yield return ( Rand + r,  Coloana + c);
                }
            }
        }
    }
// AI-generated
    private static bool[,] FaForma( FormaPiesa type) => type switch
    {
         FormaPiesa.I => Parse("....", "####", "....", "...."),
         FormaPiesa.O => Parse("##", "##"),
         FormaPiesa.T => Parse(".#.", "###", "..."),
         FormaPiesa.S => Parse(".##", "##.", "..."),
         FormaPiesa.Z => Parse("##.", ".##", "..."),
         FormaPiesa.J => Parse("#..", "###", "..."),
         FormaPiesa.L => Parse("..#", "###", "..."),
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown piece type."),
    };
//end // AI-generated , kept getting funky shapes due to the commas and spaces so i had it fixed
    private static bool[,] Parse(params string[] rows)
    {
        int n = rows.Length;
        var cells = new bool[n, n];
        for (int r = 0; r < n; r++)
        {
            for (int c = 0; c < n; c++)
            {
                cells[r, c] = rows[r][c] == '#';
            }
        }
        return cells;
    }
}
