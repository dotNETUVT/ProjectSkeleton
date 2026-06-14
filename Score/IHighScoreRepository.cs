using System;
using System.Collections.Generic;
using System.Text;

namespace TheAdventure.Score;

public interface IHighScoreRepository
{
    int Load();
    void Save(int score);
}