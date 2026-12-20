using Azure.AI.Projects;
using Azure.Identity;
using Microsoft.Agents.AI;

var endpoint = Environment.GetEnvironmentVariable("FOUNDRY_PROJECT_ENDPOINT") ?? throw new InvalidOperationException("Foundry project endpoint is not set");

var model = Environment.GetEnvironmentVariable("FOUNDRY_MODEL") ?? throw new InvalidOperationException("Foundry model is not set");


AIAgent agent = new AIProjectClient(new Uri(endpoint), new AzureCliCredential())
                                    .AsAIAgent(model: model, instructions: "you are a helpful research assistant, keep answers brief");

Console.WriteLine(await agent.RunAsync("In two sentences, what is retriveval augemented generation"));
Console.ReadLine();
 


