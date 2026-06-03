using Silk.NET.Maths;
using TheAdventure.Models;

namespace TheAdventure.Core;

public enum HeroAnimState
{
    IdleUp,
    RunUp,
    RunDown,
    RunLeft,
    RunRight,
    Attack1Up,
    IdleDown,
    Attack2Up
}

public enum WizardAnimState
{
    Idle,
    Attack
}

public enum ProjectileState
{
    None,
    Moving,
    Exploding
}

public enum PendingRevealMode
{
    None,
    CatSafe,
    CatBomb,
    HeroSafe,
    HeroBomb
}

public enum WizardSpellType

{
    Basic,
    Explosion,
    Fire,
    Lightning
}
public class GameLogic
{
    public GameState State { get; private set; } = GameState.Title;
    public GameGrid Grid { get; private set; } = new();

    public const int WindowWidth = 900;
    public const int WindowHeight = 700;

    public const int GridSize = 16;
    public const int TileSize = 24;
    public const int GridPixelSize = GridSize*TileSize;

    public const int ButtonWidth = 145;
    public const int ButtonHeight = 47;

    public int GridX => (WindowWidth-GridPixelSize)/2;
    public int GridY => (WindowHeight-GridPixelSize)/2;

    public int HoveredRow { get; private set; } = -1;
    public int HoveredCol { get; private set; } = -1;

    // -------- INTRO CAMERA --------
    public double IntroTime { get; private set; }
    public double CameraX { get; private set; } = WindowWidth/2.0;
    public double CameraY { get; private set; } = WindowHeight/2.0;
    public double CameraZoom { get; private set; } = 1.0;
    public bool CinematicBarsVisible => State==GameState.Intro;

    // -------- AGENTS --------
    public class Agent
    {
        public double X;
        public double Y;
        public bool IsAlive = true;
        public bool IsMoving;
        public int TargetRow;
        public int TargetCol;
        public int DirectionIndex = 0;
    }

    public Agent Hero = new();
    public (double X,double Y) Wizard { get; private set; } = (450,60);
    public WizardAnimState CurrentWizardAnim { get; private set; } = WizardAnimState.Idle;
    public ProjectileState MagicState { get; private set; } = ProjectileState.None;
    public double MagicX { get; private set; }
    public double MagicY { get; private set; }
    public double MagicTargetX { get; private set; }
    public double MagicTargetY { get; private set; }
    public double MagicAngle { get; private set; }
    private PendingRevealMode _pendingRevealMode = PendingRevealMode.None;
    private Agent? _pendingRevealAgent;
    private int _pendingRevealRow;
    private int _pendingRevealCol;
    private double _wizardAttackTimer;
    private double _magicExplosionTimer;
    public WizardSpellType CurrentWizardSpell { get; private set; } = WizardSpellType.Basic;
    private readonly Random _spellRandom = new();
    public List<(double X,double Y)> ExplosionSpellPoints { get; private set; } = new();
    public bool ExplosionSpellActive { get; private set; }
    private double _explosionSpellTimer;
    private double _explosionSpellDelayTimer;
    private bool _explosionSpellRequested;
    private const double ExplosionCastDelay = 0.20;
    private const double ExplosionTotalDuration = 0.60;
    private const double WizardAttackDuration = 0.45;
    private const double MagicSpeed = 520;
    private const double MagicExplosionDuration = 0.45;
    public List<Agent> Cats = new();

    private int _nextCatIndex = 0;
    private bool _agentMoving = false;
    public HeroAnimState CurrentHeroAnim { get; private set; } = HeroAnimState.IdleUp;
    private bool _heroPreparingMove;
    private bool _heroRevealOnArrivalNoMagic;
    private int _pendingHeroRow;
    private int _pendingHeroCol;
    private double _heroAttackTimer;
    private const double HeroAttackDuration = 0.65;
    private bool _heroIdleDownDelay;
    private double _heroIdleDownTimer;
    private readonly Random _heroRandom = new();

