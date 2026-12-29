using Azure.AI.Projects;
using Azure.Identity;
using ContentPipeline.Agents;
using ContentPipeline.Models;
using ContentPipeline.Pipeline;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;

var endpoint = Environment.GetEnvironmentVariable("FOUNDRY_PROJECT_ENDPOINT")
    ?? throw new InvalidOperationException("FOUNDRY_PROJECT_ENDPOINT is not set.");
var model = Environment.GetEnvironmentVariable("FOUNDRY_MODEL")
    ?? throw new InvalidOperationException("FOUNDRY_MODEL is not set.");

var client = new AIProjectClient(new Uri(endpoint), new AzureCliCredential());

AIAgent researcher = AgentFactory.CreateResearcher(client, model);
AIAgent writer = AgentFactory.CreateWriter(client, model);
AIAgent editor = AgentFactory.CreateEditor(client, model);

var workflow = ContentWorkflow.Build(researcher, writer, editor);

var topic = args.Length > 0
    ? string.Join(' ', args)
    : "How retrieval-augmented generation reduces hallucination";

await using StreamingRun run = await InProcessExecution.RunStreamingAsync(workflow, topic);

Article? final = null;
await foreach (WorkflowEvent evt in run.WatchStreamAsync())
{
    if (evt is WorkflowOutputEvent output && output.Data is Article article)
    {
        final = article;
    }
}

if (final is null)
{
    Console.WriteLine("The workflow finished without producing an output.");
    return;
}

Console.WriteLine("\n########## FINAL DRAFT ##########\n");
Console.WriteLine(final.Draft);
Console.WriteLine($"\n########## STATUS: {final.Status} | revision requests: {final.Revisions} ##########");
if (final.Decision == "revise")
{
    Console.WriteLine($"Last editor feedback:\n{final.Feedback}");
}