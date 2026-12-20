using UserApp;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var app = builder.Build();

// auth + logging middleware
app.UseMiddleware<AuthMiddleware>();

app.MapControllers();

app.Run();
