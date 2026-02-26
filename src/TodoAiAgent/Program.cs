using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using TodoAiAgent.Plugins;

var modelId = Environment.GetEnvironmentVariable("OPENAI_MODEL") ?? "gpt-4o-mini";
var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");

if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.Error.WriteLine("Error: The OPENAI_API_KEY environment variable is not set.");
    Console.Error.WriteLine("Please set it to your OpenAI API key and run the application again.");
    Console.Error.WriteLine("  export OPENAI_API_KEY=sk-...");
    return 1;
}

var builder = Kernel.CreateBuilder();
builder.AddOpenAIChatCompletion(modelId, apiKey);
builder.Plugins.AddFromType<TodoPlugin>();

var kernel = builder.Build();

var chatService = kernel.GetRequiredService<IChatCompletionService>();
var history = new ChatHistory("""
    You are a helpful AI assistant for managing a personal todo list.
    You have access to tools to add, list, complete, and remove tasks.
    Always confirm the action you performed and show the updated state when relevant.
    Be concise and friendly.
    """);

var executionSettings = new OpenAIPromptExecutionSettings
{
    FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
};

Console.WriteLine("=== Todo AI Agent ===");
Console.WriteLine("Type your request in natural language, or 'exit' to quit.");
Console.WriteLine("Examples:");
Console.WriteLine("  - Add 'Buy groceries' to my list");
Console.WriteLine("  - Show all my tasks");
Console.WriteLine("  - Mark task 1 as done");
Console.WriteLine("  - Remove task 2");
Console.WriteLine();

while (true)
{
    Console.Write("You: ");
    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
        continue;

    if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
        break;

    history.AddUserMessage(input);

    try
    {
        var result = await chatService.GetChatMessageContentAsync(history, executionSettings, kernel);
        history.AddAssistantMessage(result.Content ?? string.Empty);
        Console.WriteLine($"Agent: {result.Content}");
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"Error communicating with the AI service: {ex.Message}");
    }

    Console.WriteLine();
}

Console.WriteLine("Goodbye!");
return 0;
