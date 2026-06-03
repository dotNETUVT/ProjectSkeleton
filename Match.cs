using System;
using Silk.NET.SDL;

namespace TheAdventure;

internal enum MatchResult
{
    None,
    PlayerWin,
    OpponentWin,
}

internal readonly record struct DifficultySettings(
    float InitialSpeed,
    float SpeedIncrease,
    float AiSpeedMultiplier,
    float AiAccuracy,
    float MaxBounceAngle,
    float ReactionDelay);

internal static class DifficultyProfiles
{
    public static DifficultySettings For(DifficultyLevel difficulty)
    {
        return difficulty switch
        {
            DifficultyLevel.Easy => new DifficultySettings(280f, 1.015f, 0.75f, 0.72f, 140f, 0.30f),
            DifficultyLevel.Medium => new DifficultySettings(420f, 1.03f, 1.0f, 0.86f, 170f, 0.18f),
            DifficultyLevel.Hard => new DifficultySettings(520f, 1.04f, 1.12f, 0.92f, 190f, 0.12f),
            DifficultyLevel.Expert => new DifficultySettings(620f, 1.05f, 1.28f, 0.96f, 210f, 0.08f),
            _ => new DifficultySettings(420f, 1.03f, 1.0f, 0.82f, 190f, 0.18f),
        };
    }
}

internal abstract class Player
{
    public const int PaddleWidth = 20;
    public const int PaddleHeight = 120;
    public const float MovementSpeed = 420f;

    public Player(string name, float x, float y)
    {
        Name = name;
        X = x;
        Y = y;
    }

    public string Name { get; }
    public float X { get; }
    public float Y { get; protected set; }
    public int Score { get; set; }

    public void Move(float distance, float courtHeight)
    {
        Y = MathF.Max(0, MathF.Min(courtHeight - PaddleHeight, Y + distance));
    }

    public abstract void Update(MatchState matchState, TimeSpan elapsed, GameInputState input);
}

internal sealed class HumanPlayer : Player
{
    public HumanPlayer(string name, float x, float y)
        : base(name, x, y)
    {
    }

    public override void Update(MatchState matchState, TimeSpan elapsed, GameInputState input)
    {
        var delta = input.MoveUp ? -MovementSpeed : input.MoveDown ? MovementSpeed : 0f;
        Move(delta * (float)elapsed.TotalSeconds, MatchState.CourtHeight);
    }
}

internal sealed class AiPlayer : Player
{
    private float _reactionTimer;
    private float _targetY;

    public AiPlayer(string name, float x, float y)
        : base(name, x, y)
    {
        _reactionTimer = 0f;
        _targetY = y;
    }

    public override void Update(MatchState matchState, TimeSpan elapsed, GameInputState input)
    {
        var settings = matchState.Settings;
        var seconds = (float)elapsed.TotalSeconds;

        if (_reactionTimer > 0f)
        {
            _reactionTimer -= seconds;
        }
        else
        {
            ChooseTarget(matchState, settings);
            _reactionTimer = settings.ReactionDelay + Random.Shared.NextSingle() * 0.08f;
        }

        var maxSpeed = MovementSpeed * settings.AiSpeedMultiplier;
        var desiredDelta = Math.Clamp(_targetY - Y, -maxSpeed, maxSpeed);
        Move(desiredDelta * seconds, MatchState.CourtHeight);
    }

    private void ChooseTarget(MatchState matchState, DifficultySettings settings)
    {
        var ball = matchState.Ball;
        var rawPrediction = ball.Y;

        if (ball.VelocityX > 0f)
        {
            var distanceX = X - ball.X;
            var travelTime = ball.VelocityX != 0f ? MathF.Abs(distanceX / ball.VelocityX) : 0f;
            rawPrediction = ball.Y + ball.VelocityY * travelTime;
        }

        rawPrediction = Math.Clamp(rawPrediction, ball.Radius, MatchState.CourtHeight - ball.Radius);
        var aimOffset = (Random.Shared.NextSingle() * 2f - 1f) * (40f * (1f - settings.AiAccuracy));
        _targetY = Math.Clamp(rawPrediction + aimOffset - PaddleHeight * 0.5f, 0f, MatchState.CourtHeight - PaddleHeight);
    }
}

internal sealed class Ball
{
    private readonly DifficultySettings _settings;

    public Ball(float x, float y, DifficultySettings settings)
    {
        X = x;
        Y = y;
        Radius = 12;
        _settings = settings;
        Reset(true);
    }

    public float X { get; set; }
    public float Y { get; set; }
    public float VelocityX { get; private set; }
    public float VelocityY { get; private set; }
    public int Radius { get; }

    public float Left => X - Radius;
    public float Top => Y - Radius;
    public float Right => X + Radius;
    public int Diameter => Radius * 2;

    public void Reset(bool serverIsPlayer)
    {
        X = MatchState.CourtWidth * 0.5f;
        Y = MatchState.CourtHeight * 0.5f;
        var horizontalDirection = serverIsPlayer ? 1 : -1;
        VelocityX = _settings.InitialSpeed * horizontalDirection;
        VelocityY = initialVerticalVelocity();
    }

    private float initialVerticalVelocity()
    {
        return (Random.Shared.NextSingle() * 2f - 1f) * 130f;
    }

    public void Update(TimeSpan elapsed)
    {
        var seconds = (float)elapsed.TotalSeconds;
        X += VelocityX * seconds;
        Y += VelocityY * seconds;
    }

