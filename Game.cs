using Silk.NET.SDL;

namespace TheAdventure;

public enum GameMode
{
    Menu,
    Playing,
    LevelUp,
    GameOver,
    Win
}

public sealed class Game
{
    private readonly int width;
    private readonly int height;
    private readonly Random random = new();
    private readonly SaveStore<SaveData> store = new("save.json");
    private readonly List<Enemy> enemies = new();
    private readonly List<Shot> shots = new();
    private readonly List<Orb> orbs = new();
    private readonly SaveData save;

    private Player? player;
    private GameMode mode = GameMode.Menu;
    private double spawnTimer;
    private double survived;
    private double messageTimer;
    private double hitEffect;
    private int kills;
    private bool scoreSaved;
    private string message = "PRESS 1 ARAGORN OR 2 GANDALF";
    private Vec attackDir = new(1, 0);

    public Game(int width, int height)
    {
        this.width = width;
        this.height = height;
        save = store.Load();
        ShowMenuText();
    }

    public void OnKeyDown(KeyCode key)
    {
        if (mode == GameMode.Menu)
        {
            if (key == KeyCode.One)
            {
                Start(HeroKind.Aragorn);
            }
            else if (key == KeyCode.Two)
            {
                Start(HeroKind.Gandalf);
            }
        }
        else if (mode == GameMode.LevelUp)
        {
            Upgrade(key);
        }
        else if (mode is GameMode.GameOver or GameMode.Win)
        {
            if (key == KeyCode.R)
            {
                mode = GameMode.Menu;
                ShowMenuText();
            }
        }
    }

    public void OnMouseDown(MouseButton button, int mouseX, int mouseY)
    {
        if (button != MouseButton.Primary || mode != GameMode.Playing || player == null)
        {
            return;
        }

        ClickAttack(new Vec(mouseX, mouseY));
    }

    public void Update(double dt, ReadOnlySpan<byte> keys)
    {
        if (dt > 0.05)
        {
            dt = 0.05;
        }

        if (messageTimer > 0)
        {
            messageTimer -= dt;
        }

        if (hitEffect > 0)
        {
            hitEffect -= dt;
        }

        if (mode != GameMode.Playing || player == null)
        {
            return;
        }

        survived += dt;
        player.AttackTimer = Math.Max(0, player.AttackTimer - dt);
        var dir = GetMove(keys);
        player.Move(dir, dt, width, height);

        Spawn(dt);
        UpdateEnemies(dt);
        UpdateShots(dt);
        PickOrbs();

        if (player.IsDead)
        {
            Finish(GameMode.GameOver);
        }
        else if (player.Level >= 8 || survived >= 90)
        {
            Finish(GameMode.Win);
        }
    }

    public unsafe void Render(Sdl sdl, Renderer* renderer)
    {
        sdl.SetRenderDrawColor(renderer, 18, 20, 23, 255);
        sdl.RenderClear(renderer);

        switch (mode)
        {
            case GameMode.Menu:
                RenderMenu(sdl, renderer);
                break;
            case GameMode.Playing:
            case GameMode.LevelUp:
                RenderGame(sdl, renderer);
                if (mode == GameMode.LevelUp)
                {
                    RenderLevelUp(sdl, renderer);
                }
                break;
            case GameMode.GameOver:
                RenderEnd(sdl, renderer, false);
                break;
            case GameMode.Win:
                RenderEnd(sdl, renderer, true);
                break;
        }

        sdl.RenderPresent(renderer);
    }

    private void Start(HeroKind kind)
    {
        player = new Player(kind, new Vec(width / 2.0, height / 2.0));
        enemies.Clear();
        shots.Clear();
        orbs.Clear();
        survived = 0;
        kills = 0;
        spawnTimer = 0.3;
        scoreSaved = false;
        mode = GameMode.Playing;
        SetMessage($"SELECTED {player.Name.ToUpperInvariant()} - LEFT CLICK TO ATTACK", 5);

        Console.Clear();
        Console.WriteLine($"Selected {player.Name}");
        Console.WriteLine("Move: WASD or arrows");
        Console.WriteLine("Attack: left mouse click");
        Console.WriteLine("Survive 90 seconds or reach level 8.");
    }

