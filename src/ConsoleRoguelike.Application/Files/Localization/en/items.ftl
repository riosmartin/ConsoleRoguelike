## Items. $count is how many there are. The gender "plural" is for the ones that take no article ("You bought Gloves").

item-RawMeat = Raw Meat
    .description = A slab of freshly cut meat, still dripping with blood and exuding a strong iron-rich scent. Best cooked before consumption
    .use = Restores { $foodRestoration }{ RESOURCE("Food") } and has 10% chance to apply a disease

item-RottenMatter = Rotten Matter
    .description = A mass of rotting organic remains, from decayed meat to spoiled fruits and vegetables
    .use = Restores { $foodRestoration }{ RESOURCE("Food") } & has 75% of applying a disease

item-BlackPotion = { $count ->
    [one] Black Potion
   *[other] Black Potions
}
    .description = A flask with a bubbling dense black-tinted syrup inside
    .use = Restores { $manaRestoration }{ $manaSymbols }

item-RedPotion = { $count ->
    [one] Red Potion
   *[other] Red Potions
}
    .description = A flask with a red liquid
    .use = Restores { $manaRestoration }{ $manaSymbols }

item-BluePotion = { $count ->
    [one] Blue Potion
   *[other] Blue Potions
}
    .description = A flask with a shining blue substance. Inside you can see shapes forming and dissolving sporadically
    .use = Restores { $manaRestoration }{ $manaSymbols }

item-GreenPotion = { $count ->
    [one] Green Potion
   *[other] Green Potions
}
    .description = A flask with swirling green lights flowing in a green foamy mixture
    .use = Restores { $manaRestoration }{ $manaSymbols }

item-MulticolorPotion = { $count ->
    [one] Multicolor potion
   *[other] Multicolor potions
}
    .description = A flask with an ever color-changing substance inside. Its contents also seem to randomly shift between liquid and gaseous
    .use = Restores { $manaRestoration }{ $manaSymbols }

item-EmptyFlask = { $count ->
    [one] Empty Flask
   *[other] Empty Flasks
}
    .description = A small glass flask, empty after its potion was drunk. A faint smell of its former contents still lingers inside

item-BlackBerry = { $count ->
    [one] Black Berry
   *[other] Black Berries
}
    .description = A little black fruit
    .use = Restores { $manaRestoration }{ RESOURCE("BlackMana") } & { $foodRestoration }{ RESOURCE("Food") }

item-RedBerry = { $count ->
    [one] Red Berry
   *[other] Red Berries
}
    .description = A little red fruit
    .use = Restores { $manaRestoration }{ RESOURCE("RedMana") } & { $foodRestoration }{ RESOURCE("Food") }

item-BlueBerry = { $count ->
    [one] Blue Berry
   *[other] Blue Berries
}
    .description = A little blue fruit
    .use = Restores { $manaRestoration }{ RESOURCE("BlueMana") } & { $foodRestoration }{ RESOURCE("Food") }

item-GreenBerry = { $count ->
    [one] Green Berry
   *[other] Green Berries
}
    .description = A little green fruit
    .use = Restores { $manaRestoration }{ RESOURCE("GreenMana") } & { $foodRestoration }{ RESOURCE("Food") }

item-PurpleBerry = { $count ->
    [one] Purple Berry
   *[other] Purple Berries
}
    .description = A small, coal-smelling purple berry
    .use = Cures Poison

item-Apple = { $count ->
    [one] Apple
   *[other] Apples
}
    .description = A small and delicious apple
    .use = Restores { $foodRestoration }{ RESOURCE("Food") }

item-BroadSword = { $count ->
    [one] Broad Sword
   *[other] Broad Swords
}
    .description = A sturdy, wide-bladed sword, forged for brute force and battlefield endurance

item-Claymore = { $count ->
    [one] Claymore
   *[other] Claymores
}
    .description = A massive two-handed sword born from the highlands and battlefields of rugged warriors, the claymore is a weapon of dominance stretching nearly five feet in total length

item-Gladius = { $count ->
    [one] Gladius
   *[other] Gladii
}
    .description = Short, brutal and efficient, the gladius is a sword built for tight ranks and quick kills

