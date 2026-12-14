using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Combat.OnHitEffects;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Enchantments;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;
using ConsoleRoguelike.Demo.Worlds.MapBuilding;
using ConsoleRoguelike.Demo.Worlds.MapGenerators;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Attributes;
using ConsoleRoguelike.GameRules.Characters.Blueprints;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Items.Enchantments;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Worlds;

public class WorldGenerator
{
    private static readonly Point HeroStartingPosition = new Point(5, 32);
    private readonly ItemGenerator _itemGenerator;
    private readonly Random _random = new Random();

    public WorldGenerator()
    {
        _itemGenerator = new ItemGenerator();
    }

    /// <summary>
    /// The registries of the Demo content: abilities, enchantments, item types and humanoid blueprints. A world restored from a
    /// snapshot gets them from here, since they aren't part of its state.
    /// </summary>
    public WorldProperties CreateWorldProperties()
    {
        return new WorldProperties(CreateAbilities(), CreateItemEnchantments(), CreateItemTypes(), CreateHumanoidBlueprints());
    }

    /// <summary>
    /// Generates a world for a single player.
    /// </summary>
    public World Generate()
    {
        return Generate(new List<string> { "Potamia" });
    }

    /// <summary>
    /// Generates a world with one hero per player name. The heroes start next to each other, in the order of the names.
    /// </summary>
    public World Generate(List<string> playerNames)
    {
        if (playerNames is null || !playerNames.Any())
            throw new ArgumentException("A world needs at least one player", nameof(playerNames));

        return GenerateWithCharacters(playerNames.Select(CreateHero).ToList());
    }

    public World GenerateWithCharacters(List<PlayerCharacter> heroes)
    {
        MapLoader mapLoader = new MapLoader();
        World world = new World(heroes, CreateWorldProperties());
        TileMap tileMap = mapLoader.LoadMap("ConsoleRoguelike.Demo.Files.Ogmo.Levels.Lindernix.json", world);
        TileMap castle = AddCastle(tileMap);
        OverworldGenerator overworldGenerator = new OverworldGenerator(_random);
        overworldGenerator.Surround(tileMap);
        foreach (PlayerCharacter hero in heroes)
        {
            Point position = tileMap.GetNearestFreePosition(HeroStartingPosition);
            if (position == Point.None)
                throw new InvalidOperationException("There is no room to place the starting party");
            tileMap.AddInhabitant(hero, position);
        }
        Populate(world, tileMap, castle, overworldGenerator);
        world.SetMap(tileMap);
        world.Initialize();
        return world;
    }

    /// <summary>
    /// The entrance to the castle is in the road at the north of the central fountain.
    /// </summary>
    private TileMap AddCastle(TileMap lindernix)
    {
        TileMap castle = new CastleMapGenerator(OverworldGenerator.MapWidth, OverworldGenerator.MapHeight, _random).Generate();
        MapExit lindernixExit = new MapExit(lindernix, new Point(121, 29), new Point(121, 28));
        MapExit castleExit = new TransitionPlacer(castle, _random).PlaceExit();

        lindernixExit.ConnectWith(castleExit, Tile.CastleEntrance, Tile.Passage);

        return castle;
    }

    private void Populate(World world, TileMap lindernix, TileMap castle, OverworldGenerator overworldGenerator)
    {
        MapPopulator mapPopulator = new MapPopulator(world, _random);
        mapPopulator.PopulateWithGuards(lindernix);
        mapPopulator.PopulateWithGuards(castle);

        foreach (TileMap forest in overworldGenerator.Forests)
        {
            mapPopulator.PopulateForest(forest);
        }

        foreach (TileMap cavern in overworldGenerator.Caverns)
        {
            mapPopulator.PopulateCavern(cavern);
        }
    }

    private static CharacterAbilities CreateAbilities()
    {
        var interfaceType = typeof(CharacterAbility);
        var types = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(s => s.GetTypes())
            .Where(p => interfaceType.IsAssignableFrom(p) && !p.IsInterface && !p.IsAbstract);

        Dictionary<Type, CharacterAbility> abilities = new Dictionary<Type, CharacterAbility>();

        foreach (Type type in types)
        {
            abilities.Add(type, (CharacterAbility)Activator.CreateInstance(type));
        }
        CharacterAbilities characterAbilities = new CharacterAbilities(abilities);

        return characterAbilities;
    }

    private static ItemEnchantments CreateItemEnchantments()
    {
        var interfaceType = typeof(ItemEnchantment);
        var types = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(s => s.GetTypes())
            .Where(p => interfaceType.IsAssignableFrom(p) && !p.IsInterface && !p.IsAbstract);

        List<ItemEnchantment> enchantments = new List<ItemEnchantment>();

        foreach (Type type in types)
        {
            enchantments.Add((ItemEnchantment)Activator.CreateInstance(type));
        }
        ItemEnchantments itemEnchantments = new ItemEnchantments(enchantments);

        return itemEnchantments;
    }

    private static List<Type> CreateItemTypes()
    {
        var interfaceType = typeof(Item);
        var types = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(s => s.GetTypes())
            .Where(p => interfaceType.IsAssignableFrom(p) && !p.IsInterface && !p.IsAbstract)
            .ToList();

        return types;
    }

    private static Dictionary<Type, HumanoidBlueprint> CreateHumanoidBlueprints()
    {
        var interfaceType = typeof(HumanoidBlueprint);
        var types = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(s => s.GetTypes())
            .Where(p => interfaceType.IsAssignableFrom(p) && !p.IsInterface && !p.IsAbstract)
            .ToList();

        Dictionary<Type, HumanoidBlueprint> blueprints = new Dictionary<Type, HumanoidBlueprint>();
        foreach (Type type in types)
        {
            HumanoidBlueprint blueprint = (HumanoidBlueprint)Activator.CreateInstance(type);
            blueprints.Add(blueprint.HumanoidType, blueprint);
        }

        return blueprints;
    }

    

    private PlayerCharacter CreateHero(string name)
    {
        PlayerCharacter hero = new Hero(Guid.NewGuid(), name, 100, 100);
        hero.AlterGold(500, new EventBag());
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
        sword1.SetEnchantment(new ScoutingEnchantment());
        
        hero.AddItem(sword1);
        hero.EquipItem(sword1, BodyPart.MainHand, new EventBag());

        Item longSword = _itemGenerator.GenerateLongSword();
        longSword.SetEnchantment(new ArcanistEnchantment());
        hero.AddItem(longSword);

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
    /*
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
    }*/

    /*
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
    }*/
}