    private void ShowMenuText()
    {
        Console.Clear();
        Console.WriteLine("Survival in Middle-earth");
        Console.WriteLine("Press 1 - Aragorn: warrior, more HP, melee sword click attack");
        Console.WriteLine("Press 2 - Gandalf: mage, less HP, ranged click attack");
        Console.WriteLine($"High score: {save.HighScore} with {save.BestHero}");
    }

    private Vec GetMove(ReadOnlySpan<byte> keys)
    {
        var x = 0.0;
        var y = 0.0;

        if (Down(keys, KeyCode.A) || Down(keys, KeyCode.Left) || Down(keys, KeyCode.Q))
        {
            x -= 1;
        }

        if (Down(keys, KeyCode.D) || Down(keys, KeyCode.Right) || Down(keys, KeyCode.E))
        {
            x += 1;
        }

        if (Down(keys, KeyCode.W) || Down(keys, KeyCode.Up) || Down(keys, KeyCode.Q) || Down(keys, KeyCode.E))
        {
            y -= 1;
        }

        if (Down(keys, KeyCode.S) || Down(keys, KeyCode.Down))
        {
            y += 1;
        }

        return new Vec(x, y);
    }

    private static bool Down(ReadOnlySpan<byte> keys, KeyCode key)
    {
        return keys[(int)key] > 0;
    }

    private void Spawn(double dt)
    {
        spawnTimer -= dt;
        if (spawnTimer > 0)
        {
            return;
        }

        var wait = 0.95 - survived / 180.0;
        spawnTimer = Math.Max(0.22, wait);

        var side = random.Next(4);
        var x = side switch
        {
            0 => -25,
            1 => width + 25,
            _ => random.Next(0, width)
        };
        var y = side switch
        {
            2 => -25,
            3 => height + 25,
            _ => random.Next(55, height)
        };

        var roll = random.NextDouble();
        Enemy enemy = (roll, survived) switch
        {
            (> 0.92, > 35) => new Troll(new Vec(x, y)),
            (> 0.65, > 12) => new UrukHai(new Vec(x, y)),
            _ => new Orc(new Vec(x, y))
        };

        enemies.Add(enemy);
    }

    private void UpdateEnemies(double dt)
    {
        var p = player;
        if (p == null)
        {
            return;
        }

        foreach (var enemy in enemies)
        {
            enemy.Update(p.Pos, dt);
            if (enemy.Pos.Distance(p.Pos) < enemy.Size + p.Size)
            {
                p.TakeDamage(enemy.Damage * dt);
            }
        }
    }

    private void ClickAttack(Vec mousePos)
    {
        var p = player;
        if (p == null)
        {
            return;
        }

        if (p.AttackTimer > 0)
        {
            return;
        }

        var dir = (mousePos - p.Pos).Normalized();
        if (dir.Length() <= 0.001)
        {
            dir = p.Facing;
        }

        attackDir = dir;
        hitEffect = 0.12;
        p.AttackTimer = p.Cooldown;

        if (p.IsRanged)
        {
            shots.Add(new Shot(p.Pos + dir * 22, dir, p.Damage));
            SetMessage($"GANDALF CASTS BOLT DMG {(int)p.Damage}", 1.4);
        }
        else
        {
            var hit = enemies
                .Where(e => !e.IsDead && e.Pos.Distance(p.Pos) <= p.AttackRange)
                .Where(e => IsInFront(p.Pos, dir, e.Pos))
                .Take(5)
                .ToList();

            foreach (var enemy in hit)
            {
                enemy.TakeDamage(p.Damage);
            }

            SetMessage(hit.Count > 0 ? $"ARAGORN SWORD HIT {hit.Count} DMG {(int)p.Damage}" : "ARAGORN SWORD MISSED", 1.4);
            ClearDeadEnemies();
        }
    }

