using OpenAI.Realtime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using static System.Net.WebRequestMethods;

namespace ContentPipeline.Tools
{
    public class WikipediaTools
    {
        private static readonly HttpClient http = new()
        {
            Timeout = TimeSpan.FromSeconds(5),
            DefaultRequestHeaders =
            {
                {"User-Agent", "ContentPipelineDemo/1.0(portfolio project)" }
            }
        };

        [Description("Search Wikipedia. Returns up to 5 article titles with short snippets and URLs.")]
        public static async Task<string> SearchWikiPedia([Description("A short search query, 2 to 6 words")] string query)
        {
            Console.WriteLine($"[tool] SearchWikipedia(\"{query}\")");
            try
            { 
                var url = "https://en.wikipedia.org/w/api.php?action=query&list=search&format=json&srlimit=5&srsearch="
                      + Uri.EscapeDataString(query);
                using var doc = JsonDocument.Parse(await http.GetStringAsync(url));

                var results = doc.RootElement.GetProperty("query").GetProperty("search").EnumerateArray()
                .Select(r =>
                {
                    var title = r.GetProperty("title").GetString()!;
                    var snippet = Regex.Replace(r.GetProperty("snippet").GetString() ?? "", "<.*?>", "");
                    var link = "https://en.wikipedia.org/wiki/" + Uri.EscapeDataString(title.Replace(' ', '_'));
                    return $"- {title} ({link}): {snippet}";
                })
                .ToList();

                return results.Count == 0 ? "No results found." : string.Join("\n", results);
            }
            catch (Exception ex)
            {
                return $"Error: search failed ({ex.Message}).";
            }

        }

        [Description("Get the introduction of a Wikipedia article, using its exact title from SearchWikipedia.")]
        public static async Task<string> GetArticleSummary(
       [Description("The exact article title")] string title)
        {
            Console.WriteLine($"  [tool] GetArticleSummary(\"{title}\")");
            try
            {
                var url = "https://en.wikipedia.org/api/rest_v1/page/summary/"
                          + Uri.EscapeDataString(title.Replace(' ', '_'));
                using var doc = JsonDocument.Parse(await http.GetStringAsync(url));
                var extract = doc.RootElement.GetProperty("extract").GetString();
                return string.IsNullOrWhiteSpace(extract) ? "No summary available." : extract;
            }
            catch (Exception ex)
            {
                return $"Error: could not read article '{title}' ({ex.Message}).";
            }
        }

    }
}
