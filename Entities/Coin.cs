using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheAdventure.Entities;

public class Coin // Clasa pentru moneda  (adica obiectele colectate )
{
    public int X { get; set; } // pozitia pe axa X in grid (pe mapa)
    public int Y { get; set; } // pozitia pe axa Y in grid (pe mapa)
    public bool Collected { get; set; }

    public Coin(int x, int y)
    {   // Inatializam moneda pe o pozitie data (X,Y) 
        X = x;
        Y = y;
        Collected = false; // inseamna ca moneda nu e colectata de la inceput 
    }
}