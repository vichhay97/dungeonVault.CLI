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
                string monsterInput = "";

                if (args.Length > 1)
                {
                    Console.WriteLine("Quote multi-word names instead of separating them.");
                    Console.WriteLine("Exiting application.");
                    return;
                }

                if (args.Length == 1)
                {
                    monsterInput = NormalizeMonsterSlug(args[0]);
                }
                else
                {
                    string? input;
                    do
                    {
                        Console.WriteLine("Enter a Monster you would like to inspect or type 'Exit' to stop the search:");
                        input = Console.ReadLine();
                        Console.WriteLine();
                    } while (string.IsNullOrWhiteSpace(input));

                    if (string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("Exiting application.");
                        return;
                    }
                    else
                    {
                        monsterInput = NormalizeMonsterSlug(input);
                    }
                }

                JsonSerializerOptions options = new()
                {
                    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
                };

                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                using HttpResponseMessage response = await client.GetAsync(baseURL + "/api/2014/monsters/" + monsterInput, cts.Token);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();

                Monster? monster = JsonSerializer.Deserialize<Monster>(responseBody, options);

                if (monster != null)
                {
                    Console.WriteLine($"Name: {monster.Name}");
                    Console.WriteLine($"Hit Points: {monster.HitPoints}");
                    Console.WriteLine($"Armor Class: {monster.ArmorClass.FirstOrDefault()?.Value}");
                }
                else
                {
                    Console.WriteLine("No monster stats available. Try again.");
                }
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

        static string NormalizeMonsterSlug(string input)
        {
            return input.Trim().ToLower().Replace(' ', '-');
        }
    }
}