    // movement speeds (NEW system)
    private const double CatSpeed = 280;
    private const double HeroSpeed = 220;

    // -------- UI --------
    public Rectangle<int> PlayButtonRect => new(
        WindowWidth/2-ButtonWidth/2,
        WindowHeight-170,
        ButtonWidth,
        ButtonHeight
    );

    public Rectangle<int> ExitButtonRect => new(
        WindowWidth/2-ButtonWidth/2,
        WindowHeight-120,
        ButtonWidth,
        ButtonHeight
    );

    public Rectangle<int> DialogRect => new(
        WindowWidth/2-315,
        WindowHeight/2-160,
        630,
        360
    );

    public Rectangle<int> DialogPlayButtonRect => new(
        WindowWidth/2-125/2,
        WindowHeight/2+20,
        125,
        45
    );

    public Rectangle<int> DialogExitButtonRect => new(
        WindowWidth/2-125/2,
        WindowHeight/2+75,
        125,
        45
    );

    public bool PlayClicked { get; private set; }
    public bool ExitClicked { get; private set; }

    public bool DialogVisible { get; private set; }
    public bool DialogPlayClicked { get; private set; }
    public bool DialogExitClicked { get; private set; }

    private DateTimeOffset? _actionStartedAt;
    private DateTimeOffset? _gameEndedAt;
    private DateTimeOffset _lastUpdate = DateTimeOffset.Now;
    private string _pendingAction = "";

    // -------- INPUT --------
    public void HandleTitleClick(int x,int y)
    {
        if (State!=GameState.Title || _actionStartedAt!=null)
            return;

        if (IsInside(x,y,PlayButtonRect))
        {
            PlayClicked = true;
            _pendingAction = "play";
            _actionStartedAt = DateTimeOffset.Now;
        }
        else if (IsInside(x,y,ExitButtonRect))
        {
            ExitClicked = true;
            _pendingAction = "exit";
            _actionStartedAt = DateTimeOffset.Now;
        }
    }

    public void UpdateMousePosition(int x,int y)
    {
        if (State!=GameState.Playing || DialogVisible)
        {
            HoveredRow = -1;
            HoveredCol = -1;
            return;
        }

        if (!IsInsideGrid(x,y))
        {
            HoveredRow = -1;
            HoveredCol = -1;
            return;
        }

        HoveredCol = (x-GridX)/TileSize;
        HoveredRow = (y-GridY)/TileSize;
    }

    public void HandleLeftClick(int x,int y)
    {
        if (State==GameState.Title)
        {
            HandleTitleClick(x,y);
            return;
        }

        if (State==GameState.Intro)
            return;

        if (State==GameState.Playing && DialogVisible)
        {
            HandleDialogClick(x,y);
            return;
        }

        if (State!=GameState.Playing || !IsInsideGrid(x,y) || _agentMoving)
            return;

        int col = (x-GridX)/TileSize;
        int row = (y-GridY)/TileSize;

        SendAgent(row,col);
    }

    public void HandleRightClick(int x,int y)
    {
        if (State!=GameState.Playing || DialogVisible || !IsInsideGrid(x,y) || _agentMoving)
            return;

        int col = (x-GridX)/TileSize;
        int row = (y-GridY)/TileSize;

        Grid.ToggleFlag(row,col);
    }

    // -------- CORE UPDATE --------
    public bool Update()
    {
        DateTimeOffset now = DateTimeOffset.Now;
        double dt = now.Subtract(_lastUpdate).TotalSeconds;
        _lastUpdate = now;

        if (State==GameState.Intro)
            UpdateIntro(dt);

        if (State==GameState.Playing){
            UpdateAgentMovement(dt);
            UpdateMagicSequence(dt);
            UpdateHeroIdleDownDelay(dt);
        }
        if (State==GameState.Playing &&
            !DialogVisible &&
            Grid.Status!=MineGridStatus.Running)
        {
            _gameEndedAt ??= DateTimeOffset.Now;

            if (DateTimeOffset.Now.Subtract(_gameEndedAt.Value).TotalSeconds>=1)
                DialogVisible = true;
        }

        if (_actionStartedAt==null)
            return false;

        double seconds = DateTimeOffset.Now.Subtract(_actionStartedAt.Value).TotalSeconds;

        if (seconds<0.75)
            return false;

        if (_pendingAction=="play" || _pendingAction=="restart")
        {
            StartIntro();
            return false;
        }

        if (_pendingAction=="exit")
            return true;

        return false;
    }

