using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace ContentPipeline.Pipeline
{
    public sealed record TimeLineEntry(DateTime Time, string Stage, string Detail);
    public sealed class TimeLine
    {
        private readonly List<TimeLineEntry> _entries = new();
        private readonly Dictionary<string, DateTime> _started = new();
        private readonly Dictionary<string, TimeSpan> _totals = new();

        public IReadOnlyList<TimeLineEntry> Entries => _entries;

        public IReadOnlyDictionary<string, TimeSpan> totals => _totals;

        public void Add(string stage, string detail)
        {
            var entry = new TimeLineEntry(DateTime.Now, stage, detail);
            _entries.Add(entry);
            Console.WriteLine($"{entry.Time: HH:mm:ss} {stage,-10} {detail}");
        }

        public void Started(string executorId)
        {
            _started[executorId] = DateTime.Now;
        }

        public void Completed(string executorId)
        {
            if(!_started.TryGetValue(executorId, out var start))
            {
                return;
            }
            var took = DateTime.Now - start;

            _totals[executorId] = _totals.GetValueOrDefault(executorId) + took;

            Add(executorId, $"finished in {took.TotalSeconds:F1}s");

        }



    }
}
