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
                Console.WriteLine(responseBody);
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