    // -------- AGENT SYSTEM --------
    private void SendAgent(int row,int col)
    {
        Agent agent;

        if (Cats.Any(c => c.IsAlive))
        {
            agent = GetNextAliveCat();

            GridCell targetCell = Grid.Cells[row,col];

            if (!targetCell.HasBomb)
            {
                CurrentWizardSpell = ChooseWizardSpell();

                if (CurrentWizardSpell==WizardSpellType.Explosion)
                    StartExplosionSpell(agent.X,agent.Y,PendingRevealMode.CatSafe);
                else
                    StartWizardAttack(agent.X,agent.Y,PendingRevealMode.CatSafe);
            }
        }
        else
        {
            GridCell targetCell = Grid.Cells[row,col];

            if (targetCell.IsFlagged)
                return;

            if (targetCell.HasBomb)
                StartHeroMoveDirectly(row,col);
            else{
                CurrentWizardSpell = ChooseWizardSpell();

                if (CurrentWizardSpell==WizardSpellType.Explosion)
                {
                    StartExplosionSpell(Hero.X,Hero.Y,PendingRevealMode.CatSafe);

                    Hero.TargetRow = row;
                    Hero.TargetCol = col;
                    Hero.IsMoving = true;
                    CurrentHeroAnim = GetHeroRunAnimation(row,col);

                    _heroRevealOnArrivalNoMagic = true;
                    _agentMoving = true;
                }
                else
                {
                    StartHeroParryBeforeMove(row,col);
                }
            }
                
            return;
        }

        agent.TargetRow = row;
        agent.TargetCol = col;
        agent.IsMoving = true;
        _agentMoving = true;
    }
    private void StartHeroParryBeforeMove(int row,int col)
    {
        _pendingHeroRow = row;
        _pendingHeroCol = col;

        _pendingRevealAgent = Hero;
        _pendingRevealRow = row;
        _pendingRevealCol = col;
        _pendingRevealMode = PendingRevealMode.HeroSafe;

        _heroRevealOnArrivalNoMagic = false;
        _agentMoving = true;

        StartWizardAttack(Hero.X,Hero.Y,PendingRevealMode.HeroSafe);
    }
    private void StartHeroMoveDirectly(int row,int col)
    {
        Hero.TargetRow = row;
        Hero.TargetCol = col;
        Hero.IsMoving = true;

        CurrentHeroAnim = GetHeroRunAnimation(row,col);

        _heroRevealOnArrivalNoMagic = false;
        _agentMoving = true;
    }
    private bool _catMeowRequested;
    private bool _catCryRequested;
    private bool _tauntHero;
    private bool _GameOvertaunt;
    private bool _magicHitRequested;
    private bool _magicMissRequested;
    private bool _slashSpellRequested;
    private bool _explosionSoundStarted;
    public List<(double X,double Y)> ExplosionPoints { get; private set; } = new();
    public bool ExplosionActive { get; private set; }
    public bool ConsumeCatMeow()
    {
        if (!_catMeowRequested)
            return false;

        _catMeowRequested = false;
        return true;
    }
    
    public bool ConsumeMagicHit()
    {
        if (!_magicHitRequested)
            return false;

        _magicHitRequested = false;
        return true;
    }

    public bool ConsumeMagicMiss()
    {
        if (!_magicMissRequested)
            return false;

        _magicMissRequested = false;
        return true;
    }

    public bool ConsumeSlashSpell()
    {
        if (!_slashSpellRequested)
            return false;

        _slashSpellRequested = false;
        return true;
    }
    
