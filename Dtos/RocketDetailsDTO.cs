using SpaceWebApp.Enums;

namespace SpaceWebApp.Dtos;

public record RocketDetailsDTO
(
    int Id,
    string Name,
    int EngineTypeId,
    DateOnly ProductionDate
);
