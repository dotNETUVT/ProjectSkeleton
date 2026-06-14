namespace TheAdventure.Game;
/// grila (randuri, coloane)
public sealed class Grid<Tabel>
{
    private readonly Tabel[] _casute;
    public int randuri { get; }
    public int coloane { get; }
    public Grid(int randuri, int coloane)
    {
        if (randuri <= 0) throw new ArgumentOutOfRangeException(nameof(randuri));
        if (coloane <= 0) throw new ArgumentOutOfRangeException(nameof(coloane));

        this.randuri = randuri;
        this.coloane = coloane;
        _casute = new Tabel[randuri * coloane];
    }
//Index=(rand×coloane)+coloana
    public Tabel this[int rand, int coloana]
    {
        get => _casute[Indice(rand, coloana)];
        set => _casute[Indice(rand, coloana)] = value;
    }

    public bool EsteInInterior(int rand, int coloana)
        => rand >= 0 && rand < randuri && coloana >= 0 && coloana < coloane;

    public void Goleste() => Array.Clear(_casute);

    private int Indice(int rand, int coloana)
    {
        if (!EsteInInterior(rand, coloana))
            throw new IndexOutOfRangeException($"Casuta ({rand}, {coloana}) este in afara grilei {randuri}x{coloane}.");
        return rand * coloane + coloana;
    }
}