item-GreatSword = { $count ->
    [one] Great Sword
   *[other] Great Swords
}
    .description = A towering weapon forged for war, the greatsword is a massive, two-handed blade designed to demolish armor, shields, and bones in a single brutal strike

item-LongSword = { $count ->
    [one] Long Sword
   *[other] Long Swords
}
    .description = A finely balanced weapon favored by knights, mercenaries, and battle-hardened adventurers across the realms

item-Scimitar = { $count ->
    [one] Scimitar
   *[other] Scimitars
}
    .description = Graceful and deadly, the scimitar features a slightly curved, single-edged blade designed for lightning-fast slashes and sweeping arcs

item-ShortSword = { $count ->
    [one] Short Sword
   *[other] Short Swords
}
    .description = Blurring the line between a dagger and a sword, it's designed for quick slashing and thrusting

item-Cinquedea = { $count ->
    [one] Cinquedea
   *[other] Cinquedeas
}
    .description = A wide-bladed dagger with a blade that flares dramatically near the base. Its name meaning 'five fingers' for the width of its root

item-MainGauche = { $count ->
    [one] Main Gauche
   *[other] Main Gauches
}
    .description = A parrying dagger usually used in conjunction with a rapier or other dueling blade. Crafted to catch, trap, or deflect enemy blades

item-Pugio = { $count ->
    [one] Pugio
   *[other] Pugios
}
    .description = A short weapon featuring a leaf-shaped blade with wide shoulders and a sharp tapering point

item-Rondel = { $count ->
    [one] Rondel
   *[other] Rondels
}
    .description = A weapon of cold, surgical precision. Its long, needle-like blade is reinforced for thrusting through armor and flesh

item-Stiletto = { $count ->
    [one] Stiletto
   *[other] Stilettos
}
    .description = A sleek, slender blade made almost exclusively for one thing: Piercing

item-Tomahawk = { $count ->
    [one] Tomahawk
   *[other] Tomahawks
}
    .description = Lightweight and wickedly fast, the tomahawk is a single-handed axe born of survival and ambush

item-HandAxe = { $count ->
    [one] Hand Axe
   *[other] Hand Axes
}
    .description = The hand axe is a no-nonsense weapon. With a single-edged blade and compact haft, it's easy to carry and quick to draw

item-BeardedAxe = { $count ->
    [one] Bearded Axe
   *[other] Bearded Axes
}
    .description = The bearded axe features a distinctive hook-like 'beard' at the base of its blade, giving it both a deadly edge and unexpected utility

item-Hatchet = { $count ->
    [one] Hatchet
   *[other] Hatchets
}
    .description = The hatchet is a smaller cousin to the hand axe, compact enough to hang from a belt or be hidden under a cloak

item-BattleAxe = { $count ->
    [one] Battle Axe
   *[other] Battle Axes
}
    .description = An iconic weapon, heavy-headed and made to shatter armor and bone with a single blow

item-LochaberAxe = { $count ->
    [one] Lochaber Axe
   *[other] Lochaber Axes
}
    .description = A massive poleaxe, forged for breaking ranks and dragging horsemen from their saddles

item-Labrys = { $count ->
    [one] Labrys
   *[other] Labryses
}
    .description = An axe with massive mirrored blades on each side of the haft, allowing for continuous whirling strikes in the hands of a skilled warrior

item-MorningStar = { $count ->
    [one] Morgenstern
   *[other] Morgensterns
}
    .description = A solid metal ball bristling with spikes, mounted on a short haft. It's a weapon of savage elegance

item-Mace = { $count ->
    [one] Mace
   *[other] Maces
}
    .description = Simple, solid, and absolutely unforgiving, the mace is a weapon built to crush

item-SpikedMace = { $count ->
    [one] Spiked Mace
   *[other] Spiked Maces
}
    .description = Blending the crushing force of a mace with the rending bite of a blade, the spiked mace is a cruel hybrid

item-WarHammer = { $count ->
    [one] War Hammer
   *[other] War Hammers
}
    .description = The War Hammer is a tool of precise brutality - a weapon forged to break bones and breach armor with brutal strikes

