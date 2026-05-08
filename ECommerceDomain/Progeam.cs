using ECommerceDomain.Api.Endpoints;
using ECommerceDomain.Api.Middleware;
using ECommerceDomain.Application;
using ECommerceDomain.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.MapGet("/", () => Results.Redirect("/swagger/index.html"));
app.MapGet("/health", () => "ECommerce API is running");
app.MapProductEndpoints();


app.Run();