    public bool ConsumeCatCry()
    {
        if (!_catCryRequested)
            return false;

        _catCryRequested = false;
        return true;
    }
    
    public bool ConsumeTaunt()
    {
        if (!_tauntHero)
            return false;

        _tauntHero = false;
        return true;
    }
    
    public bool ConsumeExplosionSpell()
    {
        if (!_explosionSpellRequested)
            return false;

        _explosionSpellRequested = false;
        return true;
    }

    public bool ConsumeGameOverTaunt()
    {
        if (!_GameOvertaunt)
            return false;

        _GameOvertaunt = false;
        return true;
    }
    
    private bool AgentIsCat(Agent agent)
    {
        return Cats.Contains(agent);
    }
    
    private Agent GetNextAliveCat()
    {
        for (int i=0;i<Cats.Count;i++)
        {
            int index = (_nextCatIndex+i)%Cats.Count;

            if (Cats[index].IsAlive)
            {
                _nextCatIndex = (index+1)%Cats.Count;
                return Cats[index];
            }
        }

        return Hero;
    }

    private void UpdateAgentMovement(double dt)
    {
        if (_heroPreparingMove)
        {
            _heroAttackTimer += dt;

            if (_heroAttackTimer>=HeroAttackDuration)
            {
                _heroPreparingMove = false;

                Hero.TargetRow = _pendingHeroRow;
                Hero.TargetCol = _pendingHeroCol;
                Hero.IsMoving = true;

                CurrentHeroAnim = GetHeroRunAnimation(_pendingHeroRow,_pendingHeroCol);
            }

            return;
        }
        Agent? moving = null;

        if (Hero.IsMoving)
            moving = Hero;
        else
            moving = Cats.FirstOrDefault(c => c.IsMoving);

        if (moving==null)
            return;

        double targetX = GridX + moving.TargetCol*TileSize + TileSize/2;
        double targetY = GridY + moving.TargetRow*TileSize + TileSize/2;

        double speed = moving==Hero ? HeroSpeed : CatSpeed;

        MoveTowards(moving,targetX,targetY,speed,dt);

        if (Distance(moving.X,moving.Y,targetX,targetY)<2)
        {
            moving.X = targetX;
            moving.Y = targetY;
            moving.IsMoving = false;
            if (moving==Hero && _heroRevealOnArrivalNoMagic)
            {
                ResolveReveal(Hero);

                _heroRevealOnArrivalNoMagic = false;

                if (CurrentHeroAnim==HeroAnimState.RunDown)
                {
                    CurrentHeroAnim = HeroAnimState.IdleDown;
                    _heroIdleDownDelay = true;
                    _heroIdleDownTimer = 0;
                }
                else
                {
                    CurrentHeroAnim = HeroAnimState.IdleUp;
                }

                _agentMoving = false;
                return;
            }
            StartRevealSequence(moving);
            return;
        }
    }

    private void ResolveReveal(Agent agent)
    {
        bool heroMode = agent==Hero;

        var result = Grid.Reveal(agent.TargetRow,agent.TargetCol,heroMode);

        if (result==RevealResult.Safe && heroMode)
        {
            _tauntHero = true;
        }
        if (result==RevealResult.Lost)
        {
            _GameOvertaunt = true;
        }
        if (result==RevealResult.Bomb && !heroMode)
        {
            agent.IsAlive = false;
            _catCryRequested = true;
        }
        else if ((result==RevealResult.Safe || result==RevealResult.Won) && !heroMode)
        {
            _catMeowRequested = true;
        }
    }

