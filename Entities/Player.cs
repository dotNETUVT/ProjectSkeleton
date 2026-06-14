using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheAdventure.Utils;
using TheAdventure.World;

namespace TheAdventure.Entities
{
    public class Player // clasa pentru Jucator 
    {
        public Position Pos; // pozitia curenta a player-ului pe harta (X, Y pe grid)

        public Player(int x, int y) 
        {
            Pos = new Position(x, y); // initializam player-ul la o pozitie de start
        }

        public void Move(int dx, int dy, Map map) // Functie de miscare pentru jucator 
        {
            var newPos = new Position(Pos.X + dx, Pos.Y + dy); // calculam noua pozitie 

            if (!map.IsWall(newPos.X, newPos.Y)) //Verificam prin functia IsWall daca nu e perete unde ajungem 
            {
                Pos = newPos; // daca nu e perete , avem o noua locatie 
            }
        }
    }
}
