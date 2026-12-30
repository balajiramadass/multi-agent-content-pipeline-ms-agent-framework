using Azure.AI.Projects;
using ContentPipeline.Agents;
using ContentPipeline.Models;
using ContentPipeline.Pipeline;
using Microsoft.Agents.AI.Workflows;
using System;
using System.Collections.Generic;
using System.Text;

namespace ContentPipeline.Core.Pipeline
{
    public sealed class PipelineRunner(AIProjectClient client, string model)
    {
        public async Task<Article?> RunAsync(string topic, Func<WorkflowEvent, Task> onEvent)
        {
            var workflow = ContentWorkflow.Build(
                AgentFactory.CreateResearcher(client, model),
                AgentFactory.CreateWriter(client, model),
                AgentFactory.CreateEditor(client, model));

            await using StreamingRun run = await InProcessExecution.RunStreamingAsync(workflow, topic);

            Article? final = null;
            await foreach (WorkflowEvent evt in run.WatchStreamAsync())
            {
                if(evt is WorkflowOutputEvent output && output.Data is Article article)
                {
                    final = article;
                }
                await onEvent(evt);

            }
            return final;

        }
    }
}
