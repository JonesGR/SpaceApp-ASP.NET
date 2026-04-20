using SpaceWebApp.Enums;

namespace SpaceWebApp.Dtos;

public record RocketSummaryDTO
(
    int Id,
    string Name,
    EngineTypeEnum EngineType,
    DateOnly ProductionDate
);
