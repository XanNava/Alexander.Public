# Alexander.Service / AI

AI clients, what they cost, the limits held over them, and the usage windows.

Part of `Alexander.Service` (one project for all services): a save restarts the Shells once they are idle. Overview of every service: `..\README.md`.

Real AI calls cost money: test with fakes, ask first, and never print or log a key.

## Features

- `/ai ask`, `set`, `list`, `use`, `budget`, `models`
- Providers: Claude, OpenAI and OpenAI-compatible, with tool use
- Never retries; checks the daily cap and rate limits first
- Keys encrypted per Windows user
- A usage window per provider

## Files

| File | What is in it |
|---|---|
| `AI.AiClient.cs` | `AiClient`, the only way out to a provider: `AskAsync`, `SendToolRoundAsync`, client profiles |
| `AI.Client.Provider.Http.cs` | `ClaudeProvider`, `OpenAiResponsesProvider`, `OpenAiCompatibleProvider`: the requests and their errors |
| `AI.AiCommandLayer.cs` | `AiCommandLayer`: the `/ai` commands |
| `AI.AiPricing.cs` | prices and limits: `ai-prices.json`, spending in `ai-spend.json` |
| `AI.AiRateLimits.cs` | the provider's own limits, read from its response headers |
| `AI.AiViews.cs` | the usage windows (`ai.claude.usage`, ...) |
| `AI.ClaudeAppUsage.cs` | the Claude desktop app's usage as its window words it: `claude-app-usage.json` |
| `AI.KeyProtection.cs` | DPAPI protection for saved keys |
| `AI.ToolUse.cs` | `AiToolRound`, `IAiToolProvider` |
| `AI.ChatMessage.cs` | `ChatMessage` |
| `AI.ServiceCollectionExtensions.cs` | `AddAlexanderAi` |

## Finding things

| Looking for | Go to |
|---|---|
| budget, daily cap, price of a model | `AI.AiPricing.cs` |
| 429, rate limit, "try again" | `AI.AiRateLimits.cs`, `AI.Client.Provider.Http.cs` (`DescribeStatus`) |
| `clients.json`, API key, `--api-key-env` | `AI.AiClient.cs`, `AI.KeyProtection.cs` |
| the usage window looks wrong | `AI.AiViews.cs`, `AI.ClaudeAppUsage.cs` |
| AI steps and file tools | not here: `Alexander\Platform\Core\AI\` |

## Found something while searching?

If you had to search for something that belongs here and the tables above didn't lead you to it, add a row to
**Finding things** before you finish: the words you searched with, and the file (and member) that had the answer.
Fix any line here that turned out wrong, and add a row to **Files** for a new file.
