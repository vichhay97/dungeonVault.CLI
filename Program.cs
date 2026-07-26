using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Linq;

namespace dungeonVault.CLI
{
    class Program
    {
        static readonly HttpClient client = new();
        static readonly string baseURL = "https://www.dnd5eapi.co";
        static async Task Main(string[] args)
        {
            try
            {
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                using HttpResponseMessage response = await client.GetAsync(baseURL + "/api/2014/monsters/goblin", cts.Token);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();

                using JsonDocument doc = JsonDocument.Parse(responseBody);
                JsonElement root = doc.RootElement;

                string? name = root.GetProperty("name").GetString();
                if (name != null)
                {
                    Console.WriteLine($"Name: {name}");
                }

                int hitPoints = root.GetProperty("hit_points").GetInt32();
                Console.WriteLine($"Hit Points: {hitPoints}");

                int armorClass = root.GetProperty("armor_class")
                .EnumerateArray()
                .Select(armor => armor.GetProperty("value").GetInt32())
                .FirstOrDefault();
                Console.WriteLine($"Armor Class: {armorClass}");
            }
            catch (OperationCanceledException e)
            {
                Console.WriteLine("Request timed out.");
                Console.WriteLine($"Message: {e.Message}");
            }
            catch (HttpRequestException e)
            {
                if (e.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    Console.WriteLine("No monster found with that name. Check the spelling and try again.");
                }
                else
                {
                    Console.WriteLine("HTTP request failed.");
                    Console.WriteLine($"Message: {e.Message}");
                }
            }
        }
    }
}