    private static bool IsInFront(Vec start, Vec dir, Vec target)
    {
        var toEnemy = (target - start).Normalized();
        return dir.Dot(toEnemy) > 0.15;
    }

    private void UpdateShots(double dt)
    {
        foreach (var shot in shots)
        {
            shot.Update(dt);
            foreach (var enemy in enemies)
            {
                if (enemy.IsDead || shot.Dead)
                {
                    continue;
                }

                if (shot.Pos.Distance(enemy.Pos) < shot.Size + enemy.Size)
                {
                    enemy.TakeDamage(shot.Damage);
                    shot.Dead = true;
                    SetMessage($"BOLT HIT {enemy.Name} DMG {(int)shot.Damage}", 0.8);
                }
            }
        }

        shots.RemoveAll(s => s.Dead || s.Pos.X < -50 || s.Pos.X > width + 50 || s.Pos.Y < -50 || s.Pos.Y > height + 50);
        ClearDeadEnemies();
    }

    private void ClearDeadEnemies()
    {
        var dead = enemies.Where(e => e.IsDead).ToList();
        foreach (var enemy in dead)
        {
            kills++;
            orbs.Add(new Orb(enemy.Pos, enemy.XpValue));
        }

        enemies.RemoveAll(e => e.IsDead);
    }

    private void PickOrbs()
    {
        var p = player;
        if (p == null)
        {
            return;
        }

        for (var i = orbs.Count - 1; i >= 0; i--)
        {
            if (orbs[i].Pos.Distance(p.Pos) < p.Size + 18)
            {
                var levelUp = p.AddXp(orbs[i].Value);
                orbs.RemoveAt(i);

                if (levelUp)
                {
                    mode = GameMode.LevelUp;
                    SetMessage($"LEVEL {p.Level} - PICK BONUS", 10);
                    Console.WriteLine($"Level {p.Level}! Choose upgrade: 1 damage, 2 health, 3 speed/attack rate");
                    break;
                }
            }
        }
    }

    private void Upgrade(KeyCode key)
    {
        if (player == null)
        {
            return;
        }

        string picked;
        if (key == KeyCode.One)
        {
            picked = player.UpgradeDamage();
        }
        else if (key == KeyCode.Two)
        {
            picked = player.UpgradeHealth();
        }
        else if (key == KeyCode.Three)
        {
            picked = player.UpgradeSpeed();
        }
        else
        {
            return;
        }

        SetMessage(picked, 3);
        Console.WriteLine($"Upgrade picked: {picked}");
        mode = GameMode.Playing;
    }

    private void Finish(GameMode endMode)
    {
        mode = endMode;
        SaveResult();
    }

    private void SaveResult()
    {
        if (scoreSaved || player == null)
        {
            return;
        }

        scoreSaved = true;
        var score = kills * 30 + player.Level * 100 + (int)survived;
        if (score > save.HighScore)
        {
            save.HighScore = score;
            save.BestHero = player.Name;
            store.Save(save);
        }

        Console.WriteLine(mode == GameMode.Win ? "You survived." : "You died.");
        Console.WriteLine($"Score: {score}  Kills: {kills}  Time: {(int)survived}s  Level: {player.Level}");
        Console.WriteLine("Press R to return to menu, or Escape to quit.");
    }

    private void SetMessage(string text, double seconds)
    {
        message = text;
        messageTimer = seconds;
        Console.WriteLine(text);
    }

