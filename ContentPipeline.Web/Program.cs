using Azure.AI.Projects;
using Azure.Identity;
using ContentPipeline.Core.Pipeline;
using ContentPipeline.Pipeline;
using ContentPipeline.Web.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var endpoint = config["FOUNDRY_PROJECT_ENDPOINT"]
        ?? throw new InvalidOperationException("FOUNDRY_PROJECT_ENDPOINT is not set.");
    var model = config["FOUNDRY_MODEL"]
        ?? throw new InvalidOperationException("FOUNDRY_MODEL is not set.");

    var client = new AIProjectClient(new Uri(endpoint), new AzureCliCredential());
    return new PipelineRunner(client, model);
});
// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