item-GreatHammer = { $count ->
    [one] Great Hammer
   *[other] Great Hammers
}
    .description = A towering two-handed weapon, the great hammer is pure destructive force given form

item-GreatFlail = { $count ->
    [one] Great Flail
   *[other] Great Flails
}
    .description = The Great Flail is a chaotic juggernaut of a weapon - a long-handled polearm with multiple heavy spiked heads dangling on chains

item-ShortBow = { $count ->
    [one] Short Bow
   *[other] Short Bows
}
    .description = Compact, quick, and easy to handle, the short bow is the weapon of choice for skirmishers, scouts, and agile rangers

item-RecurveBow = { $count ->
    [one] Recurve Bow
   *[other] Recurve Bows
}
    .description = The recurve bow features elegant, outward-curving limbs that store more energy and deliver greater force in a compact frame

item-LongBow = { $count ->
    [one] Long Bow
   *[other] Long Bows
}
    .description = The long bow is a towering weapon of war, standing nearly as tall as its wielder.

item-CrabBow = { $count ->
    [one] Crab Bow
   *[other] Crab Bows
}
    .description = The crab bow is a rare and exotic weapon, known for its short, thick limbs and heavily recurved shape, resembling the claws of its namesake

item-CompoundBow = { $count ->
    [one] Compound Bow
   *[other] Compound Bows
}
    .description = The compound bow uses a system of pulleys, cams, and tension cables to deliver extraordinary power with minimal draw effort

item-HandCrossbow = { $count ->
    [one] Hand Crossbow
   *[other] Hand Crossbows
}
    .description = The hand crossbow is a small, concealable weapon favored by spies, rogues, and assassins

item-Arbalest = { $count ->
    [one] Arbalest
   *[other] Arbalests
}
    .description = The arbalest is the titan of crossbows. Massive, reinforced, and built to launch thick, armor-shredding bolts over long distances

item-LightCrossbow = { $count ->
    [one] Light Crossbow
   *[other] Light Crossbows
}
    .description = The light crossbow is the go-to weapon for militias, travelers, and adventurers, offering a balance of ease and reliability

item-LeverCrossbow = { $count ->
    [one] Lever Crossbow
   *[other] Lever Crossbows
}
    .description = The lever crossbow is a clever and efficient weapon, using a lever action system for quick reloading without compromising power

item-WindlassCrossbow = { $count ->
    [one] Windlass Crossbow
   *[other] Windlass Crossbows
}
    .description = This crossbow has a slower, more deliberate process to reload which provides immense power and armor-piercing capabilities

item-Vest = { $count ->
    [one] Vest
   *[other] Vests
}
    .description = A light armor for protecting the chest area

item-Gloves = Gloves
    .gender = plural
    .description = Soft, warm gloves

item-Boots = Boots
    .gender = plural
    .description = Comfortable boots for travelling

item-Coif = { $count ->
    [one] Coif
   *[other] Coifs
}
    .description = A hood-like headpiece, both protective and fashionable

item-Pants = Pants
    .gender = plural
    .description = A light armor for protecting the legs

item-Platemail = Plate Mail
    .description = A heavy breastplate and backplate set, forged to deflect blades and absorb blows to the torso.

item-Gauntlets = Gauntlets
    .gender = plural
    .description = Hard gloves articulated at the joints, protecting the hands while allowing grip and weapon control

item-Greaves = Greaves
    .gender = plural
    .description = Shin guards that protect the lower legs and feet from strikes

item-Helmet = { $count ->
    [one] Helmet
   *[other] Helmets
}
    .description = A solid steel helm designed to protect the skull and face, often with a visor or nose guard

item-Legguards = Legguards
    .gender = plural
    .description = Plated armor for the thighs and knees, offering strong defense without completely restricting leg movement.

item-Ring = { $count ->
    [one] Ring
   *[other] Rings
}
    .description = A circular band worn on the finger. It may serve as a token of status or for protection

item-Necklace = { $count ->
    [one] Necklace
   *[other] Necklaces
}
    .description = A cord, chain, or band worn around the neck, often adorned with a pendant or charm.

