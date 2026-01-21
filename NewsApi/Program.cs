using Microsoft.AspNetCore.Mvc;
using NewsApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add HttpClient for proxying to main Umbraco API
builder.Services.AddHttpClient();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

// Note: Full Umbraco integration in a separate project requires extensive setup:
// - Database context and connections
// - Caching infrastructure
// - Security and authentication systems
// - Content type configurations
// - Runtime initialization and middleware
//
// For production use, consider:
// 1. Using the main Umbraco project (already working)
// 2. Using direct database access with Dapper/Entity Framework
// 3. Using the proxy approach (HTTP calls to main API)
// 4. Setting up a minimal Umbraco runtime (very complex)
