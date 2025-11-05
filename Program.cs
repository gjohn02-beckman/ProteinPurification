using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.EntityFrameworkCore;
using ProteinPurificationRAG.Data;
using ProteinPurificationRAG.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor()
    .AddHubOptions(options =>
    {
        options.MaximumReceiveMessageSize = 500 * 1024 * 1024;
    });
builder.Services.AddSingleton<WeatherForecastService>();

// Configure Azure OpenAI RAG Service
var azureOpenAIEndpoint = builder.Configuration["AzureOpenAI:Endpoint"]
    ?? throw new InvalidOperationException("AzureOpenAI:Endpoint not configured");
var azureOpenAIKey = builder.Configuration["AzureOpenAI:ApiKey"]
    ?? throw new InvalidOperationException("AzureOpenAI:ApiKey not configured");
var deploymentName = builder.Configuration["AzureOpenAI:DeploymentName"]
    ?? throw new InvalidOperationException("AzureOpenAI:DeploymentName not configured");

builder.Services.AddSingleton<RAGService>(sp =>
    new RAGService(azureOpenAIEndpoint, azureOpenAIKey, deploymentName)
);

// Add Protein Database
builder.Services.AddDbContext<ProteinDbContext>(options =>
    options.UseSqlite("Data Source=proteins.db"));

builder.Services.AddScoped<FastaParserService>();
builder.Services.AddScoped<ProteinImportService>();

var app = builder.Build();

// Initialize database
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ProteinDbContext>();
    db.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

// API endpoint for manual FASTA import
app.MapGet("/api/import-fasta", async (ProteinImportService importService) =>
{
    try
    {
        var fastaPath = Path.Combine(Directory.GetCurrentDirectory(), "uniprot_sprot.fasta");

        if (!File.Exists(fastaPath))
            return Results.BadRequest(new { error = $"FASTA file not found at: {fastaPath}" });

        var (added, skipped) = await importService.ImportFastaFileAsync(fastaPath);
        return Results.Ok(new
        {
            success = true,
            added,
            skipped,
            message = $"✅ Imported {added} proteins, skipped {skipped} duplicates"
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { error = $"Import failed: {ex.Message}" });
    }
});


app.Run();
