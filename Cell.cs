using System;
using System.Collections.Generic;
using System.Text;

namespace TheAdventure
{
    public class Cell
    {
        public bool IsMine { get; set; } = false;
        public bool IsRevealed { get; set; } = false;
        public bool HasFlag { get; set; } = false;
        public int NearMines  { get; set; } = 0;

    }
}
