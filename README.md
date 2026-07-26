# DungeonVault.CLI

A small C# / .NET 10 console application that fetches monster data from the 
[D&D 5e SRD API](https://www.dnd5eapi.co/) and parses the JSON response using 
`System.Text.Json` and LINQ.

## What it does

- Sends an async HTTP GET request to the D&D 5e SRD API
- Applies a request-scoped timeout via `CancellationTokenSource`
- Parses the JSON response with `System.Text.Json`
- Extracts and prints monster details (name, hit points, armor class) to the console

## Tech

- C# / .NET 10
- `System.Net.Http.HttpClient`
- `System.Text.Json`