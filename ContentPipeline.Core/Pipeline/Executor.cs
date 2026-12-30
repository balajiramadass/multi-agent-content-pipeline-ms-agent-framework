using ContentPipeline.Core.Pipeline;
using ContentPipeline.Models;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace ContentPipeline.Pipeline
{
    internal sealed class ResearcherExecutor(AIAgent agent) : Executor<string,Article>("Researcher")
    {
        public override async ValueTask<Article> HandleAsync(string topic, IWorkflowContext context,
                                                         CancellationToken cancellationToken = default)
        {
            //Console.WriteLine($"[Researcher] researching: {topic}");
            await context.AddEventAsync(new PipelineLogEvent("Researcher", $"Researching:{topic}"));
            var response = await agent.RunAsync($"Research this topic for a blog post: {topic}");
            await context.AddEventAsync(new PipelineLogEvent("Researcher", $"Notes Ready ({response.Text.Length} characters)"));
            return new Article { Topic = topic, Notes = response.Text };
        }

    }

    internal sealed class WriterExecutor(AIAgent agent) : Executor<Article, Article>("Writer")
    {
        public override async ValueTask<Article> HandleAsync(Article article, IWorkflowContext context, CancellationToken cancellationToken = default)
        {
            bool revising = !string.IsNullOrWhiteSpace(article.Feedback);
            // Console.WriteLine(revising ? $"[Writer] revising draft (round {article.Revisions}" : "[Writer] writing first draft");
            await context.AddEventAsync(new PipelineLogEvent("Writer", revising ? $"Revising draft (round {article.Revisions}) using editor feedback"
     : "Writing first draft"));
            var prompt = $"Topic: {article.Topic}\n\nResearch notes:\n{article.Notes}";
            if (revising)
            {
                prompt += $"\n\nThe editor asked for these changes:\n{article.Feedback}" +
                          $"\n\nPrevious draft:\n{article.Draft}";
            }

            var response = await agent.RunAsync(prompt);
            var draft = response.Text;
            await context.AddEventAsync(new PipelineLogEvent("Writer",
                $"Draft ready ({draft.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length} words)"));
            return article with { Draft = response.Text };
        }
    }

    internal sealed class EditorExecutor(AIAgent agent) : Executor<Article, Article>("Editor")
    {
        public override async ValueTask<Article> HandleAsync(Article article, IWorkflowContext context, CancellationToken cancellationToken = default)
        {
            var review = await agent.RunAsync<Verdict>(
            $"Research notes:\n{article.Notes}\n\nDraft:\n{article.Draft}");
            var verdict =   review.Result;

            var decision = verdict.Decision.Trim().Equals("approve", StringComparison.OrdinalIgnoreCase)
                ? "approve" : "revise";

            var feedback = verdict.Feedback?.Trim() ?? "";

            if (decision == "revise" && feedback.Length == 0)
            {
                feedback = "The editor asked for a revision but gave no details. " +
                           "Re-check every claim against the research notes and improve the structure.";
            }

            var revisions = article.Revisions + (decision == "revise" ? 1 : 0);
            await context.AddEventAsync(new PipelineLogEvent("Editor",$"Verdict: {decision.ToUpperInvariant()} (revision requests so far: {revisions})"));
            if (decision == "revise")
            {
                var shortFeedback = feedback.Length > 300 ? feedback[..300] + "..." : feedback;
                await context.AddEventAsync(new PipelineLogEvent("Editor", $"Feedback: {shortFeedback}"));
            }

            var result = article with
            {
                Decision = decision,
                Feedback = decision == "approve" ? "" : feedback,
                Revisions = revisions,

            };

            await context.AddEventAsync(new DraftReviewedEvent(result));
            return result;
        }
    }
    internal sealed class FinalizeExecutor() : Executor<Article,Article>("Finalize")
    {
        public override async ValueTask<Article> HandleAsync(Article article, IWorkflowContext context,
                                                    CancellationToken cancellationToken = default)
        {
            var final = article with
            {
                Status = article.Decision == "approve" ? "approved" : "needs_human_review"
            };
            //Console.WriteLine($"[Finalize] status: {final.Status}");
            await context.AddEventAsync(new PipelineLogEvent("Finalize", $"Finished with status: {final.Status}"));

            return final;
        }
    }
}
