using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace NutriQuest;

public static class JokeFetcher
{
    // AI-generated
    private static readonly HttpClient client = new HttpClient();

    public static async Task<string> GetJokeAsync()
    {
        try
        {
            var response = await client.GetStringAsync("https://api.chucknorris.io/jokes/random");
            using var doc = JsonDocument.Parse(response);
            return doc.RootElement.GetProperty("value").GetString() ?? "Chuck Norris defeated the junk food before you did.";
        }
        catch (Exception ex)
        {
            Console.WriteLine($"API Error: {ex.Message}");
            return "Chuck Norris broke the internet, so no joke for you.";
        }
    }
    // end AI-generated
}