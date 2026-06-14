using Silk.NET.SDL;
using TheAdventure.Entities;
using TheAdventure.World;
using Silk.NET.Maths;
using System.Collections.Generic;

namespace TheAdventure.Game
{
    public class Game // Clasa pentru joc 
    {   
        //Lista de atribute 

        private Player player; // Variabila de tip Player ... adica jucatorul 
        private Map map; // Variabila de tip Map ... adica harta  
        private List<Coin> coins = new(); // Lista pentru retinerea pozitiilor monedelor 
        private int score = 0; // Variabila pentru scor 
        private int totalCoins;  // Variabila pentru numarul de monede 
        private int highScore = 0; // Variabila pentru Scor (care se va salva )
        private DateTime startTime; // Timp 
        private int timeLimitSeconds = 30; // Variabila pentru limita de timp pe care jucatorul o are 
        private bool gameWon = false; // Variabila pentru verificare daca jocul a fost castigat 
        private bool gameOver = false; // Variabila pentru verificare daca jocul a fost pierdut 
        private const int TileSize = 32;
        



        public bool IsFinished() // Functie daca jocul s-a terminat si returneaza una din cele 2 posibilitati
        {
            return gameWon || gameOver;
        }

        public Game(int totalCoins, int timeLimit) // Constructor pentru Game cu 2 atribute ( totalCoins si timeLimit )
        {
            this.totalCoins = totalCoins;
            this.timeLimitSeconds = timeLimit;

            player = new Player(2, 2);
            map = new Map();

            LoadHighScore();

            startTime = DateTime.Now;

            SpawnCoins();
        }


        private void UpdateTimer()  /// Aceasta functie calculeaza trecerea timpului 
        {
            if (gameWon || gameOver)
                return;

            double elapsed =
                (DateTime.Now - startTime).TotalSeconds;

            if (elapsed >= timeLimitSeconds) /// Si opreste jocul daca timpul s-a scurt 
            {
                gameOver = true;

                Console.WriteLine("GAME OVER!"); // Scrie mesajul de Game Over
            }
        }

        private void SaveGameResult() // Aceasta functie salveaza rezultatul jocului in fisierul highscore.txt 
        {
            double elapsed =
                (DateTime.Now - startTime).TotalSeconds;

            string line =
                $"Score: {score} | Time: {(int)elapsed} sec | {DateTime.Now}"; // aici creeaza stringul la ce sa dea append mai tarziu 
            ///( Scorul , timp trecut, si data cand s-a jucat )

            File.AppendAllText( "highscore.txt",line + Environment.NewLine ); // Da append in highscore.txt 
        }

       

        private void LoadHighScore() //// Aici Verificam daca fisierul de highscore exista pe disk
        {
            if (File.Exists("highscore.txt"))
            {
                string text = File.ReadAllText("highscore.txt");

                if (int.TryParse(text, out int scoreValue))
                {
                    highScore = scoreValue;
                }
            }
        }





        /// Functie care face sa apare monede pe grid 
        private void SpawnCoins()
        {
            var rnd = new Random();

            for (int i = 0; i < totalCoins; i++)
            {
                int x, y; do
                {
                    x = rnd.Next(0, Map.Size);
                    y = rnd.Next(0, Map.Size);
                }
                while (map.IsWall(x, y));
                coins.Add(new Coin(x, y));
            }
        }

        
        public void HandleInput(Event ev)
        {


            /// Daca jocul s-a terminat(win sau lose), ignoram orice input
            /// Practic blocam controlul player-ului
            if (gameWon || gameOver)
            {
                return;
            }

            if (ev.Type != (uint)EventType.Keydown)
                return;

            var key = ev.Key.Keysym.Scancode; // Vedem ce tasta e apasata 

            if ((int)key == 4)   // Aici merge la stanga  - adica Tasta A 
                player.Move(-1, 0, map);

            if ((int)key == 22)  // Aici mergem in sus - adica Tasta S
                player.Move(0, -1, map);

            if ((int)key == 7)   // Aici mergem la dreapta - adica Tasta D
                player.Move(1, 0, map);

            if ((int)key == 27)  // Aici merhem in jos - adica Tasta X
                player.Move(0, 1, map);

            CheckCoinCollection();
        }

        
        private void CheckCoinCollection() // Aici verificam daca o moneda a fost luata 
        {
            foreach (var coin in coins)
            {
                if (!coin.Collected && coin.X == player.Pos.X && coin.Y == player.Pos.Y) // verificam daca pozitia de pe grid pentru moneda si jucator concide
                {
                    coin.Collected = true; // daca coincide , moneda a fost luata 
                    score++; // scorul ctesre 
                    if (score == totalCoins) // verificam daca scorul e cel necesar 
                    {
                        gameWon = true; // daca e jocul se terminat  

                        SaveGameResult(); // salvam rezultatele 

                        Console.WriteLine("YOU WIN!"); // Scrie pe ecran 
                    }
                }
            }
        }


        public string GetWindowTitle()
        {
            int remaining = timeLimitSeconds - (int)(DateTime.Now - startTime).TotalSeconds;

            if (remaining < 0) remaining = 0;

            return $"Coin Collector | Score: {score} | HighScore: {highScore} | Time: {remaining}";
        }



       
       
        public unsafe void Render(Sdl sdl, Renderer* renderer)
        {
            UpdateTimer();

            // background
            sdl.SetRenderDrawColor(renderer, 20, 20, 20, 255);
            sdl.RenderClear(renderer);


            // draw map (walls)
            for (int x = 0; x < Map.Size; x++)
            {
                for (int y = 0; y < Map.Size; y++)
                {
                    if (map.IsWall(x, y))
                    {
                        sdl.SetRenderDrawColor(renderer, 120, 120, 120, 255);
                        DrawTile(sdl, renderer, x, y);
                    }
                }
            }

            // draw coins
            sdl.SetRenderDrawColor(renderer, 255, 215, 0, 255);

            foreach (var coin in coins)
            {
                if (!coin.Collected)
                {
                    DrawTile(sdl, renderer, coin.X, coin.Y);
                }
            }

            // draw player
            sdl.SetRenderDrawColor(renderer, 0, 255, 0, 255);
            DrawTile(sdl, renderer, player.Pos.X, player.Pos.Y);

            sdl.RenderPresent(renderer);
        }

        // ---------------- DRAW TILE ----------------
        private unsafe void DrawTile(Sdl sdl, Renderer* renderer, int x, int y)
        {
            Rectangle<int> rect = new Rectangle<int>(
                x * TileSize,
                y * TileSize,
                TileSize,
                TileSize
            );

            sdl.RenderFillRect(renderer, &rect);
        }
    }
}