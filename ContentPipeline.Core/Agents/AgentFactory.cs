using Azure.AI.Projects;
using ContentPipeline.Tools;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace ContentPipeline.Agents;

public static class AgentFactory
{
    public static AIAgent CreateResearcher(AIProjectClient client, string model) =>
        client.AsAIAgent(
            model: model,
            name: "Researcher",
            instructions: """
                You are a research assistant. Use the tools to research the topic:
                search Wikipedia with 2 or 3 short queries, read the 2 to 4 most relevant
                article summaries, then write concise research notes as bullet points.
                Number your sources [1], [2] and so on, and end with a "Sources" list giving
                each number's title and URL. Use ONLY information returned by the tools.
                If the tools return nothing useful, say so instead of inventing facts.
                """,
            tools: [
                AIFunctionFactory.Create(WikipediaTools.SearchWikiPedia),
                AIFunctionFactory.Create(WikipediaTools.GetArticleSummary)]);

    public static AIAgent CreateWriter(AIProjectClient client, string model) =>
        client.AsAIAgent(
            model: model,
            name: "Writer",
            instructions: """
                You are a blog writer. Write a clear, engaging blog post (400 to 600 words)
                with a title and short sections, using ONLY the research notes you are given.
                Keep the [n] citations and copy the Sources list from the notes to the end.
                If editor feedback is included, revise the previous draft to address every point.
                """);

    public static AIAgent CreateEditor(AIProjectClient client, string model) =>
        client.AsAIAgent(
            model: model,
            name: "Editor",
            instructions: """
                You are a strict editor. Review the draft against the research notes.
                Check that every claim is supported by the notes, the structure is clear,
                and there is a title and a Sources list. Decide "approve" only if it is ready
                to publish. Otherwise decide "revise" and give specific, actionable feedback.
                """);
}