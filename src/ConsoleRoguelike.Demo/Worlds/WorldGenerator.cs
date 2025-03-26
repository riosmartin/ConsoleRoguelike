using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.Trades;
using ConsoleRoguelike.GameRules.Worlds;
using RandomNameGeneratorLibrary;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.Demo.Skills.Abilities;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Demo.Worlds;

public class WorldGenerator
{
    public World Generate()
    {
        MapGenerator mapGenerator = new MapGenerator();
        Hero hero = CreateHero();
        TileMap tileMap = mapGenerator.Generate(160, 70);
        tileMap.AddInhabitant(hero, new Point(30, 30));
        CreateNpcs(tileMap);
        WorldProperties worldProperties = new WorldProperties(CreateAbilities());

        return new World(tileMap, hero, worldProperties);
    }

    private CharacterAbilities CreateAbilities()
    {
        CharacterAbilities abilities = new CharacterAbilities();
        abilities.AddAbility(new SelfHealingAbility());
        abilities.AddAbility(new DealDamageTargetAbility());
        return abilities;

    }

    private Hero CreateHero()
    {
        Hero hero = new Hero(10, 2);
        //hero.AlterSkill(CharacterSkill.Persuasion, 100, new EventBag());
        ShortSword sword1 = new ShortSword(100);
        sword1.AddMutator(new AttributeMutator(CharacterAttribute.Strength, 1));
        sword1.AddMutator(new AttributeMutator(CharacterAttribute.Vitality, 2));
        sword1.AddMutator(new AttributeMutator(CharacterAttribute.Agility, -1));
        sword1.AddMutator(new MaxResourceValueMutator(CharacterResource.BlueMana, 5));
        sword1.AddMutator(new MaxResourceValueMutator(CharacterResource.BlackMana, 6));
        sword1.AddMutator(new MaxResourceValueMutator(CharacterResource.RedMana, 7));
        sword1.AddMutator(new MaxResourceValueMutator(CharacterResource.GreenMana, 9));
        sword1.AddMutator(new SkillMutator(CharacterSkill.BluntWeapons, 2));
        sword1.AddMutator(new SkillMutator(CharacterSkill.HeavyArmor, 12));

        hero.AddItem(sword1);
        hero.AddItem(new Apple());
        hero.AddItem(new Apple());
        hero.AddItem(new Apple());
        hero.AddItem(new ShortSword(80));
        hero.AddItem(new ShortSword(60));
        hero.AddItem(new ShortSword(40));
        hero.AddItem(new ShortSword(20));
        hero.AddItem(new LeatherArmor());
        hero.AddItem(new LongSword(40));
        hero.AddItem(new PlateArmor());
        hero.AddItem(new PlateArmor());
        hero.AddItem(new Apple());
        hero.AddItem(new Apple());
        hero.AddItem(new PlateArmor());
        hero.AddItem(new LongSword(50));
        hero.AddItem(new LongSword(75));
        hero.AlterResourceMaxValue(CharacterResource.RedMana, 10, new EventBag());
        hero.AlterResourceMaxValue(CharacterResource.BlackMana, 10, new EventBag());
        hero.AlterResourceMaxValue(CharacterResource.BlueMana, 10, new EventBag());
        hero.AlterResourceMaxValue(CharacterResource.GreenMana, 10, new EventBag());
        hero.AlterResourceCurrentValue(CharacterResource.RedMana, 10, new EventBag());
        hero.AlterResourceCurrentValue(CharacterResource.BlackMana, 10, new EventBag());
        hero.AlterResourceCurrentValue(CharacterResource.BlueMana, 10, new EventBag());
        hero.AlterResourceCurrentValue(CharacterResource.GreenMana, 10, new EventBag());
        return hero;
    }

    private void CreateNpcs(TileMap tileMap)
    {
        ItemContainer wares = new ItemContainer();

        wares.AddItem(new Apple());
        wares.AddItem(new Apple());
        wares.AddItem(new Apple());
        wares.AddItem(new PlateArmor());
        wares.AddItem(new LeatherArmor());
        wares.AddItem(new LongSword());

        tileMap.AddInhabitant(new ShopTradeStand(wares, new ResourceI(10, 10), new Citizen("TRADER")), new Point(29, 30));

        Random rnd = new Random();

        for (int i = 0; i < rnd.Next(10, 20); i++)
        {
            CreateAndSpawnCitizen(tileMap);
        }

        for (int i = 0; i < rnd.Next(2, 4); i++)
        {
            CreateAndSpawnBandit(tileMap);
        }
    }

    private void CreateAndSpawnCitizen(TileMap tileMap)
    {
        Random rnd = new Random();
        IPersonNameGenerator nameGenerator = new PersonNameGenerator();
        Citizen citizen = new Citizen(nameGenerator.GenerateRandomFirstName());
        for (int i = 0; i < rnd.Next(3, 8); i++)
        {
            citizen.AddItem(new Apple());
        }
        tileMap.AddInhabitant(citizen, GetRandomEmptyPosition(tileMap));
    }

    private void CreateAndSpawnBandit(TileMap tileMap)
    {
        Random rnd = new Random();
        IPersonNameGenerator nameGenerator = new PersonNameGenerator();
        Bandit bandit = new Bandit(nameGenerator.GenerateRandomFirstName());
        for (int i = 0; i < rnd.Next(3, 8); i++)
        {
            bandit.AddItem(new ShortSword());
        }
        tileMap.AddInhabitant(bandit, GetRandomEmptyPosition(tileMap));
    }

    private Point GetRandomEmptyPosition(TileMap tileMap)
    {
        return tileMap.GetRandomTilePosition(x => x is Tile.StoneFloor, x => !tileMap.IsOccupied(x));
    }
}