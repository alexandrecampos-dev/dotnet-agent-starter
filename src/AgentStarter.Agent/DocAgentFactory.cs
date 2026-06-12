using AgentStarter.Agent.Context;
using AgentStarter.Agent.Guardrails;
using AgentStarter.Agent.Observability;
using AgentStarter.Agent.Prompts;
using AgentStarter.Agent.Tools;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace AgentStarter.Agent;

/// <summary>
/// Builds the agent for one request. The pipeline, from outside in:
///   GuardrailChatClient (layers 2 &amp; 5)  ->  FunctionInvokingChatClient (tool loop)  ->  model.
/// Tools carry layers 1, 3, 4 and HITL. The system prompt carries layer 3.
/// </summary>
public sealed class DocAgentFactory(
    IChatClient innerProvider,
    IAgentContextAccessor contextAccessor,
    IAuditSink audit,
    SearchDocumentsTool searchTool,
    SendSummaryTool sendTool)
{
    public AIAgent Create()
    {
        var chatClient = innerProvider
            .AsBuilder()
            .Use(inner => new GuardrailChatClient(inner, audit, contextAccessor)) // outermost
            .UseFunctionInvocation()                                              // runs the tool loop
            .Build();

        var tools = new List<AITool>
        {
            AIFunctionFactory.Create(
                searchTool.SearchAsync,
                new AIFunctionFactoryOptions
                {
                    Name = "search_documents",
                    Description = "Search the current user's own documents."
                }),
            AIFunctionFactory.Create(
                sendTool.SendAsync,
                new AIFunctionFactoryOptions
                {
                    Name = "send_summary",
                    Description = "Email a summary to the current user (requires confirmation)."
                }),
        };

        return new ChatClientAgent(chatClient, new ChatClientAgentOptions
        {
            Name = "DocAgent",
            ChatOptions = new ChatOptions
            {
                Instructions = SystemPrompt.Text,
                Tools = tools
            }
        });
    }
}
