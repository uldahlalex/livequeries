using livequeriesdemo;
using Microsoft.EntityFrameworkCore;
using StateleSSE.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInMemorySseBackplane();
builder.Services.AddEfRealtime();

builder.Services.AddDbContext<AppDb>(((provider, optionsBuilder) =>
{
    optionsBuilder.UseInMemoryDatabase("quickstart");
    optionsBuilder.AddEfRealtimeInterceptor(provider);
}));
builder.Services.AddOpenApiDocument();
builder.Services.AddControllers();

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.UseOpenApi();
app.UseSwaggerUi();
app.MapControllers();
app.Run();