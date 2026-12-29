using ContentPipeline.Models;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;

namespace ContentPipeline.Pipeline;

public static class ContentWorkflow
{
    public const int MaxRevisions = 2;

    // Same rule as the LangGraph version: loop back only while under the limit
    public static bool NeedsRevision(Article a) =>
        a.Decision == "revise" && a.Revisions <= MaxRevisions;

    public static Workflow Build(AIAgent researcherAgent, AIAgent writerAgent, AIAgent editorAgent)
    {
        var researcher = new ResearcherExecutor(researcherAgent);
        var writer = new WriterExecutor(writerAgent);
        var editor = new EditorExecutor(editorAgent);
        var finalize = new FinalizeExecutor();

        return new WorkflowBuilder(researcher)
            .AddEdge(researcher, writer)
            .AddEdge(writer, editor)
            // Conditional edges: exactly one of these is true for each editor result
            .AddEdge(editor, writer, condition: (object? msg) => msg is Article a && NeedsRevision(a))
            .AddEdge(editor, finalize, condition: (object? msg) => msg is Article a && !NeedsRevision(a))
            .WithOutputFrom(finalize)
            .Build();
    }
}