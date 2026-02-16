using livequeriesdemo;
using Microsoft.EntityFrameworkCore;
using server;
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
builder.Services.AddCors();

var app = builder.Build();

app.UseCors(_ => _.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin().SetIsOriginAllowed(_ => true));

app.UseOpenApi();
app.UseSwaggerUi();
app.MapControllers();
await app.GenerateApiClientsFromOpenApi("./client/src/generated-client.ts", "./openapi.json");
app.Run();