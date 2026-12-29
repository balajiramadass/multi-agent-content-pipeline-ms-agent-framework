using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace ContentPipeline.Models
{
    public sealed class Verdict
    {
        [Description("Either 'approve' or 'revise'")]
        public string Decision { get; set; } = "revise";

        [Description("Specific, actionable changes for the writer. Required when Decision is 'revise'; empty if approved.")]
        public string Feedback { get; set; } = "";
    }
}
