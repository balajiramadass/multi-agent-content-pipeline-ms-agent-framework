using ContentPipeline.Models;
using Microsoft.Agents.AI.Workflows;
using System;
using System.Collections.Generic;
using System.Text;

namespace ContentPipeline.Core.Pipeline
{
    public sealed class DraftReviewedEvent(Article article): WorkflowEvent(article)
    {
        public Article Article { get; }= article;
    }

}
