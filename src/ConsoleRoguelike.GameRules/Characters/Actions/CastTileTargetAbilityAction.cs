using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class CastTileTargetAbilityAction : CharacterAction
{
    public Character Caster { get; private set; }
    public TileTargetAbility Ability { get; private set; }
    public Point TargetTile { get; private set; }
    public Dictionary<CharacterResource, int> ActionCosts { get; private set;  }

    public CastTileTargetAbilityAction(Character caster, TileTargetAbility ability, Point targetTile)
    {
        Caster = caster ?? throw new ArgumentNullException(nameof(caster));
        Ability = ability ?? throw new ArgumentNullException(nameof(ability));
        ActionCosts = new Dictionary<CharacterResource, int> { { CharacterResource.Sp, 1 } };
        TargetTile = targetTile;
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Ability.Cast(performer, TargetTile, world, eventBag);
    }

    public ActionResult Validate(Character performer, World world)
    {
        return Ability.ValidateCasting(performer, TargetTile, world);
    }
}