    // -------- INTRO --------
    private void UpdateIntro(double dt)
    {
        IntroTime += dt;
        CurrentHeroAnim = HeroAnimState.RunUp;
        double heroMove = Clamp(IntroTime/3.0,0,1);

        Hero.X = 450;
        Hero.Y = Lerp(650,555,heroMove);

        Cats[0].X = Hero.X-17;
        Cats[0].Y = Hero.Y+22;

        Cats[1].X = Hero.X+17;
        Cats[1].Y = Hero.Y+25;

        Cats[2].X = Hero.X;
        Cats[2].Y = Hero.Y+33;

        if (IntroTime<3.0)
        {
            CameraX = 450;
            CameraY = 610;
            CameraZoom = 1.9;
        }
        else if (IntroTime<4.5)
        {
            CurrentHeroAnim = HeroAnimState.IdleUp;
            double t = Clamp((IntroTime-3.0)/1.5,0,1);
            CameraX = 450;
            CameraY = Lerp(610,350,t);
            CameraZoom = Lerp(1.9,1.0,t);
        }
        else if (IntroTime<6.5)
        {   
            CurrentHeroAnim = HeroAnimState.IdleUp;
            double t = Clamp((IntroTime-4.5)/2.0,0,1);
            CameraX = 450;
            CameraY = Lerp(350,120,t);
            CameraZoom = Lerp(1.0,2.0,t);
        }
        else if (IntroTime<8.0)
        {
            CurrentHeroAnim = HeroAnimState.IdleUp;
            double t = Clamp((IntroTime-6.5)/1.5,0,1);
            CameraX = 450;
            CameraY = Lerp(120,350,t);
            CameraZoom = Lerp(2.0,1.0,t);
        }
        else
        {
            CurrentHeroAnim = HeroAnimState.IdleUp;
            CameraX = WindowWidth/2.0;
            CameraY = WindowHeight/2.0;
            CameraZoom = 1.0;
            State = GameState.Playing;
        }
    }

    // -------- START --------
    private void StartIntro()
    {
        State = GameState.Intro;
        Grid = new GameGrid();

        Hero = new Agent { X=450,Y=680 };
        CurrentHeroAnim = HeroAnimState.RunUp;
        CurrentWizardAnim = WizardAnimState.Idle;
        _heroPreparingMove = false;
        _heroAttackTimer = 0;
        Cats = new List<Agent>
        {
            new Agent{X=435,Y=655},
            new Agent{X=450,Y=660},
            new Agent{X=465,Y=655}
        };

        _nextCatIndex = 0;
        _agentMoving = false;

        PlayClicked = false;
        ExitClicked = false;

        DialogVisible = false;
        DialogPlayClicked = false;
        DialogExitClicked = false;

        _gameEndedAt = null;
        _pendingAction = "";
        _actionStartedAt = null;

        IntroTime = 0;
        CameraX = 450;
        CameraY = 610;
        CameraZoom = 1.9;
        Wizard = (455,38);
        _lastUpdate = DateTimeOffset.Now;
    }

    private void HandleDialogClick(int x,int y)
    {
        if (_actionStartedAt!=null)
            return;

        if (IsInside(x,y,DialogPlayButtonRect))
        {
            DialogPlayClicked = true;
            _pendingAction = "restart";
            _actionStartedAt = DateTimeOffset.Now;
        }
        else if (IsInside(x,y,DialogExitButtonRect))
        {
            DialogExitClicked = true;
            _pendingAction = "exit";
            _actionStartedAt = DateTimeOffset.Now;
        }
    }
    // -------- HELPERS --------
    private void MoveTowards(Agent a,double tx,double ty,double speed,double dt)
    {
        double dx = tx-a.X;
        double dy = ty-a.Y;

        double dist = Math.Sqrt(dx*dx+dy*dy);

        if (dist<0.001)
            return;

        double step = speed*dt;

        if (step>=dist)
        {
            a.X = tx;
            a.Y = ty;
        }
        else
        {
            a.X += dx/dist*step;
            a.Y += dy/dist*step;
        }
    }

    private double Distance(double x1,double y1,double x2,double y2)
    {
        double dx = x1-x2;
        double dy = y1-y2;
        return Math.Sqrt(dx*dx+dy*dy);
    }

    private bool IsInsideGrid(int x,int y)
    {
        return x>=GridX &&
               x<GridX+GridPixelSize &&
               y>=GridY &&
               y<GridY+GridPixelSize;
    }
    
