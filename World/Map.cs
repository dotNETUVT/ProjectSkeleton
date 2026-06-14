using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheAdventure.World
{
    public class Map // Clasa pentru Harta / Grid / Mapa  sau cum ii mai zicem 
    {
        private readonly int[,] grid;

        public const int Size = 20; // Dimensiunea hartii (20x20)


        // Valorea 1 corespunde peretelui si valoiarea 0 corespunde spatiului liber unde player-ul se poate deplasa
        public Map()
        {
            grid = new int[Size, Size]; // Harta noua de dimensiune Size x Size

            // Aici construim peretii hartii ca jucatorul sa nu poata iesii  din harta 
            for (int i = 0; i < Size; i++) // parcurgem pana la Size (20)
            {
                grid[i, 0] = 1; // Partea de jos 
                grid[i, Size - 1] = 1; // Partea de sus 
                grid[0, i] = 1; // Partea de stanga 
                grid[Size - 1, i] = 1; // partea din dreapta 
            }

            //Aici construim obstacolele de pe harta 
            grid[5, 5] = 1;
            grid[5, 6] = 1;
            grid[5, 7] = 1;

            grid[13, 13] = 1;
            grid[13, 14] = 1;
            grid[13, 15] = 1;


            grid[16, 16] = 1;
            grid[17, 16] = 1;
            grid[18, 16] = 1;


            grid[10, 10] = 1;
            grid[11, 10] = 1;
            grid[12, 10] = 1;
            grid[13, 10] = 1;


            grid[3, 14] = 1;
            grid[3, 15] = 1;
            grid[4, 15] = 1;

        }

        public bool IsWall(int x, int y) // Functie pentru verificare daca o anumita pozitie e perete 
        {
            if (x < 0 || y < 0 || x >= Size || y >= Size) // Aici practic verificam daca avem iesire din afara Hartii 
                return true;

            return grid[x, y] == 1; // Verificam daca valoarea este 1, pentru ca valoarea 1 corespunde peretelui 
        }
    }
}
