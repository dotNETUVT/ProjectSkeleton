namespace TheAdventure;

public static class BFS
{
    public static List<Point>? FindPath(CellType[,] grid, Point from, Point to)
    {
        if (from == to) return new List<Point>();

        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);

        var queue = new Queue<Point>();
        var parent = new Dictionary<Point, Point>();

        queue.Enqueue(from);
        parent[from] = from;

        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, -1, 1 };

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            for (int i = 0; i < 4; i++)
            {
                var next = new Point(current.R + dr[i], current.C + dc[i]);
                if (next.R < 0 || next.R >= rows || next.C < 0 || next.C >= cols) continue;
                if (parent.ContainsKey(next)) continue;
                if (grid[next.R, next.C] == CellType.Wall) continue;

                parent[next] = current;

                if (next == to)
                {
                    var path = new List<Point>();
                    var node = next;
                    while (node != from)
                    {
                        path.Add(node);
                        node = parent[node];
                    }
                    path.Reverse();
                    return path;
                }

                queue.Enqueue(next);
            }
        }

        return null;
    }
}
