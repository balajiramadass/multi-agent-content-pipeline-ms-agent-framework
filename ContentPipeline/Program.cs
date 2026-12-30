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

var timeline = new TimeLine();
Article? final = null;
Console.WriteLine("######### TIMELINE #########");
await foreach (WorkflowEvent evt in run.WatchStreamAsync())
{
    switch(evt)
    {
        case ExecutorInvokedEvent invoked:
            timeline.Started(invoked.ExecutorId); break;
        case ExecutorCompletedEvent completed:
            timeline.Completed(completed.ExecutorId);
            break;
        case PipelineLogEvent log:
            timeline.Add(log.Stage, log.Detail);
            break;
        case ExecutorFailedEvent failed:
            timeline.Add(failed.ExecutorId, $"FAILED: {failed.Data}");
            break;
        case WorkflowErrorEvent error:
            timeline.Add("workflow", $"ERROR: {error.Exception?.Message}");
            break;
        case WorkflowOutputEvent output when output.Data is Article article:
            final = article;
            break;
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

Console.WriteLine("\n########## TIME PER AGENT ##########");
foreach (var (id, took) in timeline.totals)
{
    Console.WriteLine($"{id,-10} {took.TotalSeconds,6:F1}s");
}

