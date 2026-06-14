namespace TheAdventure.Game;

public enum GameStatus
{
    Playing,
    Paused,
    GameOver,
}

//engine like file
public sealed class TetrisGame
{
    private readonly  ScoreStore _scoruri;
    private readonly Random _rng = new();
    private readonly Queue< FormaPiesa> _bag = new();
    private double _fallTimer;

    public TablaJoc TablaJoc { get; }
    public Tetromino? Current { get; private set; }
    public  FormaPiesa NextType { get; private set; }
    public int Score { get; private set; }
    public int Lines { get; private set; }
    public int HighScore { get; private set; }
    public GameStatus Status { get; private set; }

    public int Level => 1 + Lines / 10;

    public TetrisGame( ScoreStore  scoruri)
    {
        _scoruri =  scoruri;
        TablaJoc = new TablaJoc();
        HighScore = _scoruri.Load();
        Reset();
    }

    private double  vitezaCadere => Math.Max(0.05, 0.8 - (Level - 1) * 0.07);

    public void Reset()
    {
        TablaJoc.Reseteaza();
        Score = 0;
        Lines = 0;
        _fallTimer = 0;
        _bag.Clear();
        NextType =  UrmatoareaPiesa();
        Status = GameStatus.Playing;
        ApareUrm();
    }

    public void Update(double deltaSeconds)
    {
        if (Status != GameStatus.Playing)
        {
            return;
        }

        _fallTimer += deltaSeconds;
        if (_fallTimer >=  vitezaCadere)
        {
            _fallTimer = 0;
            if (!TryMove(1, 0))
            {
                SalveazaSiUrm();
            }
        }
    }

    public void Stanga()
    {
        if (Status == GameStatus.Playing) TryMove(0, -1);
    }

    public void MoveRight()
    {
        if (Status == GameStatus.Playing) TryMove(0, 1);
    }

    public void PuneJosUsr()
    {
        if (Status == GameStatus.Playing && TryMove(1, 0)) Score += 1;
    }

    public void PuneJosRpd()
    {
        if (Status != GameStatus.Playing || Current is null) return;

        int dropped = 0;
        while (TryMove(1, 0)) dropped++;
        Score += dropped * 2;
        SalveazaSiUrm();
    }

    public void Roteste()
    {
        if (Status != GameStatus.Playing || Current is null) return;

        var rotated = Current.Clone();
        rotated.RotesteCw();

        foreach (var kick in new[] { 0, -1, 1, -2, 2 })
        {
            var candidate = rotated.Clone();
            candidate.Coloana += kick;
            if (!TablaJoc.SeCiocneste(candidate))
            {
                Current = candidate;
                return;
            }
        }
    }

    public void Pauza()
    {
        Status = Status switch
        {
            GameStatus.Playing => GameStatus.Paused,
            GameStatus.Paused => GameStatus.Playing,
            _ => Status,
        };
    }

    public Tetromino? UmbraPiesa()
    {
        if (Current is null) return null;

        var ghost = Current.Clone();
        while (true)
        {
            var next = ghost.Clone();
            next.Rand += 1;
            if (TablaJoc.SeCiocneste(next)) break;
            ghost.Rand += 1;
        }
        return ghost;
    }

    private bool TryMove(int deltaRow, int deltaCol)
    {
        if (Current is null) return false;

        var candidate = Current.Clone();
        candidate.Rand += deltaRow;
        candidate.Coloana += deltaCol;
        if (TablaJoc.SeCiocneste(candidate)) return false;

        Current.Rand += deltaRow;
        Current.Coloana += deltaCol;
        return true;
    }

    private void SalveazaSiUrm()
    {
        if (Current is null) return;

        TablaJoc.Blocheaza(Current);
        int cleared = TablaJoc.StergeLiniiComplete();
        if (cleared > 0)
        {
            Score +=  scorLineFull(cleared) * Level;
            Lines += cleared;
        }
        ApareUrm();
    }

    private void ApareUrm()
    {
        var piece = new Tetromino(NextType)
        {
            Rand = 0,
        };
        piece.Coloana = (TablaJoc.Coloane - piece.Size) / 2;
        NextType =  UrmatoareaPiesa();

        Current = piece;
        if (TablaJoc.SeCiocneste(piece))
        {
             Sfarsit();
        }
    }

    private void  Sfarsit()
    {
        Status = GameStatus.GameOver;
        if (Score > HighScore)
        {
            HighScore = Score;
            _scoruri.Save(HighScore);
        }
    }

    private static int  scorLineFull(int clearedLines) => clearedLines switch
    {
        1 => 100,
        2 => 300,
        3 => 500,
        4 => 800,
        _ => 0,
    };

    private  FormaPiesa  UrmatoareaPiesa()
    {
        if (_bag.Count == 0)
        {
            foreach (var piece in Enum.GetValues< FormaPiesa>().OrderBy(_ => _rng.Next()))
            {
                _bag.Enqueue(piece);
            }
        }
        return _bag.Dequeue();
    }
}
