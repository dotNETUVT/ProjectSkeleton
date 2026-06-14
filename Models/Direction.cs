using System;
using System.Collections.Generic;

namespace TheAdventure.Models;

public class Direction
{

    
    public int RowOffset { get; }

   
    public int ColumnOffset { get; }

    public Direction(int row, int column)
    {
        RowOffset = row;
        ColumnOffset = column;
    }

    public readonly static Direction Right = new Direction(0, 1);
    public readonly static Direction Left = new Direction(0, -1);
    public readonly static Direction Up = new Direction(-1,0);
    public readonly static Direction Down = new Direction(1, 0);


}