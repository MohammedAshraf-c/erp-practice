var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => "ERP Sample Application is Running!");

app.MapGet("/health", () => "Healthy");

app.Run();