item-SparkWand = { $count ->
    [one] Wand of Sparks
   *[other] Wands of Sparks
}
    .description = A magic wand which emits small energy arcs every once in a while

item-InertWand = { $count ->
    [one] Inert Wand
   *[other] Inert Wands
}
    .description = A wand whose magic has been completely drained. It no longer reacts to any command, though its craftsmanship still holds some value

item-Bread = Bread
    .gender = plural
    .description = A crusty loaf, baked this morning
    .use = Restores { $foodRestoration }{ RESOURCE("Food") }

item-Cheese = Cheese
    .gender = plural
    .description = A wedge of hard cheese that keeps for weeks
    .use = Restores { $foodRestoration }{ RESOURCE("Food") }

item-CookedMeat = Cooked Meat
    .gender = plural
    .description = A piece of meat roasted over the fire
    .use = Restores { $foodRestoration }{ RESOURCE("Food") }

item-Beer = { $count ->
    [one] Beer
   *[other] Beers
}
    .description = A foamy mug of local beer
    .use = Restores { $foodRestoration }{ RESOURCE("Food") }

item-MeatStew = { $count ->
    [one] Meat Stew
   *[other] Meat Stews
}
    .description = A hot stew of meat and vegetables
    .use = Restores { $foodRestoration }{ RESOURCE("Food") }

item-Carrot = { $count ->
    [one] Carrot
   *[other] Carrots
}
    .description = A crunchy orange root, still with some soil on it
    .use = Restores { $foodRestoration }{ RESOURCE("Food") }

item-Potato = { $count ->
    [one] Potato
   *[other] Potatoes
}
    .description = A humble tuber that fills the belly
    .use = Restores { $foodRestoration }{ RESOURCE("Food") }

item-Cabbage = { $count ->
    [one] Cabbage
   *[other] Cabbages
}
    .description = A big head of tightly packed green leaves
    .use = Restores { $foodRestoration }{ RESOURCE("Food") }

item-Tomato = { $count ->
    [one] Tomato
   *[other] Tomatoes
}
    .description = A ripe and juicy red tomato
    .use = Restores { $foodRestoration }{ RESOURCE("Food") }

item-Onion = { $count ->
    [one] Onion
   *[other] Onions
}
    .description = It makes any cook cry, and any dish better
    .use = Restores { $foodRestoration }{ RESOURCE("Food") }

item-Garlic = Garlic
    .gender = plural
    .description = A pungent bulb, said to keep evil things away
    .use = Restores { $foodRestoration }{ RESOURCE("Food") }

item-BlankScroll = { $count ->
    [one] Blank Scroll
   *[other] Blank Scrolls
}
    .description = A scroll without any writing on it

## Item categories

item-category-ConsumablePotion = Consumable - Potion
item-category-ConsumableFoodIngredient = Food - Ingredient
item-category-ConsumableFoodBasic = Food - Basic
item-category-ConsumableDish = Food - Dish
item-category-ConsumableDrink = Food - Drink
item-category-ScrollRed = Scroll - Red
item-category-ScrollGreen = Scroll - Green
item-category-ScrollBlue = Scroll - Blue
item-category-ScrollBlack = Scroll - Black
item-category-WeaponSword = Weapon - Sword
item-category-WeaponAxe = Weapon - Axe
item-category-WeaponBlunt = Weapon - Blunt
item-category-WeaponDagger = Weapon - Dagger
item-category-WeaponBow = Weapon - Bow
item-category-Ammunition = Ammunition
item-category-WeaponCrossbow = Weapon - Crossbow
item-category-Shield = Shield
item-category-ArmorHeavy = Armor - Heavy
item-category-ArmorLight = Armor - Light
item-category-Ring = Ring
item-category-Necklace = Necklace
item-category-Tool = Tool
item-category-Wand = Wand
item-category-Rotten = Rotten Matter
item-category-Valuable = Valuable
item-category-ValuableGold = Valuable - Gold
item-category-Misc = Misc.
item-category-ScrollBlank = Scroll - Blank
item-category-Recipe = Recipe

## Materials. The item name is the one of an item made of it.