    private unsafe void RenderMenu(Sdl sdl, Renderer* renderer)
    {
        TextDraw.Write(sdl, renderer, "SURVIVAL IN MIDDLE EARTH", 80, 45, 3, 230, 220, 150);
        TextDraw.Write(sdl, renderer, "PICK YOUR HERO", 250, 90, 2, 220, 220, 220);

        Box(sdl, renderer, 70, 130, 295, 505, 42, 82, 128);
        Box(sdl, renderer, 435, 130, 295, 505, 92, 72, 128);

        TextDraw.Write(sdl, renderer, "1 ARAGORN", 105, 155, 3, 230, 230, 230);
        TextDraw.Write(sdl, renderer, "WARRIOR", 140, 205, 2, 230, 220, 190);
        TextDraw.Write(sdl, renderer, "MORE HP", 140, 235, 2, 230, 220, 190);
        TextDraw.Write(sdl, renderer, "MELEE SWORD", 105, 265, 2, 230, 220, 190);
        DrawAragorn(sdl, renderer, new Vec(218, 390), new Vec(1, 0), false);
        TextDraw.Write(sdl, renderer, "CLICK CLOSE", 118, 515, 2, 220, 220, 220);

        TextDraw.Write(sdl, renderer, "2 GANDALF", 470, 155, 3, 230, 230, 255);
        TextDraw.Write(sdl, renderer, "MAGE", 535, 205, 2, 230, 220, 255);
        TextDraw.Write(sdl, renderer, "LOWER HP", 505, 235, 2, 230, 220, 255);
        TextDraw.Write(sdl, renderer, "RANGED MAGIC", 470, 265, 2, 230, 220, 255);
        DrawGandalf(sdl, renderer, new Vec(585, 390), new Vec(1, 0), false);
        TextDraw.Write(sdl, renderer, "CLICK FAR", 512, 515, 2, 220, 220, 220);

        TextDraw.Write(sdl, renderer, $"HIGH SCORE {save.HighScore}", 105, 660, 2, 230, 190, 70);
        TextDraw.Write(sdl, renderer, $"BEST {save.BestHero}", 105, 690, 2, 230, 190, 70);
    }

    private unsafe void RenderGame(Sdl sdl, Renderer* renderer)
    {
        var p = player;
        if (p == null)
        {
            return;
        }

        Box(sdl, renderer, 0, 0, width, 44, 28, 31, 36);
        Bar(sdl, renderer, 45, 10, 190, 12, p.Hp / p.MaxHp, 180, 40, 45);
        Bar(sdl, renderer, 285, 10, 160, 12, p.Xp / (double)p.NextXp, 70, 170, 80);
        Bar(sdl, renderer, 515, 10, 160, 12, survived / 90.0, 210, 180, 70);
        TextDraw.Write(sdl, renderer, "HP", 12, 8, 2, 230, 230, 230);
        TextDraw.Write(sdl, renderer, "XP", 250, 8, 2, 230, 230, 230);
        TextDraw.Write(sdl, renderer, "TIME", 455, 8, 2, 230, 230, 230);
        TextDraw.Write(sdl, renderer, p.Name.ToUpperInvariant(), 690, 8, 2, 230, 230, 230);
        TextDraw.Write(sdl, renderer, $"LV {p.Level} K {kills}", 12, 28, 1, 210, 210, 210);
        TextDraw.Write(sdl, renderer, $"DMG {(int)p.Damage} CD {p.Cooldown:0.00}", 110, 28, 1, 210, 210, 210);
        TextDraw.Write(sdl, renderer, "LEFT CLICK ATTACK", 600, 28, 1, 210, 210, 210);

        foreach (var orb in orbs)
        {
            CenterBox(sdl, renderer, orb.Pos, orb.Size, 80, 210, 90);
        }

        foreach (var shot in shots)
        {
            CenterBox(sdl, renderer, shot.Pos, shot.Size, 170, 210, 255);
        }

        foreach (var enemy in enemies)
        {
            DrawEnemy(sdl, renderer, enemy);
        }

        if (p.Kind == HeroKind.Aragorn)
        {
            DrawAragorn(sdl, renderer, p.Pos, p.Facing, true);
        }
        else
        {
            DrawGandalf(sdl, renderer, p.Pos, p.Facing, true);
        }

        if (hitEffect > 0)
        {
            DrawAttackEffect(sdl, renderer, p);
        }

        if (messageTimer > 0)
        {
            Box(sdl, renderer, 90, 742, 620, 34, 25, 25, 32);
            TextDraw.Write(sdl, renderer, message, 110, 752, 2, 240, 230, 160);
        }
    }

