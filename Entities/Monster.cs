// AI-generated
using TheAdventure.Map;

namespace TheAdventure.Entities;


public enum MonsterBehaviour
{
    Wander,  
    Chase,  
    Patrol,  
}

public class Monster : Entity
{
    private const int PatrolChaseRange = 6;

    private DungeonMap map;
    private MonsterBehaviour behaviour;
    private int moveIntervalMs;
    private Random rng;

    
    private double timeSinceLastMove;

    public Monster(int row, int col, DungeonMap map, MonsterBehaviour behaviour, int moveIntervalMs, Random? rng = null)
        : base(row, col)
    {
        this.map = map;
        this.behaviour = behaviour;
        this.moveIntervalMs = moveIntervalMs;

        
        if (rng != null)
        {
            this.rng = rng;
        }
        else
        {
            this.rng = Random.Shared;
        }
    }

    public void Update(double elapsedMs, IEntity target)
    {
        if (!IsAlive)
        {
            return;
        }

        timeSinceLastMove += elapsedMs;

        if (timeSinceLastMove < moveIntervalMs)
        {    
            return;
        }

        timeSinceLastMove = 0;

        var nextCell = ChooseNextCell(target);

        if (nextCell == null)
        {
            return;
        }

        Row = nextCell.Value.row;
        Col = nextCell.Value.col;
    }

    // decides where the monster wants to move based on its behaviour type
    private (int row, int col)? ChooseNextCell(IEntity target)
    {
        if (behaviour == MonsterBehaviour.Chase)
        {
            return GetChaseMove(target);
        }

        if (behaviour == MonsterBehaviour.Patrol)
        {
            // if player is close enough, act like a chase monster, otherwise wander
            int dist = ManhattanDistanceTo(target);
            if (dist <= PatrolChaseRange)
            {
                return GetChaseMove(target);
            }
            else
            {
                return GetRandomMove();
            }
        }

        // default = Wander
        return GetRandomMove();
    }

    private (int row, int col)? GetChaseMove(IEntity target)
    {
        var path = map.FindPath((Row, Col), (target.Row, target.Col));

        if (path.Count == 0)
        {
            return null;
        }

        return path[0];
    }

    private (int row, int col)? GetRandomMove()
    {
        var neighbours = map.WalkableNeighbours(Row, Col).ToList();

        if (neighbours.Count == 0)
        {
            return null;
        }

        int index = rng.Next(neighbours.Count);
        return neighbours[index];
    }
}
// end AI-generated
