using System.Text.Json;

namespace TheAdventure.Persistence;

public sealed class HighScoreService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _caleFisier;

    public HighScoreService(string caleFisier = "highscore.json")
    {
        if (string.IsNullOrWhiteSpace(caleFisier))
        {
            throw new ArgumentException("Calea fișierului nu poate fi goală.", nameof(caleFisier));
        }

        _caleFisier = caleFisier;
    }

    public async Task<int> LoadHighScoreAsync()
    {
        try
        {
            if (!File.Exists(_caleFisier))
            {
                return 0;
            }

            var continutJson = await File.ReadAllTextAsync(_caleFisier);
            var dateSalvate = JsonSerializer.Deserialize<SaveData>(continutJson);

            if (dateSalvate is null)
            {
                return 0;
            }

            return Math.Max(0, dateSalvate.HighScore);
        }
        catch (IOException exceptie)
        {
            throw new SaveGameException("A apărut o eroare la încărcarea scorului maxim.", exceptie);
        }
        catch (UnauthorizedAccessException exceptie)
        {
            throw new SaveGameException("Nu există permisiune pentru citirea scorului maxim.", exceptie);
        }
        catch (JsonException exceptie)
        {
            throw new SaveGameException("Fișierul scorului maxim nu are un format valid.", exceptie);
        }
    }

    public async Task SaveHighScoreAsync(int scorNou)
    {
        if (scorNou < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(scorNou), "Scorul nou nu poate fi negativ.");
        }

        try
        {
            var scorCurent = await LoadHighScoreAsync();

            if (scorNou <= scorCurent)
            {
                return;
            }

            var dateSalvate = new SaveData(scorNou);
            var continutJson = JsonSerializer.Serialize(dateSalvate, JsonOptions);

            await File.WriteAllTextAsync(_caleFisier, continutJson);
        }
        catch (IOException exceptie)
        {
            throw new SaveGameException("A apărut o eroare la salvarea scorului maxim.", exceptie);
        }
        catch (UnauthorizedAccessException exceptie)
        {
            throw new SaveGameException("Nu există permisiune pentru salvarea scorului maxim.", exceptie);
        }
    }
}