    private unsafe void DrawEnemy(Sdl sdl, Renderer* renderer, Enemy enemy)
    {
        var color = enemy switch
        {
            Troll => (r: 128, g: 70, b: 45),
            UrukHai => (r: 170, g: 45, b: 35),
            Orc => (r: 120, g: 95, b: 50),
            _ => (r: 180, g: 30, b: 30)
        };

        CenterBox(sdl, renderer, enemy.Pos, enemy.Size, color.r, color.g, color.b);
        CenterBox(sdl, renderer, new Vec(enemy.Pos.X, enemy.Pos.Y - enemy.Size / 2.0), enemy.Size / 3, 55, 35, 25);
        Bar(sdl, renderer, (int)enemy.Pos.X - enemy.Size, (int)enemy.Pos.Y - enemy.Size - 12, enemy.Size * 2, 4, enemy.Hp / enemy.MaxHp, 200, 40, 40);
        TextDraw.Write(sdl, renderer, ((int)Math.Ceiling(enemy.Hp)).ToString(), (int)enemy.Pos.X - 10, (int)enemy.Pos.Y - enemy.Size - 25, 1, 230, 230, 230);
    }

    private unsafe void DrawAragorn(Sdl sdl, Renderer* renderer, Vec pos, Vec facing, bool withSword)
    {
        var f = facing.Normalized();
        var back = pos - f * 16;
        var head = pos + f * 16;
        Box(sdl, renderer, (int)back.X - 13, (int)back.Y - 13, 26, 26, 45, 80, 55);
        CenterBox(sdl, renderer, pos, 16, 75, 105, 70);
        CenterBox(sdl, renderer, head, 8, 215, 170, 120);
        Box(sdl, renderer, (int)head.X - 11, (int)head.Y - 12, 22, 8, 55, 35, 25);
        Box(sdl, renderer, (int)pos.X - 20, (int)pos.Y + 12, 40, 8, 60, 45, 30);

        if (withSword)
        {
            var start = pos + f * 18;
            var end = pos + f * 48;
            LineThick(sdl, renderer, start, end, 220, 220, 230);
        }
    }

    private unsafe void DrawGandalf(Sdl sdl, Renderer* renderer, Vec pos, Vec facing, bool withStaff)
    {
        var f = facing.Normalized();
        var head = pos + f * 15;
        CenterBox(sdl, renderer, pos, 15, 120, 120, 150);
        Box(sdl, renderer, (int)pos.X - 16, (int)pos.Y + 8, 32, 18, 95, 95, 125);
        CenterBox(sdl, renderer, head, 8, 225, 200, 165);
        Box(sdl, renderer, (int)head.X - 5, (int)head.Y + 6, 10, 16, 230, 230, 230);
        Box(sdl, renderer, (int)head.X - 13, (int)head.Y - 13, 26, 7, 160, 160, 190);
        Box(sdl, renderer, (int)head.X - 6, (int)head.Y - 26, 12, 15, 160, 160, 190);

        if (withStaff)
        {
            var staffBase = pos + new Vec(-f.Y, f.X) * 18;
            var staffEnd = staffBase + f * 50;
            LineThick(sdl, renderer, staffBase, staffEnd, 140, 95, 50);
            CenterBox(sdl, renderer, staffEnd, 5, 180, 210, 255);
        }
    }

    private unsafe void DrawAttackEffect(Sdl sdl, Renderer* renderer, Player p)
    {
        if (p.IsRanged)
        {
            return;
        }

        var start = p.Pos + attackDir * 25;
        var end = p.Pos + attackDir * 75;
        LineThick(sdl, renderer, start, end, 255, 245, 160);
        CenterBox(sdl, renderer, end, 5, 255, 245, 160);
    }

