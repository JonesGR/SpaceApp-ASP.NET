using SpaceWebApp;
using SpaceWebApp.Data;
using SpaceWebApp.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
builder.SeedDb();


var app = builder.Build();

app.MapRocketEndpoints();

app.MigrateDb();
 
app.Run();
