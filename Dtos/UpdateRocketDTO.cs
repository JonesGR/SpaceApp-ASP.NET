using System.ComponentModel.DataAnnotations;
using SpaceWebApp.Enums;

namespace SpaceWebApp.Dtos;

public record UpdateRocketDTO
(
    [Required][StringLength(50)] string Name,
    [Required] int EngineTypeId,
    DateOnly ProductionDate
);
