using Silk.NET.SDL;
using TheAdventure.Game;
using TheAdventure;

unsafe
{
    var ctx = new TheAdventure.SdlContext();
    var sdl = new Sdl(ctx);

    sdl.Init(Sdl.InitVideo);

    var window = (Window*)sdl.CreateWindow(
        "Coin Collector",
        Sdl.WindowposCentered,
        Sdl.WindowposCentered,
        800,
        600,
        (uint)WindowFlags.Shown
    );

    var renderer = (Renderer*)sdl.CreateRenderer(
        window,
        -1,
        (uint)RendererFlags.Accelerated
    );


    

    /// Variabila pentru numarul total de monede 
    /// Variabila pentru limita de timp 
    int totalCoins;
    int timeLimit;
    /// Aici desenam meniul cu Console.WriteLine 
    Console.WriteLine("=== COIN COLLECTOR ===");
    Console.WriteLine();
    Console.WriteLine("1. Easy"); // Usor 
    Console.WriteLine("2. Medium"); // Mediu 
    Console.WriteLine("3. Hard"); // Greu 
    Console.WriteLine("4. Custom"); // Varianta 4 poentru alegerea dificultatii (adica alege jucatorul totalCoins si timeLimit )
    Console.WriteLine();

    Console.Write("Choose difficulty: ");




    /// Citim de la tastatura alegerea jucatorului 
    string? choice = Console.ReadLine();

    // Folosim switch pentru a verifica inputul 
    switch (choice)
    {    /// Setam numarul de monede si TimpLimita pentru fiecare caz 
        case "1":
            totalCoins = 5;
            timeLimit = 60;
            break;
        /// Setam numarul de monede si TimpLimita pentru fiecare caz 
        case "2":
            totalCoins = 10;
            timeLimit = 45;
            break;
        /// Setam numarul de monede si TimpLimita pentru fiecare caz 
        case "3":
            totalCoins = 20;
            timeLimit = 30;
            break;
        /// Setam numarul de monede si TimpLimita pentru fiecare caz 
        case "4":
            Console.Write("Number of coins: "); // Cerem introducerera Numarului de monede 
            totalCoins = int.Parse(Console.ReadLine()!); // variabila totalCoins ia valoea introdusa 

            Console.Write("Time limit (seconds): "); // Cerem introducerera limitei de timp in secunde 
            timeLimit = int.Parse(Console.ReadLine()!); // variabila timeLimit ia valoea introdusa 
            break;

        default: /// Daca se introduce ceva gresit il pune direct pe modul usor  
            Console.WriteLine("Invalid option. Starting Easy.");

            totalCoins = 5; // din nou variabilele iau valori
            timeLimit = 60; // la fel si aici
            break;
    }


    var game = new Game(totalCoins, timeLimit); // Incepem un nou joc cu Variabilele (totalCouns si timeLimit )

    Event ev = default;
    bool running = true;

    while (running) // ca titmp ruleaza 
    {
        while (sdl.PollEvent(ref ev) != 0) // ia toate evenimentele 
        {
            if (ev.Type == (uint)EventType.Quit)
                running = false;

            if (game.IsFinished()) // Daca jocul s-a terminat
            {
                if (ev.Type == (uint)EventType.Keydown)
                {
                    if ((int)ev.Key.Keysym.Scancode == 21) // daca apesi tasta R incepi alt joc 
                     {
                        game = new Game(totalCoins, timeLimit); // aici incepi alt joc 
                    }
                }
            }
            else// else pentru daca jocul s-a terminat... adica daca jocul continua 
            {
                game.HandleInput(ev); // continua jocul 
            }
        }

        
        sdl.SetWindowTitle( window, game.GetWindowTitle()); // actualizam in timp real bara de sus 

        game.Render(sdl, renderer);
    }

    sdl.DestroyRenderer(renderer); // Distruge renderul
    sdl.DestroyWindow(window); // Inchide fereasta ca nu mai avem treaba cu ea 
    sdl.Quit(); // opreste sdl

    ctx.Dispose();
}