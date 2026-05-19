namespace DungeonSnake.Rendering;

public static class AssetPath
{
    public static string Find(string relativePath)
    {
        // Works both from the project folder and from bin/Debug after build.
        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, relativePath),
            Path.Combine(Environment.CurrentDirectory, relativePath),
        };

        return candidates.FirstOrDefault(File.Exists)
            ?? throw new FileNotFoundException($"Asset not found: {relativePath}");
    }
}