    private HeroAnimState GetHeroRunAnimation(int targetRow,int targetCol)
    {
        int currentCol = (int)((Hero.X-GridX)/TileSize);
        int currentRow = (int)((Hero.Y-GridY)/TileSize);

        int rowDiff = targetRow-currentRow;
        int colDiff = targetCol-currentCol;

        if (Math.Abs(colDiff)<=3)
        {
            if (rowDiff<0)
                return HeroAnimState.RunUp;

            return HeroAnimState.RunDown;
        }

        if (colDiff<0)
            return HeroAnimState.RunLeft;

        return HeroAnimState.RunRight;
    }
    
    private bool IsInside(int x,int y,Rectangle<int> rect)
    {
        return x>=rect.Origin.X &&
               x<=rect.Origin.X+rect.Size.X &&
               y>=rect.Origin.Y &&
               y<=rect.Origin.Y+rect.Size.Y;
    }
    
    private void UpdateHeroIdleDownDelay(double dt)
    {
        if (!_heroIdleDownDelay)
            return;

        _heroIdleDownTimer += dt;

        if (_heroIdleDownTimer>=0.7)
        {
            _heroIdleDownDelay = false;
            _heroIdleDownTimer = 0;
            CurrentHeroAnim = HeroAnimState.IdleUp;
        }
    }
    
    private double Lerp(double a,double b,double t)
    {
        return a+(b-a)*t;
    }
    
    private WizardSpellType ChooseWizardSpell()
    {
        double roll = _spellRandom.NextDouble();

        if (roll<0.70)
            return WizardSpellType.Basic;

        if (roll<1)
            return WizardSpellType.Explosion;

        if (roll<0.90)
            return WizardSpellType.Fire;

        return WizardSpellType.Lightning;
    }
    private void StartRevealSequence(Agent agent)
    {
        bool heroMode = agent==Hero;

        GridCell cell = Grid.Cells[agent.TargetRow,agent.TargetCol];

        _pendingRevealAgent = agent;
        _pendingRevealRow = agent.TargetRow;
        _pendingRevealCol = agent.TargetCol;

        double targetX = GridX+agent.TargetCol*TileSize+TileSize/2.0;
        double targetY = GridY+agent.TargetRow*TileSize+TileSize/2.0;

        if (!heroMode && cell.HasBomb)
        {
            _pendingRevealMode = PendingRevealMode.CatBomb;

            if (CurrentWizardSpell==WizardSpellType.Explosion)
                StartExplosionSpell(targetX,targetY,PendingRevealMode.CatBomb);
            else
                StartWizardAttack(targetX,targetY,PendingRevealMode.CatBomb);

            return;
        }

        if (!heroMode)
        {
            _pendingRevealMode = PendingRevealMode.None;
            ResolveReveal(agent);
            _agentMoving = false;
            return;
        }

        if (heroMode && cell.HasBomb)
        {
            CurrentHeroAnim = HeroAnimState.IdleUp;
            _pendingRevealMode = PendingRevealMode.HeroBomb;

            if (CurrentWizardSpell==WizardSpellType.Explosion)
                StartExplosionSpell(targetX,targetY,PendingRevealMode.HeroBomb);
            else
                StartWizardAttack(targetX,targetY,PendingRevealMode.HeroBomb);

            return;
        }

        _pendingRevealMode = PendingRevealMode.HeroSafe;
        _slashSpellRequested = true;
        StartMagicExplosion(targetX,targetY);
    }
    
    private WizardSpellType PrepareWizardSpell()
    {
        CurrentWizardSpell = ChooseWizardSpell();

        if (CurrentWizardSpell==WizardSpellType.Fire ||
            CurrentWizardSpell==WizardSpellType.Lightning)
            CurrentWizardSpell = WizardSpellType.Basic;

        return CurrentWizardSpell;
    }

    private void StartWizardAttack(double targetX,double targetY,PendingRevealMode mode,bool keepPreparedSpell=false)
    {
        if (!keepPreparedSpell)
            PrepareWizardSpell();

        CurrentWizardAnim = WizardAnimState.Attack;
        _wizardAttackTimer = 0;

        MagicState = ProjectileState.None;
        ExplosionSpellActive = false;
        ExplosionSpellPoints.Clear();

        MagicTargetX = targetX;
        MagicTargetY = targetY;

        _pendingRevealMode = mode;
    }