material-Iron = Iron
    .item-name = Iron { $itemName }

material-Steel = Steel
    .item-name = Steel { $itemName }

## Fabrics. The item name is the one of an item made of it.

fabric-Cloth = Cloth
    .item-name = Cloth { $itemName }

fabric-Leather = Leather
    .item-name = Leather { $itemName }

fabric-Hardleather = Hardleather
    .item-name = Hardleather { $itemName }

## Enchantments. $itemName already includes the material or fabric.

enchantment-ArcanistEnchantment = { $itemName } of the Arcanist
enchantment-ArchmageEnchantment = { $itemName } of the Archmage
enchantment-WardingEnchantment = { $itemName } of Warding
enchantment-GildedEnchantment = Gilded { $itemName }
enchantment-ScoutingEnchantment = Scouting { $itemName }

## Crafting

item-Hop = { $count ->
    [one] Hop
   *[other] Hops
}
    .description = A green cone from a climbing plant. Bitter on its own, it gives beer its taste
    .use = Restores { $foodRestoration }{ RESOURCE("Food") }

item-Yeast = { $count ->
    [one] Yeast
   *[other] Yeasts
}
    .description = A pale and crumbly paste that is alive. It turns water and grain into something better
    .use = Restores { $foodRestoration }{ RESOURCE("Food") }

item-WoodLog = { $count ->
    [one] Wood Log
   *[other] Wood Logs
}
    .description = A dry piece of a branch, good to burn or to work with

item-WaterFlask = { $count ->
    [one] Water Flask
   *[other] Water Flasks
}
    .description = A flask of clean water, to craft where there is none
    .crafting = emptied

item-Torch = { $count ->
    [one] Torch
   *[other] Torches
}
    .description = Light for the off hand, and fire to craft with until it wears out
    .crafting = -10 condition

item-CampfireKit = { $count ->
    [one] Campfire Kit
   *[other] Campfire Kits
}
    .description = Logs and kindling tied together, ready to be lit on the ground
    .use = Lights a campfire next to you for { $rounds } rounds

item-IronIngot = { $count ->
    [one] Iron Ingot
   *[other] Iron Ingots
}
    .description = A bar of iron, ready for the anvil

item-SteelIngot = { $count ->
    [one] Steel Ingot
   *[other] Steel Ingots
}
    .description = A bar of steel, harder to find and better to forge

item-MeatStewRecipeItem = { $count ->
    [one] Meat Stew Recipe
   *[other] Meat Stew Recipes
}

item-BeerRecipeItem = { $count ->
    [one] Beer Recipe
   *[other] Beer Recipes
}

item-BluePotionRecipeItem = { $count ->
    [one] Blue Potion Recipe
   *[other] Blue Potion Recipes
}

item-ShortSwordRecipeItem = { $count ->
    [one] Short Sword Recipe
   *[other] Short Sword Recipes
}

item-LongSwordRecipeItem = { $count ->
    [one] Long Sword Recipe
   *[other] Long Sword Recipes
}

item-GreatSwordRecipeItem = { $count ->
    [one] Great Sword Recipe
   *[other] Great Sword Recipes
}

item-SparkWandRecipeItem = { $count ->
    [one] Wand of Sparks Recipe
   *[other] Wand of Sparks Recipes
}

# Every recipe item has these
item-recipe =
    .description = A page with steps, amounts and the stains of whoever followed them before
    .use = Read it to learn how to craft: { $recipe }

# The categories of the crafting screen
recipe-category-Survival = Survival
    .description = What keeps you alive away from the city
recipe-category-Food = Food
    .description = Meals worth more than their ingredients
recipe-category-Drinks = Drinks
    .description = Brews to drink
recipe-category-Alchemy = Alchemy
    .description = Potions and other mixtures
recipe-category-Wands = Wands
    .description = Magic put into wands
recipe-category-Scrolls = Scrolls
    .description = Magic written on scrolls
recipe-category-Swords = Swords
    .description = Swords, forged at an anvil
recipe-category-Axes = Axes
    .description = Axes, forged at an anvil
recipe-category-BluntWeapons = Blunt Weapons
    .description = Maces, hammers and flails
