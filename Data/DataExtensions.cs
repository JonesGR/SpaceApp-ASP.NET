using System;
using Microsoft.EntityFrameworkCore;
using SpaceWebApp.Models;

namespace SpaceWebApp.Data;

public static class DataExtensions
{
    public static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<SpaceAppContext>();
        dbContext.Database.Migrate();
    }

    public static void SeedDb(this WebApplicationBuilder builder)
    {
        var connString = builder.Configuration.GetConnectionString("SpaceApp");
        builder.Services.AddSqlite<SpaceAppContext>(
        connString,
        optionsAction: options => options.UseSeeding((context, _) =>
        {
            if (!context.Set<EngineType>().Any())
            {
                context.Set<EngineType>().AddRange(
                    new EngineType {Name = "Ion"},
                    new EngineType {Name = "Hydrogen"},
                    new EngineType {Name = "SolidFuel"},
                    new EngineType {Name = "Oil"}
                );

                context.SaveChanges();
            }
        })
        );
    }
}