    private void FireMagic()
    {
        MagicX = Wizard.X;
        MagicY = Wizard.Y;

        double dx = MagicTargetX-MagicX;
        double dy = MagicTargetY-MagicY;

        MagicAngle = Math.Atan2(dy,dx)*180.0/Math.PI;

        MagicState = ProjectileState.Moving;
    }

    private void StartMagicExplosion(double x,double y)
    {
        MagicX = x;
        MagicY = y;
        MagicState = ProjectileState.Exploding;
        _magicExplosionTimer = 0;
    }
    
    private void UpdateMagicSequence(double dt)
    {
        if (ExplosionSpellActive)
        {
            UpdateExplosionSpell(dt);
            return;
        }
        if (_pendingRevealMode==PendingRevealMode.None && CurrentWizardAnim!=WizardAnimState.Attack &&MagicState==ProjectileState.None)
            return;

        if (CurrentWizardAnim==WizardAnimState.Attack)
        {
            _wizardAttackTimer += dt;

            if (_wizardAttackTimer>=WizardAttackDuration)
            {
                CurrentWizardAnim = WizardAnimState.Idle;
                if (CurrentWizardSpell==WizardSpellType.Explosion)
                    StartExplosionSpell(MagicTargetX,MagicTargetY,_pendingRevealMode);
                else
                    FireMagic();
            }

            return;
        }

        if (MagicState==ProjectileState.Moving)
        {
            MoveMagic(dt);

            if (Distance(MagicX,MagicY,MagicTargetX,MagicTargetY)<5)
            {
                MagicX = MagicTargetX;
                MagicY = MagicTargetY;

                if (_pendingRevealMode==PendingRevealMode.HeroSafe)
                {
                    _slashSpellRequested = true;

                    CurrentHeroAnim = _heroRandom.Next(2)==0
                        ? HeroAnimState.Attack1Up
                        : HeroAnimState.Attack2Up;
                }
                else if (_pendingRevealMode==PendingRevealMode.CatSafe || _pendingRevealMode==PendingRevealMode.None)
                {
                    _magicMissRequested = true;
                }
                else
                {
                    _magicHitRequested = true; 
                }

                StartMagicExplosion(MagicX,MagicY);
            }

            return;
        }

        if (MagicState==ProjectileState.Exploding)
        {
            _magicExplosionTimer += dt;

            if (_magicExplosionTimer>=MagicExplosionDuration)
            {
                if (_pendingRevealMode==PendingRevealMode.None)
                {
                    MagicState = ProjectileState.None;
                    CurrentWizardAnim = WizardAnimState.Idle;
                }
                else
                {
                    FinishRevealSequence();
                }
            }
        }
    }
    
    private void MoveMagic(double dt)
    {
        double dx = MagicTargetX-MagicX;
        double dy = MagicTargetY-MagicY;

        double dist = Math.Sqrt(dx*dx+dy*dy);

        if (dist<0.001)
            return;

        double step = MagicSpeed*dt;

        if (step>=dist)
        {
            MagicX = MagicTargetX;
            MagicY = MagicTargetY;
        }
        else
        {
            MagicX += dx/dist*step;
            MagicY += dy/dist*step;
        }
    }

