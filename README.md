# order-ops-agent

An AI agent that helps operations teams work with a **legacy order system**. It answers questions such as *"Why is order 123 late?"*, and it proposes fixes that a human approves before anything changes.

Built with **.NET 10**, **Microsoft.Extensions.AI**, tool calling and the **Model Context Protocol (MCP)**.

> 🚧 **Work in progress.** Stage 0 of 5 is done: a console chat with streaming and tool calling. See the [roadmap](#roadmap).

---

## The problem

Many companies still run on old order systems: a large database, little documentation and logic that only a few people understand. To answer a simple question like *"why didn't this order ship?"*, someone has to dig through tables and logs by hand.

This project puts an AI agent in front of that system **without rewriting it**:

- A thin, modern API isolates the legacy database.
- The agent reads the data only through **tools** with clear contracts. It never gets direct database access.
- Any action that changes data (cancel, reprocess, change status) is only **proposed**. A human approves it first.

## Planned architecture

```mermaid
flowchart LR
    U[Operator] --> A[AI agent<br/>Microsoft.Extensions.AI]
    A -->|tool calls| M[MCP server<br/>OrderOps.McpServer]
    M --> API[OrderOps.Api<br/>.NET 10]
    API --> DB[(Legacy order database)]
    A -.->|proposed action| H{Human approval}
    H -->|approved| API
```

## Roadmap

- [x] **Stage 0: Heartbeat.** Console chat with streaming responses, conversation history and tool calling through `IChatClient`.
- [ ] **Stage 1: Legacy.** A legacy-style database with sample data, plus an API in front of it. The agent queries orders through tools.
- [ ] **Stage 2: MCP.** Expose the tools through an MCP server written in C#.
- [ ] **Stage 3: Trust.** Human approval for write actions, automated tests and an evaluation set of about 15 questions with expected answers.
- [ ] **Stage 4: Showcase.** Logging and tracing, deployment to Azure and a 2-minute demo.

All data in this project is fictional.

## Tech stack

| Area | Choice |
|---|---|
| Runtime | .NET 10, C# |
| LLM abstraction | Microsoft.Extensions.AI (`IChatClient`, `AIFunctionFactory`) |
| Model provider | OpenAI today; the provider is swappable behind `IChatClient` |
| Secrets | .NET user-secrets locally; never committed |
| Planned | ASP.NET Core API, MCP server (C#), xUnit, OpenTelemetry, Azure |

## Running it locally

**Requirements:** the [.NET 10 SDK](https://dotnet.microsoft.com/download) and an OpenAI API key.

```bash
git clone https://github.com/vitorlfaria/order-ops-agent.git
cd order-ops-agent

dotnet user-secrets set "OpenAIKey" "<your-openai-api-key>"
dotnet user-secrets set "ModelName" "<model-name>"

dotnet run
```

Type a prompt in the console. Responses stream as they are generated.

## Design decisions

- **Provider-agnostic from day one.** The code depends on `IChatClient`, not on a vendor SDK, so switching from OpenAI to another provider is a configuration change.
- **Tools, not raw database access.** The model can only do what a tool allows, which makes its behavior easier to review and test.
- **Human in the loop for writes.** In a legacy system, a wrong automated change costs more than a slow manual one.

## Author

**Vitor Lacerda Faria**, Senior .NET Backend Engineer working on legacy modernization and LLM integrations.
GitHub: [@vitorlfaria](https://github.com/vitorlfaria)