recipe-category-Daggers = Daggers
    .description = Short blades
recipe-category-Bows = Bows
    .description = Bows and what they shoot
recipe-category-Crossbows = Crossbows
    .description = Crossbows and what they shoot
recipe-category-HeavyArmor = Heavy Armor
    .description = Protection made of metal
recipe-category-LightArmor = Light Armor
    .description = Protection made of fabric
recipe-category-Jewelry = Jewelry
    .description = Rings and necklaces

# What recipes need besides ingredients, and what gives it. 36 characters at most for the providers.
crafting-source-Fire = Fire
    .providers = hearth, campfire, torch, Spark
crafting-source-Water = Water
    .providers = water, water flask
crafting-source-Anvil = Anvil
    .providers = an anvil nearby

# The groups of ingredients
ingredient-group-Vegetable = Any vegetable
ingredient-group-BaseMetalIngot = Ingots of one metal

## Gathering
item-Pickaxe = { $count ->
    [one] Pickaxe
   *[other] Pickaxes
}
    .description = Used to extract ores from mineral veins

item-FishingRod = { $count ->
    [one] Fishing Rod
   *[other] Fishing Rods
}
    .description = Used to catch fish from river fishing spots

item-CopperOre = { $count ->
    [one] Copper Ore
   *[other] Copper Ores
}
    .description = Copper-bearing ore used to make bronze

item-TinOre = { $count ->
    [one] Tin Ore
   *[other] Tin Ores
}
    .description = Tin-bearing ore used to make bronze

item-Coal = { $count ->
    [one] Coal
   *[other] Pieces of Coal
}
    .description = A mineral fuel used to make steel

item-IronOre = { $count ->
    [one] Iron Ore
   *[other] Iron Ores
}
    .description = Ore used to forge iron ingots

item-BronzeIngot = { $count ->
    [one] Bronze Ingot
   *[other] Bronze Ingots
}
    .description = A bar of bronze, ready for the anvil

item-SmallFish = { $count ->
    [one] Small Fish
   *[other] Small Fish
}
    .description = A small fish that can be eaten raw or cooked
    .use = Restores { $foodRestoration }{ RESOURCE("Food") }

item-BigFish = { $count ->
    [one] Big Fish
   *[other] Big Fish
}
    .description = A large fish that can be eaten raw or cooked
    .use = Restores { $foodRestoration }{ RESOURCE("Food") }

item-CookedFish = { $count ->
    [one] Cooked Fish
   *[other] Cooked Fish
}
    .description = Fish cooked over a fire
    .use = Restores { $foodRestoration }{ RESOURCE("Food") }

material-Bronze = Bronze
    .item-name = Bronze { $itemName }

recipe-category-Ingots = Ingots
    .description = Smelt minerals into bars for forging
ingredient-group-Fish = Any fish

item-Arrow = { $count ->
    [one] Arrow
   *[other] Arrows
}
    .description = A projectile for a bow
item-Bolt = { $count ->
    [one] Bolt
   *[other] Bolts
}
    .description = A projectile for a crossbow

item-AloeVera = { $count ->
    [one] Aloe vera
   *[other] Aloe vera
}
    .description = A medicinal plant used to brew healing potions.

item-ClothRoll = { $count ->
    [one] Cloth roll
   *[other] Cloth rolls
}
    .description = Cloth used to make rope and shelter.

item-Rope = { $count ->
    [one] Rope
   *[other] Ropes
}
    .description = A sturdy rope.

item-Tent = { $count ->
    [one] Tent
   *[other] Tents
}
    .description = A heavy portable shelter for the party.
    .use = Deploy a shelter

item-LightHealingPotion = { $count ->
    [one] Potion of Light Healing
   *[other] Potions of Light Healing
}
    .description = A potion that restores health.
    .use = Restores { $healing }{ RESOURCE("Hp") }


item-TentRecipeItem = { $count ->
    [one] Tent recipe
   *[other] Tent recipes
}

item-Hemp = { $count ->
    [one] Hemp
   *[other] Hemp
}
    .description = Plant fibers used to make rope.

recipe-HempRope = Rope (hemp)

