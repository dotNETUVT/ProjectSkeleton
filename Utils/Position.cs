using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheAdventure.Utils
{
    public struct Position // structura pentru pozitie 
        // Pozitie pe Grid/Mapa intr-un context pentru un Joc 2D
    { // 2 argumente X si Y ambele int 
        public int X;
        public int Y;

        public Position(int x, int y) // constructor pentru Position 
        {
            X = x; // cu X 
            Y = y; // Cu Y
        }
    }
}
