using Microsoft.Agents.AI.Workflows;
using System;
using System.Collections.Generic;
using System.Text;

namespace ContentPipeline.Pipeline
{
    public sealed class PipelineLogEvent(string stage, string detail): WorkflowEvent($"{stage}:{detail}")
    {
        public string Stage { get; } = stage;
        public string Detail { get; } = detail;
        

    }
}
