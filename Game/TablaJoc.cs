namespace TheAdventure.Game;

/// Tabla de joc propriu-zisa
public sealed class TablaJoc
{
    public const int minRanduri = 20;
    public const int minColoane = 10;
    private readonly Grid<int> _celule;

    public TablaJoc(int randuri = minRanduri, int coloane = minColoane)
        => _celule = new Grid<int>(randuri, coloane);

    public int Randuri => _celule.randuri;
    public int Coloane => _celule.coloane;

    public int Celula(int rand, int coloana) => _celule[rand, coloana];

    public void Reseteaza() => _celule.Goleste();

    ///  Verifica daca o piesa iese din tabla sau se suprapune peste o casuta ocupata.
    public bool SeCiocneste(Tetromino piesa)
        => piesa.Blocks().Any(b => !_celule.EsteInInterior(b.Rand, b.Coloana) || _celule[b.Rand, b.Coloana] != 0);

    ///  Fixeaza piesa definitiv in tabla. 
    public void Blocheaza(Tetromino piesa)
    {
        foreach (var (rand, coloana) in piesa.Blocks())
        {
            _celule[rand, coloana] = (int)piesa.Type;
        }
    }

    ///  Sterge fiecare linie completa, coboara tot ce e deasupra si returneaza cate s-au sters. 
    public int StergeLiniiComplete()
    {
        var liniiPline = Enumerable.Range(0, Randuri)
            .Where(rand => Enumerable.Range(0, Coloane).All(coloana => _celule[rand, coloana] != 0))
            .OrderBy(rand => rand)
            .ToList();

        foreach (var rand in liniiPline)
        {
            CoboaraRanduri(rand);
        }
        return liniiPline.Count;
    }

    private void CoboaraRanduri(int randSters)
    {
        for (int rand = randSters; rand > 0; rand--)
        {
            for (int coloana = 0; coloana < Coloane; coloana++)
            {
                _celule[rand, coloana] = _celule[rand - 1, coloana];
            }
        }
        for (int coloana = 0; coloana < Coloane; coloana++)
        {
            _celule[0, coloana] = 0;
        }
    }
}
