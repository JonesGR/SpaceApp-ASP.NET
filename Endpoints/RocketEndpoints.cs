using Microsoft.EntityFrameworkCore;
using SpaceWebApp.Dtos;
using SpaceWebApp.Enums;
using SpaceWebApp.Models;

namespace SpaceWebApp.Endpoints;

public static class RocketEndpoints
{
    const string GetGameEndpointName = "GetGame";
    private static readonly List<RocketSummaryDTO> rockets = [
        new(1, "SaturnV", EngineTypeEnum.Hydrogen, new DateOnly(1967,  1, 1)),
        new(2, "Eclipse", EngineTypeEnum.Ion, new DateOnly(2020,  3, 1))
    ];

    public static void MapRocketEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/rockets");

        // GET /rockets
        group.MapGet("/", async (SpaceAppContext dbContext)  
            => await dbContext.Rockets
                              .Include(rocket => rocket.EngineType)
                              .Select(rocket => new RocketSummaryDTO(
                                rocket.Id,
                                rocket.Name,
                                Enum.Parse<EngineTypeEnum>(rocket.EngineType!.Name),
                                rocket.ProductionDate
                              ))
                              .AsNoTracking()
                              .ToListAsync());

        // GET /rockets/1
        group.MapGet("/{id}", async (int id, SpaceAppContext dbContext) => 
        {
            // RocketDTO? rocket = rockets.Find(rocket => rocket.Id == id);
            // return rocket is null ? Results.NotFound() : Results.Ok(rocket);

            var rocket = await dbContext.Rockets.FindAsync(id);
            
            return rocket is null ? Results.NotFound() : Results.Ok(
                new RocketDetailsDTO(
                    rocket.Id,
                    rocket.Name,
                    rocket.EngineTypeId,
                    rocket.ProductionDate
                )  
            );

        })
        .WithName(GetGameEndpointName);

        // POST /rockets/
        group.MapPost("/", async (CreateRocketDTO newRocket, SpaceAppContext dbContext) =>
        {
            Rocket rocket = new()
            {
                Name = newRocket.Name,
                EngineTypeId = newRocket.EngineTypeId,
                ProductionDate = newRocket.ProductionDate
            }; 
            
            dbContext.Rockets.Add(rocket);
            await dbContext.SaveChangesAsync();

            RocketDetailsDTO rocketDto = new(
                rocket.Id,
                rocket.Name,
                rocket.EngineTypeId,
                rocket.ProductionDate
            );
            

            return Results.CreatedAtRoute(GetGameEndpointName, new {id = rocketDto.Id}, rocketDto);
        });

        // UPDATE POST /rockets/1
        group.MapPost("/{id}", async (int id, UpdateRocketDTO updatedRocket, SpaceAppContext dbContext) =>
        {
            var foundRocket = await dbContext.Rockets.FindAsync(id);

            if (foundRocket is null)
                return Results.NotFound();

            foundRocket.Name = updatedRocket.Name;
            foundRocket.EngineTypeId = updatedRocket.EngineTypeId;
            foundRocket.ProductionDate = updatedRocket.ProductionDate;

            await dbContext.SaveChangesAsync(); 

            return Results.NoContent();
        });

        // DELETE /rockets/1
        group.MapDelete("/{id}", (int id) =>
        {
            rockets.RemoveAll(rocket => rocket.Id == id);
            return Results.NoContent();
        });
    }
}
