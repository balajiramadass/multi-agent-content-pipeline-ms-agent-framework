using Azure.AI.Projects;
using Azure.Identity;
using ContentPipeline.Agents;
using ContentPipeline.Models;
using Microsoft.Agents.AI;

var endpoint = Environment.GetEnvironmentVariable("FOUNDRY_PROJECT_ENDPOINT")
    ?? throw new InvalidOperationException("FOUNDRY_PROJECT_ENDPOINT is not set.");
var model = Environment.GetEnvironmentVariable("FOUNDRY_MODEL")
    ?? throw new InvalidOperationException("FOUNDRY_MODEL is not set.");

var client = new AIProjectClient(new Uri(endpoint), new AzureCliCredential());

AIAgent researcher = AgentFactory.CreateResearcher(client, model);
AIAgent writer = AgentFactory.CreateWriter(client, model);
AIAgent editor = AgentFactory.CreateEditor(client, model);

var topic = args.Length > 0
    ? string.Join(' ', args)
    : "How retrieval-augmented generation reduces hallucination";

// 1. Researcher: decides on its own which tools to call
Console.WriteLine($"=== RESEARCHER: {topic}");
var notes = (await researcher.RunAsync($"Research this topic for a blog post: {topic}")).Text;
Console.WriteLine(notes);

// 2. Writer: drafts from the notes
Console.WriteLine("\n=== WRITER");
var draft = (await writer.RunAsync($"Topic: {topic}\n\nResearch notes:\n{notes}")).Text;
Console.WriteLine(draft);

// 3. Editor: returns a typed Verdict object (structured output)
Console.WriteLine("\n=== EDITOR");
var review = await editor.RunAsync<Verdict>($"Research notes:\n{notes}\n\nDraft:\n{draft}");
var verdict = review.Result;

// Validate in code: anything other than "approve" is treated as "revise"
var decision = verdict.Decision.Trim().Equals("approve", StringComparison.OrdinalIgnoreCase)
    ? "approve" : "revise";

Console.WriteLine($"Decision: {decision}");
Console.WriteLine($"Feedback: {(string.IsNullOrWhiteSpace(verdict.Feedback) ? "(none)" : verdict.Feedback)}");