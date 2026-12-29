using System;
using System.Collections.Generic;
using System.Text;

namespace ContentPipeline.Models
{
    public sealed record Article
    {
        public required string Topic { get; init; }
        public string Notes { get; init; } = "";
        public string Draft { get; init; } = "";
        public string Decision { get; init; } = "";   // "approve" or "revise"
        public string Feedback { get; init; } = "";
        public int Revisions { get; init; }           // how many times the editor asked for a revision
        public string Status { get; init; } = "";     // "approved" or "needs_human_review"
    }
}
