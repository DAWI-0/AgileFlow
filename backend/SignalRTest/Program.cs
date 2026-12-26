using System.Text.Json;
using Microsoft.AspNetCore.SignalR.Client;

Console.Write("JWT Token: ");
var token = Console.ReadLine();

Console.Write("Project ID: ");
var projectId = Console.ReadLine();

var connection = new HubConnectionBuilder()
    .WithUrl("http://localhost:5001/hubs/messages", options =>
    {
        options.AccessTokenProvider = () =>
            Task.FromResult<string?>(token);
    })
    .WithAutomaticReconnect()
    .Build();

connection.On<JsonElement>("ReceiveMessage", message =>
{
    Console.WriteLine("\nNouveau message reçu :");
    Console.WriteLine(message);
});

try
{
    await connection.StartAsync();

    Console.WriteLine("Connexion SignalR réussie.");

    await connection.InvokeAsync(
        "JoinProject",
        Guid.Parse(projectId!)
    );

    Console.WriteLine("Conversation du projet rejointe.");
    Console.WriteLine("En attente de nouveaux messages...");

    Console.ReadLine();
}
catch (Exception ex)
{
    Console.WriteLine($"Erreur : {ex.Message}");
}
finally
{
    await connection.DisposeAsync();
}
