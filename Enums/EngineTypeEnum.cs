using System.Text.Json.Serialization;

namespace SpaceWebApp.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum EngineTypeEnum
{
    
    Ion,
    Hydrogen,
    SolidFuel
}