    private void FinishRevealSequence()
    {
        if (_pendingRevealMode==PendingRevealMode.HeroSafe)
        {
            MagicState = ProjectileState.None;
            CurrentWizardAnim = WizardAnimState.Idle;

            Hero.TargetRow = _pendingHeroRow;
            Hero.TargetCol = _pendingHeroCol;
            Hero.IsMoving = true;

            CurrentHeroAnim = GetHeroRunAnimation(_pendingHeroRow,_pendingHeroCol);

            _heroRevealOnArrivalNoMagic = true;

            _pendingRevealMode = PendingRevealMode.None;
            _pendingRevealAgent = null;

            return;
        }
        if (_pendingRevealAgent!=null)
        {
            ResolveReveal(_pendingRevealAgent);

            if (_pendingRevealAgent==Hero)
            {
                if (CurrentHeroAnim==HeroAnimState.RunDown)
                {
                    CurrentHeroAnim = HeroAnimState.IdleDown;
                    _heroIdleDownDelay = true;
                    _heroIdleDownTimer = 0;
                }
                else
                {
                    CurrentHeroAnim = HeroAnimState.IdleUp;
                }
            }
        }

        MagicState = ProjectileState.None;
        CurrentWizardAnim = WizardAnimState.Idle;

        _pendingRevealMode = PendingRevealMode.None;
        _pendingRevealAgent = null;

        _agentMoving = false;
    }

    private void StartExplosionSpell(double x,double y,PendingRevealMode mode)
    {
        MagicTargetX = x;
        MagicTargetY = y;

        ExplosionSpellPoints.Clear();
        ExplosionSpellActive = true;

        _explosionSpellTimer = 0;
        _explosionSpellDelayTimer = 0;
        _explosionSpellRequested = false;
        _explosionSoundStarted = false;
        _pendingRevealMode = mode;

        MagicState = ProjectileState.None;
        CurrentWizardAnim = WizardAnimState.Idle;
    }

    private void UpdateExplosionSpell(double dt)
    {
        if (!ExplosionSpellActive)
            return;

        _explosionSpellTimer += dt;

        if (ExplosionSpellPoints.Count==0 && !_explosionSoundStarted)
        {
            _explosionSpellDelayTimer += dt;

            if (_explosionSpellDelayTimer>=ExplosionCastDelay)
            {
                AddExplosionCross();

                // safety fallback: if target is outside grid or no point was added
                if (ExplosionSpellPoints.Count==0)
                    ExplosionSpellPoints.Add((MagicTargetX,MagicTargetY));

                _explosionSpellRequested = true;
                _explosionSoundStarted = true;
            }

            return;
        }

        if (_explosionSpellTimer>=ExplosionCastDelay+ExplosionTotalDuration)
        {
            ExplosionSpellActive = false;
            ExplosionSpellPoints.Clear();

            if (_pendingRevealMode==PendingRevealMode.CatSafe ||
                _pendingRevealMode==PendingRevealMode.None)
            {
                _pendingRevealMode = PendingRevealMode.None;
                return;
            }

            FinishRevealSequence();
        }
    }
    
    private void AddExplosionCross()
    {
        int centerCol = (int)((MagicTargetX-GridX)/TileSize);
        int centerRow = (int)((MagicTargetY-GridY)/TileSize);

        if (centerRow<0 || centerRow>=GridSize || centerCol<0 || centerCol>=GridSize)
            return;

        int[,] offsets =
        {
            {0,0},
            {-1,0},
            {1,0},
            {0,-1},
            {0,1}
        };

        for (int i=0;i<offsets.GetLength(0);i++)
        {
            int r = centerRow+offsets[i,0];
            int c = centerCol+offsets[i,1];

            if (r<0 || r>=GridSize || c<0 || c>=GridSize)
                continue;

            double x = GridX+c*TileSize+TileSize/2.0;
            double y = GridY+r*TileSize+TileSize/2.0;

            // center must always explode, even if hero/cat is there
            if (i!=0 && IsAgentOnPosition(x,y))
                continue;

            ExplosionSpellPoints.Add((x,y));
        }
    }

    private bool IsAgentOnPosition(double x,double y)
    {
        if (Distance(Hero.X,Hero.Y,x,y)<TileSize/2.0)
            return true;

        foreach (var cat in Cats)
            if (cat.IsAlive && Distance(cat.X,cat.Y,x,y)<TileSize/2.0)
                return true;

        return false;
    }
    
    private double Clamp(double v,double min,double max)
    {
        if (v<min) return min;
        if (v>max) return max;
        return v;
    }
}