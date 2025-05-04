using Newtonsoft.Json;

namespace ConsoleRoguelike.Demo.Worlds.MapBuilding.Ogmo;

public class OgmoEntity
{
    public string Name { get; set; }
    public int Id { get; set; }
    [JsonProperty(PropertyName = "_eid")]
    public int EId { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public int OriginX { get; set; }
    public int OriginY { get; set; }
    //Dictionary<string, string> Values { get; set; }
    //Create an "EntityValues" class and read values into it.
}