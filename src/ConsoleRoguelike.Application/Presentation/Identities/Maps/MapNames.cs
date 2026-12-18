using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.Application.Presentation.Identities.Maps;

public static class MapNames
{
    public static string Get(TileMap map) => GameTexts.Instance.Get(map.NameId switch
    {
        "lindernix" => "world-map-lindernix",
        "castle-dungeon" => "world-map-castle-dungeon",
        "north-forest" => "world-map-north-forest",
        "northeast-forest" => "world-map-northeast-forest",
        "east-forest" => "world-map-east-forest",
        "southeast-forest" => "world-map-southeast-forest",
        "south-forest" => "world-map-south-forest",
        "southwest-forest" => "world-map-southwest-forest",
        "west-forest" => "world-map-west-forest",
        "northwest-forest" => "world-map-northwest-forest",
        "north-cavern" => "world-map-north-cavern",
        "northeast-cavern" => "world-map-northeast-cavern",
        "east-cavern" => "world-map-east-cavern",
        "southeast-cavern" => "world-map-southeast-cavern",
        "south-cavern" => "world-map-south-cavern",
        "southwest-cavern" => "world-map-southwest-cavern",
        "west-cavern" => "world-map-west-cavern",
        "northwest-cavern" => "world-map-northwest-cavern",
        _ => "ui-map-title",
    });
}