    public void BounceHorizontal(float relativeImpact)
    {
        var speed = MathF.Abs(VelocityX) * _settings.SpeedIncrease;
        var direction = MathF.Sign(VelocityX) * -1;
        VelocityX = speed * direction;

        var bounceInfluence = Math.Clamp(relativeImpact * _settings.MaxBounceAngle, -_settings.MaxBounceAngle, _settings.MaxBounceAngle);
        var verticalBoost = VelocityY + bounceInfluence;

        if (MathF.Abs(bounceInfluence) < _settings.MaxBounceAngle * 0.2f)
        {
            verticalBoost += (Random.Shared.NextSingle() * 2f - 1f) * (_settings.MaxBounceAngle * 0.35f);
        }

        VelocityY = Math.Clamp(verticalBoost, -_settings.MaxBounceAngle, _settings.MaxBounceAngle);
    }

    public void BounceVertical()
    {
        VelocityY = -VelocityY;
    }
}

internal sealed class MatchState
{
    public const int CourtWidth = 800;
    public const int CourtHeight = 800;
    public const int CenterLineWidth = 4;
    public const int TargetScore = 7;

    public MatchState(DifficultyLevel difficulty)
    {
        Difficulty = difficulty;
        Settings = DifficultyProfiles.For(difficulty);
        Player = new HumanPlayer("You", 40, CourtHeight * 0.5f - global::TheAdventure.Player.PaddleHeight * 0.5f);
        Opponent = new AiPlayer("Rival", CourtWidth - 60, CourtHeight * 0.5f - global::TheAdventure.Player.PaddleHeight * 0.5f);
        Ball = new Ball(CourtWidth * 0.5f, CourtHeight * 0.5f, Settings);
        State = MatchResult.None;
        RallyCount = 0;
        LongestRally = 0;
        Elapsed = TimeSpan.Zero;
        HitEffectDuration = 0f;
    }

    public HumanPlayer Player { get; }
    public AiPlayer Opponent { get; }
    public Ball Ball { get; }
    public DifficultyLevel Difficulty { get; }
    public DifficultySettings Settings { get; }
    public MatchResult State { get; private set; }
    public int RallyCount { get; private set; }
    public int LongestRally { get; private set; }
    public int CurrentRally { get; private set; }
    public float HitEffectDuration { get; private set; }
    public TimeSpan Elapsed { get; private set; }
    public bool IsComplete => State != MatchResult.None;

    public void Update(TimeSpan elapsed, GameInputState input)
    {
        if (IsComplete)
        {
            Elapsed += elapsed;
            return;
        }

        Player.Update(this, elapsed, input);
        Opponent.Update(this, elapsed, input);
        Ball.Update(elapsed);
        Elapsed += elapsed;
        HitEffectDuration = MathF.Max(0f, HitEffectDuration - (float)elapsed.TotalSeconds);

        TryBounceOffWall();

        if (TryBounceOffPaddles())
        {
            return;
        }

        if (Ball.Left <= 0f)
        {
            Opponent.Score++;
            EndRally();
            return;
        }

        if (Ball.Right >= CourtWidth)
        {
            Player.Score++;
            EndRally();
            return;
        }
    }

    private void TryBounceOffWall()
    {
        if (Ball.Y - Ball.Radius < 0)
        {
            Ball.Y = Ball.Radius;
            Ball.BounceVertical();
        }
        else if (Ball.Y + Ball.Radius > CourtHeight)
        {
            Ball.Y = CourtHeight - Ball.Radius;
            Ball.BounceVertical();
        }
    }


    private void EndRally()
    {
        if (CurrentRally > 0)
        {
            LongestRally = Math.Max(LongestRally, CurrentRally);
        }

        CurrentRally = 0;
        RallyCount++;
        var playerServer = Player.Score >= Opponent.Score;
        Ball.Reset(playerServer);

        if (Player.Score >= TargetScore || Opponent.Score >= TargetScore)
        {
            State = Player.Score > Opponent.Score ? MatchResult.PlayerWin : MatchResult.OpponentWin;
        }
    }

    private static bool Collides(float x1, float y1, int width1, int height1, float x2, float y2, int width2, int height2)
    {
        return x1 < x2 + width2
            && x1 + width1 > x2
            && y1 < y2 + height2
            && y1 + height1 > y2;
    }

    private bool TryBounceOffPaddles()
    {
        if (Collides(Player.X, Player.Y, global::TheAdventure.Player.PaddleWidth, global::TheAdventure.Player.PaddleHeight, Ball.Left, Ball.Top, Ball.Diameter, Ball.Diameter)
            && Ball.VelocityX < 0)
        {
            var relativeImpact = (Ball.Y - (Player.Y + global::TheAdventure.Player.PaddleHeight * 0.5f)) / (global::TheAdventure.Player.PaddleHeight * 0.5f);
            Ball.X = Player.X + global::TheAdventure.Player.PaddleWidth + Ball.Radius;
            Ball.BounceHorizontal(relativeImpact);
            CurrentRally++;
            LongestRally = Math.Max(LongestRally, CurrentRally);
            HitEffectDuration = 0.12f;
            return true;
        }

        if (Collides(Opponent.X, Opponent.Y, global::TheAdventure.Player.PaddleWidth, global::TheAdventure.Player.PaddleHeight, Ball.Left, Ball.Top, Ball.Diameter, Ball.Diameter)
            && Ball.VelocityX > 0)
        {
            var relativeImpact = (Ball.Y - (Opponent.Y + global::TheAdventure.Player.PaddleHeight * 0.5f)) / (global::TheAdventure.Player.PaddleHeight * 0.5f);
            Ball.X = Opponent.X - Ball.Radius;
            Ball.BounceHorizontal(relativeImpact);
            CurrentRally++;
            LongestRally = Math.Max(LongestRally, CurrentRally);
            HitEffectDuration = 0.12f;
            return true;
        }

        return false;
    }
}
