using System;
using System.Collections.Generic;
using System.Text;

namespace TheAdventure.Models;

public class Position
{


    public int Row { get;}
    public int Col { get;}


    public Position(int row, int column)
    {
        Row = row;
        Col = column;
    }



}