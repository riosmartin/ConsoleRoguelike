using ConsoleRoguelike.GameRules.Items.Blueprints;

namespace ConsoleRoguelike.Demo.Characters.Blueprints;

public class BankerBlueprint : BaseTraderBlueprint
{
    //It buys nothing, and the party's gold is in the vault.
    private const int Gold = 0;

    private static readonly List<BlueprintExecutor> _stock = new List<BlueprintExecutor>();

    public BankerBlueprint() : base(typeof(Banker), Gold, _stock)
    {

    }
}
