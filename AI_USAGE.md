USED TOOLS

    For this project I used "Gemini 3.5 Flash" and "Claude Haiku 4.5".


HOW THE TOOLS WERE USED

    I used these tools mostly to clarify some doubts I had regarding the logic of the program (f.e. to calculate the limits of the map to develop the collisions), some functions of some libraries I was not familiar with (f.e. the ones I used in InputLogic.cs to safely read and process keyboard events using the Silk.NET.SDL structures) and also to write the codes of the colors in the GameRenderer.


CODE GENERATED ENTIRELY BY AI 

    ScoreWindow.cs (the entire class)


    In Program.cs (line 62 and lines 99-110) ->

        //AI-generated
        bool gameWasOver = false;
        //AI-generated

         //AI-generated
        if ((gameLogic.CurrentState == GameState.GameOver || gameLogic.CurrentState == GameState.Victory) && !gameWasOver)
        {
            gameWasOver = true;
            bool isVictory = gameLogic.CurrentState == GameState.Victory;

            using ScoreWindow scoreWindow = new ScoreWindow(sdl, gameLogic.Score, gameLogic.BestScore, isVictory);
            scoreWindow.Show();

            timeSinceLastUpdate = 0f;
            timer.Restart();
            gameLogic.RestartGame(); 
        }
        //AI-generated



