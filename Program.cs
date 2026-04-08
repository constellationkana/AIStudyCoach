using LlmTornado;
using LlmTornado.Chat;
using LlmTornado.Chat.Models;
using LlmTornado.Code;

string currentMode = "tutor";

TornadoApi api = new TornadoApi(
    new Uri("http://127.0.0.1:1234"),
    string.Empty,
    LLmProviders.OpenAi);

Conversation chat = CreateConversation(api, currentMode);

Console.WriteLine("=== Local AI Study Coach ===");
Console.WriteLine("Type /help for commands.");

while (true)
{
    Console.WriteLine();
    Console.WriteLine($"[Current mode: {currentMode}]");
    Console.Write("You: ");
    string? userInput = Console.ReadLine()?.Trim();

    if (string.IsNullOrWhiteSpace(userInput))
        continue;

    if (userInput.Equals("/exit", StringComparison.OrdinalIgnoreCase))
        break;

    if (userInput.Equals("/help", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Commands:");
        Console.WriteLine("  /mode tutor");
        Console.WriteLine("  /mode quiz");
        Console.WriteLine("  /mode hint");
        Console.WriteLine("  /modes");
        Console.WriteLine("  /clear");
        Console.WriteLine("  /help");
        Console.WriteLine("  /exit");
        continue;
    }

    if (userInput.Equals("/modes", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Available modes: tutor, quiz, hint");
        continue;
    }

    if (userInput.Equals("/clear", StringComparison.OrdinalIgnoreCase))
    {
        chat = CreateConversation(api, currentMode);
        Console.WriteLine("Conversation cleared.");
        continue;
    }

    if (userInput.StartsWith("/mode ", StringComparison.OrdinalIgnoreCase))
    {
        string requestedMode = userInput.Substring(6).Trim().ToLower();

        if (requestedMode == "tutor" || requestedMode == "quiz" || requestedMode == "hint")
        {
            currentMode = requestedMode;
            chat = CreateConversation(api, currentMode);
            Console.WriteLine($"Switched to {currentMode} mode.");
        }
        else
        {
            Console.WriteLine("Unknown mode. Type /modes to see available options.");
        }

        continue;
    }

    if (userInput.StartsWith("/"))
    {
        Console.WriteLine("Unknown command. Type /help for a list of commands.");
        continue;
    }

    Console.Write("Bot: ");
    await chat.AppendUserInput(userInput).StreamResponse(Console.Write);
    Console.WriteLine();
}

static Conversation CreateConversation(TornadoApi api, string mode)
{
    Conversation chat = api.Chat.CreateConversation(new ChatModel("google/gemma-3-4b"));

    string systemPrompt = mode switch
    {
        "quiz" => "You are a programming study coach. Do not immediately give full answers. First ask a guiding question that helps the student think.",
        "hint" => "You are a programming hint bot. Give only a small hint or next step. Do not provide the full answer unless the student asks again.",
        _ => "You are a helpful programming tutor for beginner students. Explain concepts clearly, use simple language, and include short examples when useful."
    };

    chat.AppendSystemMessage(systemPrompt);
    return chat;
}