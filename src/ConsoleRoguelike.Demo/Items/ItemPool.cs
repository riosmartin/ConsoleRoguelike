using ConsoleRoguelike.Demo.Items.Jewelries;
using ConsoleRoguelike.Demo.Items.Recipes;
using ConsoleRoguelike.GameRules.Combat;

namespace ConsoleRoguelike.Demo.Items;

/// <summary>
/// A kind of items. It has no list of types: they are found among all the item types of the game, so a new item is in the pools
/// of its kind without changing anything else.
/// </summary>
public class ItemPool
{
    public static readonly ItemPool Weapons = new ItemPool(x => x.IsAssignableTo(typeof(MeleeWeapon)) || x.IsAssignableTo(typeof(RangedWeapon)));
    public static readonly ItemPool Armors = new ItemPool(x => x.IsAssignableTo(typeof(Armor)) && !x.IsAssignableTo(typeof(BaseJewelry)));
    public static readonly ItemPool WeaponsAndArmors = new ItemPool(x => Weapons.Contains(x) || Armors.Contains(x));
    public static readonly ItemPool Potions = new ItemPool(x => x.IsAssignableTo(typeof(BasePotion)));
    public static readonly ItemPool Berries = new ItemPool(x => x.IsAssignableTo(typeof(Berry)));
    public static readonly ItemPool Wands = new ItemPool(x => x.IsAssignableTo(typeof(BaseMagicWand)));
    public static readonly ItemPool Scrolls = new ItemPool(x => x.IsAssignableTo(typeof(BaseScroll)));
    public static readonly ItemPool FoodIngredients = new ItemPool(x => x.IsAssignableTo(typeof(FoodIngredient)));
    public static readonly ItemPool BasicFood = new ItemPool(x => x.IsAssignableTo(typeof(BaseFoodBasic)));
    public static readonly ItemPool Dishes = new ItemPool(x => x.IsAssignableTo(typeof(BaseDish)));
    public static readonly ItemPool Drinks = new ItemPool(x => x.IsAssignableTo(typeof(BaseDrink)));
    public static readonly ItemPool Jewelry = new ItemPool(x => x.IsAssignableTo(typeof(BaseJewelry)));
    public static readonly ItemPool MetalIngots = new ItemPool(x => x.IsAssignableTo(typeof(BaseMetalIngot)));
    public static readonly ItemPool RawMinerals = new ItemPool(x => x.IsAssignableTo(typeof(RawMineral)));
    public static readonly ItemPool Recipes = new ItemPool(x => x.IsAssignableTo(typeof(BaseRecipeItem)));
    public static readonly ItemPool CookingRecipes = new ItemPool(x => x.IsAssignableTo(typeof(BaseCookingRecipeItem)));
    public static readonly ItemPool AlchemyRecipes = new ItemPool(x => x.IsAssignableTo(typeof(BaseAlchemyRecipeItem)));
    public static readonly ItemPool SmithingRecipes = new ItemPool(x => x.IsAssignableTo(typeof(BaseSmithingRecipeItem)));
    public static readonly ItemPool MagicRecipes = new ItemPool(x => x.IsAssignableTo(typeof(BaseMagicRecipeItem)));

    private readonly Func<Type, bool> _isOfItsKind;

    private ItemPool(Func<Type, bool> isOfItsKind)
    {
        _isOfItsKind = isOfItsKind;
    }

    public bool Contains(Type itemType)
    {
        return !itemType.IsAbstract && _isOfItsKind(itemType);
    }

    public List<Type> GetTypes(IEnumerable<Type> itemTypes)
    {
        return itemTypes.Where(Contains).ToList();
    }
}
