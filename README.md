# Todo AI Agent — .NET Learning POC

A beginner-friendly proof-of-concept showing how to build an AI agent in .NET using
[Microsoft Semantic Kernel](https://learn.microsoft.com/semantic-kernel/overview/).
The agent manages a personal todo list through natural-language conversation.

---

## What you will learn

| Concept | Where it appears |
|---------|-----------------|
| **AI agent with tools** | `TodoPlugin` — the kernel automatically calls the right function based on what the user says |
| **Semantic Kernel basics** | `Program.cs` — `KernelBuilder`, `IChatCompletionService`, `ChatHistory` |
| **Kernel plugins** | `[KernelFunction]` / `[Description]` attributes turn plain C# methods into AI-callable tools |
| **Automatic function calling** | `FunctionChoiceBehavior.Auto()` lets the model decide which tools to invoke |
| **Unit testing agent logic** | `TodoPluginTests` — tests the plugin functions directly without calling the AI API |

---

## Project structure

```
todo-ai-agent-poc/
├── src/
│   └── TodoAiAgent/
│       ├── Models/
│       │   └── TodoItem.cs          # Task data model
│       ├── Plugins/
│       │   └── TodoPlugin.cs        # AI-callable tools (add / list / complete / remove)
│       └── Program.cs               # Kernel setup + conversation loop
└── tests/
    └── TodoAiAgent.Tests/
        └── TodoPluginTests.cs       # xUnit tests for the plugin
```

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- An [OpenAI API key](https://platform.openai.com/api-keys)

---

## Getting started

### 1. Clone the repository

```bash
git clone https://github.com/glennvanbeneden/todo-ai-agent-poc.git
cd todo-ai-agent-poc
```

### 2. Set your OpenAI API key

```bash
# macOS / Linux
export OPENAI_API_KEY=sk-...

# Windows (PowerShell)
$env:OPENAI_API_KEY = "sk-..."
```

> **Optional** — to use a different model (default is `gpt-4o-mini`):
> ```bash
> export OPENAI_MODEL=gpt-4o
> ```

### 3. Run the agent

```bash
dotnet run --project src/TodoAiAgent
```

### 4. Chat with the agent

```
=== Todo AI Agent ===
Type your request in natural language, or 'exit' to quit.

You: Add "Buy groceries" to my list
Agent: Done! I've added "Buy groceries" to your list as task [1].

You: Also add writing the project report
Agent: Added "Writing the project report" as task [2].

You: Show all tasks
Agent: Here are your tasks:
[1] ○ Buy groceries
[2] ○ Writing the project report

You: Mark task 1 as done
Agent: Task [1] "Buy groceries" has been marked as completed.

You: exit
Goodbye!
```

---

## Running the tests

```bash
dotnet test
```

All plugin functions are unit-tested independently — no API key required for the tests.

---

## How it works

```
User input
    │
    ▼
ChatHistory  ──► IChatCompletionService (OpenAI)
                        │
                        │  model decides which tool(s) to call
                        ▼
                  TodoPlugin functions
                  ┌─────────────────┐
                  │ add_task        │
                  │ list_tasks      │
                  │ complete_task   │
                  │ remove_task     │
                  └─────────────────┘
                        │
                        ▼
                  Tool results fed back
                  to the model
                        │
                        ▼
                  Natural-language reply
                  shown to the user
```

The key idea is **automatic function calling**: the model receives a description of every
`[KernelFunction]` and decides on its own when and how to invoke them.  Your C# code only
needs to define the functions and their descriptions — the orchestration is handled by
Semantic Kernel and the underlying LLM.

---

## Next steps

- Persist tasks to a file or database (e.g. SQLite via Entity Framework Core)
- Add due dates and priority levels to `TodoItem`
- Expose the agent as a web API using ASP.NET Core Minimal APIs
- Try other Semantic Kernel features: [planners](https://learn.microsoft.com/semantic-kernel/agents/planners/), [memory](https://learn.microsoft.com/semantic-kernel/memories/), or [multi-agent patterns](https://learn.microsoft.com/semantic-kernel/agents/)
- Swap the OpenAI connector for [Azure OpenAI](https://learn.microsoft.com/semantic-kernel/get-started/quick-start-guide?pivots=programming-language-csharp) or a local model via [Ollama](https://ollama.com/)

---

## Resources

- [Microsoft Semantic Kernel documentation](https://learn.microsoft.com/semantic-kernel/overview/)
- [Semantic Kernel GitHub](https://github.com/microsoft/semantic-kernel)
- [OpenAI API reference](https://platform.openai.com/docs/api-reference)