    private unsafe void RenderLevelUp(Sdl sdl, Renderer* renderer)
    {
        Box(sdl, renderer, 90, 230, 620, 250, 30, 30, 40);
        TextDraw.Write(sdl, renderer, "LEVEL UP PICK BONUS", 155, 255, 3, 235, 225, 150);

        Box(sdl, renderer, 125, 330, 160, 90, 170, 60, 60);
        Box(sdl, renderer, 320, 330, 160, 90, 60, 160, 80);
        Box(sdl, renderer, 515, 330, 160, 90, 70, 110, 180);

        TextDraw.Write(sdl, renderer, "1 DAMAGE", 145, 350, 2, 240, 240, 240);
        TextDraw.Write(sdl, renderer, "+DMG", 170, 385, 2, 240, 230, 200);
        TextDraw.Write(sdl, renderer, "2 HEALTH", 340, 350, 2, 240, 240, 240);
        TextDraw.Write(sdl, renderer, "+HP", 375, 385, 2, 240, 230, 200);
        TextDraw.Write(sdl, renderer, "3 SPEED", 540, 350, 2, 240, 240, 240);
        TextDraw.Write(sdl, renderer, "+RATE", 555, 385, 2, 240, 230, 200);
    }

    private unsafe void RenderEnd(Sdl sdl, Renderer* renderer, bool win)
    {
        var p = player;
        var score = p == null ? 0 : kills * 30 + p.Level * 100 + (int)survived;

        if (win)
        {
            Box(sdl, renderer, 120, 190, 560, 350, 45, 100, 55);
            TextDraw.Write(sdl, renderer, "YOU WIN", 270, 230, 4, 230, 230, 170);
        }
        else
        {
            Box(sdl, renderer, 120, 190, 560, 350, 100, 42, 42);
            TextDraw.Write(sdl, renderer, "GAME OVER", 230, 230, 4, 230, 230, 230);
        }

        TextDraw.Write(sdl, renderer, $"SCORE {score}", 250, 330, 3, 230, 220, 170);
        TextDraw.Write(sdl, renderer, $"KILLS {kills}  TIME {(int)survived}", 215, 385, 2, 230, 230, 230);
        TextDraw.Write(sdl, renderer, "PRESS R FOR MENU", 215, 450, 2, 230, 230, 230);
    }

    private unsafe void Bar(Sdl sdl, Renderer* renderer, int x, int y, int w, int h, double value, int r, int g, int b)
    {
        Box(sdl, renderer, x, y, w, h, 55, 55, 55);
        var real = (int)(Math.Clamp(value, 0, 1) * w);
        Box(sdl, renderer, x, y, real, h, r, g, b);
    }

    private unsafe void CenterBox(Sdl sdl, Renderer* renderer, Vec pos, int size, int r, int g, int b)
    {
        Box(sdl, renderer, (int)pos.X - size, (int)pos.Y - size, size * 2, size * 2, r, g, b);
    }

    private unsafe void LineThick(Sdl sdl, Renderer* renderer, Vec start, Vec end, int r, int g, int b)
    {
        sdl.SetRenderDrawColor(renderer, (byte)r, (byte)g, (byte)b, 255);
        for (var off = -2; off <= 2; off++)
        {
            sdl.RenderDrawLine(renderer, (int)start.X + off, (int)start.Y, (int)end.X + off, (int)end.Y);
            sdl.RenderDrawLine(renderer, (int)start.X, (int)start.Y + off, (int)end.X, (int)end.Y + off);
        }
    }

    private unsafe void Box(Sdl sdl, Renderer* renderer, int x, int y, int w, int h, int r, int g, int b)
    {
        if (w <= 0 || h <= 0)
        {
            return;
        }

        var x1 = Math.Clamp(x, 0, width - 1);
        var x2 = Math.Clamp(x + w - 1, 0, width - 1);
        var y1 = Math.Clamp(y, 0, height - 1);
        var y2 = Math.Clamp(y + h - 1, 0, height - 1);

        sdl.SetRenderDrawColor(renderer, (byte)r, (byte)g, (byte)b, 255);
        for (var yy = y1; yy <= y2; yy++)
        {
            sdl.RenderDrawLine(renderer, x1, yy, x2, yy);
        }
    }
}