item-OpenFacedHelmet = { $count ->
    [one] Open-Faced Helmet
   *[other] Open-Faced Helmets
}
    .description = Open-Faced Helmet

item-GreatHelm = { $count ->
    [one] Great Helm
   *[other] Great Helms
}
    .description = Great Helm

item-NasalHelm = { $count ->
    [one] Nasal Helm
   *[other] Nasal Helms
}
    .description = Nasal Helm

item-Spangenhelm = { $count ->
    [one] Spangenhelm
   *[other] Spangenhelms
}
    .description = Spangenhelm

item-ChainCoif = { $count ->
    [one] Chain Coif
   *[other] Chain Coifs
}
    .description = Chain Coif

item-Hood = { $count ->
    [one] Hood
   *[other] Hoods
}
    .description = Hood

item-PaddedCap = { $count ->
    [one] Padded Cap
   *[other] Padded Caps
}
    .description = Padded Cap

item-RitualHeadband = { $count ->
    [one] Ritual Headband
   *[other] Ritual Headbands
}
    .description = Ritual Headband

item-MysticHood = { $count ->
    [one] Mystic Hood
   *[other] Mystic Hoods
}
    .description = Mystic Hood

item-RitualCowl = { $count ->
    [one] Ritual Cowl
   *[other] Ritual Cowls
}
    .description = Ritual Cowl

item-Breastplate = { $count ->
    [one] Breastplate
   *[other] Breastplates
}
    .description = Breastplate

item-FullPlate = { $count ->
    [one] Full Plate
   *[other] Full Plates
}
    .description = Full Plate

item-ScaleShirt = { $count ->
    [one] Scale Shirt
   *[other] Scale Shirts
}
    .description = Scale Shirt

item-Chainmail = { $count ->
    [one] Chainmail
   *[other] Chainmails
}
    .description = Chainmail

item-Brigandine = { $count ->
    [one] Brigandine
   *[other] Brigandines
}
    .description = Brigandine

item-Jacket = { $count ->
    [one] Jacket
   *[other] Jackets
}
    .description = Jacket

item-Gambeson = { $count ->
    [one] Gambeson
   *[other] Gambesons
}
    .description = Gambeson

item-ChannelersRobe = { $count ->
    [one] Channeler's Robe
   *[other] Channeler's Robes
}
    .description = Channeler's Robe

item-WardweaversRobe = { $count ->
    [one] Wardweaver's Robe
   *[other] Wardweaver's Robes
}
    .description = Wardweaver's Robe

item-RitualRobe = { $count ->
    [one] Ritual Robe
   *[other] Ritual Robes
}
    .description = Ritual Robe

item-MittenGauntlets = Mitten Gauntlets
    .gender = plural
    .description = Mitten Gauntlets

item-PlateGauntlets = Plate Gauntlets
    .gender = plural
    .description = Plate Gauntlets

item-MailGloves = Mail Gloves
    .gender = plural
    .description = Mail Gloves

item-ScaleGloves = Scale Gloves
    .gender = plural
    .description = Scale Gloves

item-RivetedGloves = Riveted Gloves
    .gender = plural
    .description = Riveted Gloves

item-FingerlessGloves = Fingerless Gloves
    .gender = plural
    .description = Fingerless Gloves

item-ReinforcedGloves = Reinforced Gloves
    .gender = plural
    .description = Reinforced Gloves

item-SilkenWraps = Silken Wraps
    .gender = plural
    .description = Silken Wraps

item-ChannelingGloves = Channeling Gloves
    .gender = plural
    .description = Channeling Gloves

item-RitualGloves = Ritual Gloves
    .gender = plural
    .description = Ritual Gloves

item-Poleyns = Poleyns
    .gender = plural
    .description = Poleyns

item-PlateLegguards = Plate Legguards
    .gender = plural
    .description = Plate Legguards

item-MailLeggings = Mail Leggings
    .gender = plural
    .description = Mail Leggings

item-ScaleLeggings = Scale Leggings
    .gender = plural
    .description = Scale Leggings

item-SplintedLeggings = Splinted Leggings
    .gender = plural
    .description = Splinted Leggings

