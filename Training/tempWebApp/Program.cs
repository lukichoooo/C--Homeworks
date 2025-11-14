using System.Text;
using Interfaces;
using Services;

var api = new LMStudioApi();
var service = new LMStudioService(api);

List<(string user, string ai)> history = new();

Console.WriteLine("LMStudio Console Chat");
Console.WriteLine("Type your message (multiline allowed).");
Console.WriteLine("Press ENTER on an empty line to send. Type 'exit' alone on a line to quit.\n");

while (true)
{
    Console.WriteLine("You (end with empty line):");

    var builder = new StringBuilder();

    while (true)
    {
        string? line = Console.ReadLine();

        // If first line is 'exit' -> quit app
        if (builder.Length == 0 &&
            line != null &&
            line.Equals("exit", StringComparison.OrdinalIgnoreCase))
        {
            goto EXIT_CHAT;
        }

        // Empty line -> finish message
        if (string.IsNullOrEmpty(line))
            break;

        builder.AppendLine(line);
    }

    string msg = builder.ToString().TrimEnd();

    if (string.IsNullOrWhiteSpace(msg))
        continue;

    string response = await service.Chat(msg);

    history.Add((msg, response));

    Console.WriteLine($"\nAI: {response}\n");
}

EXIT_CHAT:

Console.WriteLine("\n=== CHAT LOG ===");
foreach (var (user, ai) in history)
{
    Console.WriteLine($"You: {user}");
    Console.WriteLine($"AI: {ai}\n");
}
