using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Combat.OnHitEffects;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Enchantments;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;
using ConsoleRoguelike.Demo.Trading;
using ConsoleRoguelike.Demo.Worlds.MapBuilding;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Attributes;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.Worlds;
using RandomNameGeneratorLibrary;

namespace ConsoleRoguelike.Demo.Worlds;

public class WorldGenerator
{
    private readonly ItemGenerator _itemGenerator;

    public WorldGenerator()
    {
        _itemGenerator = new ItemGenerator();
    }

    public World Generate()
    {
        //OldMapGenerator mapGenerator = new OldMapGenerator();
        MapLoader mapLoader = new MapLoader();
        PlayerCharacter hero = CreateHero();
        hero.AlterBaseSkill(CharacterSkill.RedMagic, 0.26f, new EventBag());
        TileMap tileMap = mapLoader.LoadMap("ConsoleRoguelike.Demo.Files.Ogmo.Levels.Lindernix.json");
        tileMap.AddInhabitant(hero, new Point(5, 5));
        //CreateNpcs(tileMap);
        WorldProperties worldProperties = new WorldProperties(CreateAbilities());

        return new World(tileMap, hero, worldProperties);
    }

    private static CharacterAbilities CreateAbilities()
    {
        CharacterAbilities abilities = new CharacterAbilities();

        var interfaceType = typeof(CharacterAbility);
        var types = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(s => s.GetTypes())
            .Where(p => interfaceType.IsAssignableFrom(p) && !p.IsInterface && !p.IsAbstract);

        foreach (Type type in types)
        {
            abilities.AddAbility((CharacterAbility)Activator.CreateInstance(type));
        }

        return abilities;
    }

    private PlayerCharacter CreateHero()
    {
        PlayerCharacter hero = new Hero("Potamia", 100, 100);
        hero.AlterBonusSkill(CharacterSkill.GreenMagic, 10, new EventBag());
        hero.AlterBonusSkill(CharacterSkill.RedMagic, 10, new EventBag());
        hero.AlterBonusSkill(CharacterSkill.BlackMagic, 10, new EventBag());
        hero.AlterBonusSkill(CharacterSkill.BlueMagic, 10, new EventBag());
        //hero.AlterSkill(CharacterSkill.Persuasion, 100, new EventBag());
        ShortSword sword1 = _itemGenerator.GenerateShortSword();
        sword1.AddCharacterMutator(new AttributeMutator(CharacterAttribute.Strength, 1));
        sword1.AddCharacterMutator(new AttributeMutator(CharacterAttribute.Vitality, 2));
        sword1.AddCharacterMutator(new AttributeMutator(CharacterAttribute.Agility, -1));
        sword1.AddCharacterMutator(new MaxResourceValueMutator(CharacterResource.BlueMana, 5));
        sword1.AddCharacterMutator(new MaxResourceValueMutator(CharacterResource.BlackMana, 6));
        sword1.AddCharacterMutator(new MaxResourceValueMutator(CharacterResource.RedMana, 7));
        sword1.AddCharacterMutator(new MaxResourceValueMutator(CharacterResource.GreenMana, 9));
        sword1.AddCharacterMutator(new BonusSkillMutator(CharacterSkill.BluntWeapons, 2));
        sword1.AddCharacterMutator(new BonusSkillMutator(CharacterSkill.HeavyArmor, 12));
        sword1.AddOnHitEffect(new DealDamageOnHitEffect(DamageType.Magical, 5));
        
        hero.AddItem(sword1);

        Item longSword = _itemGenerator.GenerateLongSword();
        longSword.SetEnchantment(new ArcanistEnchantment());
        Item leatherArmor = _itemGenerator.GenerateLeatherArmor();
        leatherArmor.SetEnchantment(new WardingEnchantment());
        Item plateArmor = _itemGenerator.GeneratePlateArmor();
        plateArmor.SetEnchantment(new ArchmageEnchantment());
        hero.AddItem(longSword);
        hero.AddItem(leatherArmor);
        hero.AddItem(plateArmor);

        Item goldenLongSword = _itemGenerator.GenerateLongSword();
        goldenLongSword.SetEnchantment(new GildedEnchantment());

        hero.AddItem(goldenLongSword);

        for (int i = 0; i < 50; i++)
        {
            hero.AddItem(_itemGenerator.GenerateApple());
        }

        for (int i = 0; i < 4; i++)
        {
            hero.AddItem(_itemGenerator.GeneratePurpleBerry());
        }

        for (int i = 0; i < 5; i++)
        {
            hero.AddItem(_itemGenerator.GenerateRedPotion());
            hero.AddItem(_itemGenerator.GenerateBluePotion());
            hero.AddItem(_itemGenerator.GenerateGreenPotion());
            hero.AddItem(_itemGenerator.GenerateBlackPotion());
        }

        
        hero.AddItem(_itemGenerator.GenerateSparkWand());
        hero.AddItem(_itemGenerator.GenerateSparkWand());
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
        Random rnd = new Random();

        for (int i = 0; i < rnd.Next(25); i++)
        {
            wares.AddItem(_itemGenerator.GenerateApple());
        }

        for (int i = 0; i < rnd.Next(5); i++)
        {
            wares.AddItem(_itemGenerator.GeneratePlateArmor());
        }

        for (int i = 0; i < rnd.Next(5); i++)
        {
            wares.AddItem(_itemGenerator.GenerateLeatherArmor());
        }

        for (int i = 0; i < rnd.Next(5); i++)
        {
            wares.AddItem(_itemGenerator.GenerateLongSword());
        }

        for (int i = 0; i < rnd.Next(5); i++)
        {
            wares.AddItem(_itemGenerator.GenerateShortSword());
        }

        tileMap.AddInhabitant(new WeaponRack(wares, new ResourceI(10, 10), new Citizen("TRADER")), new Point(29, 30));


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
            citizen.AddItem(_itemGenerator.GenerateApple());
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
            bandit.AddItem(_itemGenerator.GenerateApple());
        }   
        tileMap.AddInhabitant(bandit, GetRandomEmptyPosition(tileMap));
    }

    private static Point GetRandomEmptyPosition(TileMap tileMap)
    {
        return tileMap.GetRandomTilePosition(x => x is Tile.StoneFloor, x => !tileMap.IsOccupied(x));
    }
}