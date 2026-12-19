using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Blueprints;

public class CreatureBlueprint
{
    private readonly Type _creatureType;

    public CreatureBlueprint(Type creatureType)
    {
        _creatureType = creatureType ?? throw new ArgumentNullException(nameof(creatureType));
    }

    public Character Create(Guid id, World world)
    {
        Creature creature = (Creature)Activator.CreateInstance(_creatureType, id);
        creature.BindAbilities(world?.Properties?.CharacterAbilities, new Events.EventBag());
        return creature;
    }
}