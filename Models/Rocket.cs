using System;

namespace SpaceWebApp.Models;

public class Rocket
{
    public int Id {get; set;}
    public required string Name {get; set;}
    public EngineType? EngineType {get; set;}
    public int EngineTypeId {get; set;}
    public DateOnly ProductionDate {get; set;}

}