item-Breeches = Breeches
    .gender = plural
    .description = Breeches

item-PaddedLeggings = Padded Leggings
    .gender = plural
    .description = Padded Leggings

item-MysticTrousers = Mystic Trousers
    .gender = plural
    .description = Mystic Trousers

item-ChannelingSkirt = { $count ->
    [one] Channeling Skirt
   *[other] Channeling Skirts
}
    .description = Channeling Skirt

item-RitualLegwraps = Ritual Legwraps
    .gender = plural
    .description = Ritual Legwraps

item-Sabatons = Sabatons
    .gender = plural
    .description = Sabatons

item-PlateBoots = Plate Boots
    .gender = plural
    .description = Plate Boots

item-MailBoots = Mail Boots
    .gender = plural
    .description = Mail Boots

item-ScaleBoots = Scale Boots
    .gender = plural
    .description = Scale Boots

item-SplintedBoots = Splinted Boots
    .gender = plural
    .description = Splinted Boots

item-SoftShoes = Soft Shoes
    .gender = plural
    .description = Soft Shoes

item-ReinforcedBoots = Reinforced Boots
    .gender = plural
    .description = Reinforced Boots

item-MysticSlippers = Mystic Slippers
    .gender = plural
    .description = Mystic Slippers

item-ChannelingBoots = Channeling Boots
    .gender = plural
    .description = Channeling Boots

item-RitualShoes = Ritual Shoes
    .gender = plural
    .description = Ritual Shoes

item-RedStaff = { $count ->
    [one] Red Staff
   *[other] Red Staves
}
    .description = Red Staff

item-BlueStaff = { $count ->
    [one] Blue Staff
   *[other] Blue Staves
}
    .description = Blue Staff

item-GreenStaff = { $count ->
    [one] Green Staff
   *[other] Green Staves
}
    .description = Green Staff

item-BlackStaff = { $count ->
    [one] Black Staff
   *[other] Black Staves
}
    .description = Black Staff

item-PrismaticStaff = { $count ->
    [one] Prismatic Staff
   *[other] Prismatic Staves
}
    .description = Prismatic Staff

item-Buckler = { $count ->
    [one] Buckler
   *[other] Bucklers
}
    .description = Buckler

item-RoundShield = { $count ->
    [one] Round Shield
   *[other] Round Shields
}
    .description = Round Shield

item-KiteShield = { $count ->
    [one] Kite Shield
   *[other] Kite Shields
}
    .description = Kite Shield

item-TowerShield = { $count ->
    [one] Tower Shield
   *[other] Tower Shields
}
    .description = Tower Shield

item-HardsteelIngot = { $count ->
    [one] Hardsteel Ingot
   *[other] Hardsteel Ingots
}
    .description = Hardsteel Ingot

item-VolcaniteIngot = { $count ->
    [one] Volcanite Ingot
   *[other] Volcanite Ingots
}
    .description = Volcanite Ingot

item-LeatherRoll = { $count ->
    [one] Leather Roll
   *[other] Leather Rolls
}
    .description = Leather Roll

item-HardleatherRoll = { $count ->
    [one] Hardleather Roll
   *[other] Hardleather Rolls
}
    .description = Hardleather Roll

item-ElegantLeatherRoll = { $count ->
    [one] Elegant Leather Roll
   *[other] Elegant Leather Rolls
}
    .description = Elegant Leather Roll

item-MagicLeatherRoll = { $count ->
    [one] Magic Leather Roll
   *[other] Magic Leather Rolls
}
    .description = Magic Leather Roll

item-category-WeaponStaff = Staves

item-category-ArmorMedium = Armor - Medium

item-category-ArmorRobe = Armor - Robes

material-Hardsteel = Hardsteel
    .item-name = Hardsteel { $itemName }

material-Volcanite = Volcanite
    .item-name = Volcanite { $itemName }

fabric-ElegantLeather = Elegant leather
    .item-name = Elegant leather { $itemName }

fabric-MagicLeather = Magic leather
    .item-name = Magic leather { $itemName }

ingredient-group-BaseFabricRoll = Any fabric roll
