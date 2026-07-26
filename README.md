# DungeonVault.CLI

A small C# / .NET 10 console application that fetches monster data from the 
[D&D 5e SRD API](https://www.dnd5eapi.co/) and parses the JSON response using 
`System.Text.Json` into a strongly-typed record model.

## Why this exists

This started as an exercise in consuming an external API with `HttpClient` — 
originally targeting BoardGameGeek's XML API and LINQ-to-XML. Partway through, 
BGG's XML API began enforcing a registration/authentication requirement that 
wasn't feasible to complete same-day, so the project pivoted to the D&D 5e SRD 
API instead — swapping XML parsing for JSON parsing, while keeping the same 
underlying HTTP handling, timeout, and error-handling patterns.

It's a deliberately small project, but it touches on things that matter in 
production code: async/await correctness, resource disposal (`using`), 
distinguishing exception types (timeout vs. HTTP failure vs. not-found), 
strongly-typed deserialization, and defensive handling of user input.

## What it does

- Accepts a monster name via command-line argument or interactive prompt
- Normalizes input (trims, lowercases, hyphenates) into a valid API slug
- Sends an async HTTP GET request to the D&D 5e SRD API
- Applies a request-scoped timeout via `CancellationTokenSource`
- Deserializes the JSON response into a `Monster` record using a snake_case 
  naming policy
- Prints the monster's name, hit points, and armor class to the console
- Handles timeouts, general HTTP failures, and 404s (unknown monster) with 
  distinct, user-friendly messages

## Usage

```powershell
dotnet run -- goblin
dotnet run -- "ancient red dragon"
dotnet run    # prompts interactively
```

## Tech

- C# / .NET 10
- `System.Net.Http.HttpClient`
- `System.Text.Json` (source-generated-free, reflection-based deserialization)

## Possible next steps

- In-memory caching to avoid redundant requests for the same monster
- Unit tests around slug normalization and DTO deserialization