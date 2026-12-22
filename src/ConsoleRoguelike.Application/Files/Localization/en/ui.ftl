# The name of this language, as its own speakers write it.
language-name = English

## Main screen

ui-map-title = MAP
ui-rest-title = PARTY REST
ui-rest-duration = { $hours } hours
ui-rest-price = ${ $price } each / ${ $total } total
ui-rest-wake = Wake at { $time }, day { $day }
ui-rest-recovery = Recover up to { $percent }% HP and mana
ui-rest-confirm = Rest
ui-shop-hours = 06:00-20:00
ui-shop-hours-always = Open 24 hours
ui-shop-hours-closed = 06:00-20:00, opens 06:00
ui-log-title = LOGS
ui-character-title = CHARACTER
ui-look-title = TILE
# The lines of the character panel have 22 characters at most
ui-character-none = No target selected
ui-look-no-inhabitant = No inhabitant in sight
ui-look-items = Dropped items: { $count }
ui-character-hostile = Hostile
ui-character-away = Away
ui-character-dead = Dead
ui-turn-hero = Your turn
ui-turn-player = { $player }'s turn
# Every living player is away
ui-turn-waiting = Waiting for players
# In continuous time, while the hero's action waits for the tick
ui-turn-queued = Action queued
time-mode-TurnBased = Turn-based time
time-mode-Continuous = Continuous time
# The button has 20 characters at most
ui-time-switch = [Tab] Switch time
# 1 is the fastest speed of continuous time, and 3 the slowest
ui-speed = [F1][F2] Speed { $speed }

## Conversations

ui-dialog-title = Dialog
ui-dialog-npc = NPC

## Game over

ui-game-over-title = GAME OVER
ui-game-over-hero = You have died
ui-game-over-party = Your party has died
# The buttons have 38 characters at most
ui-game-over-main-menu = [Enter] Back to the main menu
ui-game-over-lobby = [Enter] Back to the lobby

## Titles of the lists

ui-inventory-title = INVENTORY
ui-loot-title = LOOT
ui-steal-title = STEAL
ui-buy-title = BUY
ui-sell-title = SELL
ui-skills-title = SKILLS
ui-details-title = DETAILS

## Columns of the lists. 10 characters at most, except for the first two.

ui-column-item = Item
ui-column-skills = Skills & Abilities
ui-column-weight = Weight
ui-column-condition = Cond.
ui-column-quality = Quality
ui-column-value = Value
ui-column-steal = Steal%
ui-column-buy-price = Buy Price
ui-column-sell-price = Sell Price
ui-not-applicable = N/A

## Rows and footers of the lists

# Several items of the same kind: "3 Apples"
ui-item-stack = { $count } { $item }
# Before the name of an equipped item. 3 characters at most.
ui-equipped-mark = (E)
ui-inventory-footer = < Carrying { $count ->
    [one] { $count } Item
   *[other] { $count } Items
} ({ $weight }kg) and [c:r f:AnsiYellowBright]${ $gold }[c:u] >
ui-trade-footer = < Your Gold : [c:r f:AnsiYellowBright]${ $heroGold }[c:u] - Trader's Gold : [c:r f:AnsiYellowBright]${ $traderGold }[c:u] >
ui-steal-footer = < Your { $stealing } Stealing vs their { $detection } Detection >
ui-casting-footer = < Casting { $ability } >
ui-using-footer = < Using { $item } >
ui-skills-footer = Total Skill lvl : { $level }

## Details of the selection. 46 characters at most.

ui-details-nothing = Nothing selected
ui-no-item-selected = No Item selected
ui-items-selected = { $count ->
    [one] { $count } Item selected
   *[other] { $count } Items selected
}
# These titles have 24 characters at most, and their values go after them
ui-item-weight = Weight :
ui-item-condition = Condition :
ui-item-quality = Quality :
ui-item-value = Value :
ui-item-average-condition = Avg. Condition :
ui-item-average-quality = Avg. Quality :
# With two body parts: "[Can be Equipped on Left Finger, Right Finger]"
ui-item-equippable = [Can be Equipped on { $bodyParts }]
ui-item-two-handed = [Two-handed]
ui-item-defense = [Defense]
ui-item-resistance = { $resistance } : { $value }
ui-item-melee = [Melee]
ui-item-ranged = [Ranged]
ui-item-range = Range: { $range }
ui-item-ammo = Ammo: { $ammo } ({ $count } available)
ui-item-ranged-hit = Hit (point-blank): { $hit }%
ui-item-crit = Crit on hit: { $crit }%
ui-attack-preview-first = First attack
ui-attack-preview-second = Second attack
ui-attack-preview-chances = Hit { $hit }% Crit { $crit }%
ui-attack-preview-damage = Exp. damage: { $expectedDamage }
ui-gather-hint = [H] Gather
ui-gather-title = GATHERING
ui-gather-select = Select a resource
ui-gather-yield = Yield: { $item }
ui-gather-tool = Tool: { $tool }
ui-gather-condition = Condition { $condition } (-{ $cost })
ui-gather-quality = Quality { $min }-{ $max }
ui-item-damage = Damage: { $damage }
ui-item-on-hit = <On Hit>
ui-item-use = [Use]
# What using or casting something costs. $cost is like "5" and the symbol of a resource, joined by "+".
ui-cost = Pay { $cost }
# A bonus or penalty of an item: "+5 Strength". $value has its sign.
ui-mutator = { $value } { $name }
ui-ability-cast = [Cast]
ui-ability-level-required = Skill level { $level } required
ui-ability-not-enough-resources = Not enough resources to cast
ui-skill-trained-by = [Trained By]
ui-skill-level-grants = [Each level grants]
ui-skill-level = Current level : { $level }
ui-skill-level-with-bonus = Current level : { $level } (bonus { $bonus })
ui-skill-xp = Current XP : { $xp }%
ui-skill-mastered = Mastered

## Actions on the selection. 46 characters at most, and 12 for ui-buy and ui-sell.

ui-drop = [G] Drop
ui-drop-all = [G] Drop All
ui-equip = [E] Equip
ui-unequip = [E] Unequip
ui-equip-in = [E] Equip: { $bodyPart }
ui-equip-in-second = [Shift+E] Equip: { $bodyPart }
ui-move-to = [E] Move: { $bodyPart }
ui-move-to-second = [Shift+E] Move: { $bodyPart }
ui-unequip-second = [Shift+E] Unequip
ui-equip-two-handed = [E] Equip: Both hands
ui-use-on-self = [F] Use on self
ui-use-on-tile = [F] Use on tile
ui-use-on-item = [F] Use on item
ui-cast-on-self = [F] Cast on self
ui-cast-on-tile = [F] Cast on tile
ui-cast-on-item = [F] Cast on item
ui-pick-up = [G] Pick Up
ui-pick-all-up = [G] Pick all up
ui-steal = [T] Steal ({ $chance })
ui-steal-all = [T] Steal All ({ $chance })
ui-buy = [B] Buy
ui-buy-not-enough-gold = [B] Buy (Not enough gold)
ui-buy-all = [B] Buy all
ui-buy-all-not-enough-gold = [B] Buy all (Not enough gold)
ui-buy-price = Buy price : ${ $price }
ui-sell = [B] Sell
ui-sell-not-enough-gold = [B] Sell (Trader lacks enough gold)
ui-sell-all = [B] Sell all
ui-sell-all-not-enough-gold = [B] Sell all (Trader lacks enough gold)
ui-sell-price = Sell price : ${ $price }
# The buttons have 38 characters at most
ui-switch-to-sell = [{ $shortcut }] Switch to Sell menu
ui-switch-to-buy = [{ $shortcut }] Switch to Buy menu

## The bank

ui-deposit-title = DEPOSIT
ui-withdraw-title = WITHDRAW
ui-deposit = [B] Deposit
ui-withdraw = [B] Withdraw
ui-deposit-gold = [G] Deposit gold
ui-withdraw-gold = [G] Withdraw gold
ui-gold-amount = Amount of gold
ui-stash-footer = < Your Gold : [c:r f:AnsiYellowBright]${ $heroGold }[c:u] - Stash : [c:r f:AnsiYellowBright]${ $traderGold }[c:u] >
# The buttons have 22 characters at most, and the one to confirm, 18
ui-switch-to-withdraw = [{ $shortcut }] Withdraw
ui-switch-to-deposit = [{ $shortcut }] Deposit
ui-gold-confirm = [Enter] Confirm

## The map board

ui-map-board-title = Map of Lindernix
ui-map-board-armory = Rickard's Armory
ui-map-board-apothecary = Ilvana's Apothecary
ui-map-board-emporium = Arbolo's Emporium
ui-map-board-pantry = Crystalys' Pantry
ui-map-board-jewellery = Voldo's Jewellery
ui-map-board-inn = Inn
ui-map-board-bank = Bank
ui-map-board-castle = Castle and dungeon
ui-map-board-crier = Town crier
ui-map-board-park = Park
ui-map-board-premises = For rent
ui-map-board-general-store = Bob's General Store

## Crafting. 46 characters at most, except the title, the column and the footer.

ui-crafting-title = CRAFTING
ui-column-recipes = Recipes
ui-crafting-footer = < { $known ->
    [one] { $known } recipe known
   *[other] { $known } recipes known
}, { $craftable } craftable >
# At the end of the row of a recipe. 8 characters at most.
ui-crafting-new = New
ui-crafting-nothing-selected = No recipe selected
ui-crafting-empty = No recipes to show
ui-crafting-category-known = Known: { $known } of { $total }
ui-crafting-category-craftable = Can be crafted now: { $craftable }
ui-crafting-makes = [Makes]
ui-crafting-quality = Quality { $quality } (+{ $bonus }% from crafting)
ui-crafting-requires = [Requires]
# The items that would be used. It can take two rows.
ui-crafting-uses = uses: { $items }
ui-crafting-needs = needs { $providers }
ui-crafting-needs-nearby = has to be nearby
ui-crafting-nearby = { $provider }, nearby
# What is used and what happens to it: "Torch, -10 condition"
ui-crafting-spent = { $provider }, { $use }
ui-crafting-craft = [F] Craft
ui-crafting-queued = Queued: { $recipe }
ui-crafting-missing = Missing: { $missing }
ui-crafting-not-enough-resources = Not enough resources to craft
ui-crafting-learn-by-reading = Read its recipe to learn it
# It can take two rows
ui-crafting-learn-by-skill = Learn it with { $skills }, or read its recipe
ui-crafting-skill-level = { $skill } { $level }
ui-crafting-cheapest = [E] Ingredients: cheapest
ui-crafting-most-valuable = [E] Ingredients: most valuable
ui-crafting-hide-unknown = [R] Hide unknown recipes
ui-crafting-show-unknown = [R] Show unknown recipes
ui-crafting-only-craftable-off = [V] Only craftable: off
ui-crafting-only-craftable-on = [V] Only craftable: on

## Crafting in the details of the items

ui-item-crafted-by = Crafted by { $crafter }
ui-item-recipe-known = Already learned
# These can take three rows
ui-item-used-in = Used in: { $recipes }
ui-item-used-in-more = Used in: { $recipes } and { $count } more

ui-unlock-recipe = Recipe
ui-unlock-passive = Passive
ui-unlock-active = Active
ui-passive-active = Active
ui-passive-inactive = Inactive
ui-ability-cooldown = Cooldown: { $rounds } rounds
ui-ability-cooldown-remaining = Ready in { $rounds } rounds
ui-recipe-base-requirement = Base { $skill }: { $level }
ui-recipe-learned = Learned
ui-recipe-unlocked = Unlocked
ui-recipe-locked = Locked
ui-skill-base-level = Base level: { $level }

ui-buff-stealth = Stealth
ui-buff-evasion = Evasion
ui-buff-cloak = Cloak of Shadows
ui-buff-adrenaline = Adrenaline Rush
ui-tent-pack = Pack tent
ui-gather-depletion = Depletion: { $chance }%

ui-ability-list-cooldown = [CD:{ $rounds }]
ui-ability-list-cooldown-remaining = [CD:{ $rounds }, { $remaining } remaining]
ui-crafting-learn-by-skill-only = Learn it with { $skills }

ui-ability-bar = Abilities
ui-ability-bind = Press 1-9 to assign a shortcut
ui-ability-bound = Shortcut { $slot } (Del to clear)
ui-key-action = Action
ui-key-binding = Key: { $key }
key-action-north = Move north
    .description = Move one tile north.
key-action-south = Move south
    .description = Move one tile south.
key-action-west = Move west
    .description = Move one tile west.
key-action-east = Move east
    .description = Move one tile east.
key-action-pass = Pass turn
    .description = Wait without moving.
key-action-inventory = Inventory
    .description = Open your inventory.
key-action-pickup = Pick up items
    .description = Pick up items at your position.
key-action-skills = Skills
    .description = View skills and abilities.
key-action-craft = Crafting
    .description = Open the crafting screen.
key-action-steal = Stealing
    .description = Select someone to steal from.
key-action-attack = Attack
    .description = Select an attack target.
key-action-gather = Gather
    .description = Select a resource node to gather from.
key-action-look = Look
    .description = Hold to inspect a tile or inhabitant.
key-action-zoom-in = Zoom in
    .description = Increase the map zoom.
key-action-zoom-out = Zoom out
    .description = Decrease the map zoom.
key-action-pause = Pause menu
    .description = Open the pause menu.
key-action-time = Switch time mode
    .description = Switch between continuous and turn-based time.
key-action-slower = Slower time
    .description = Slow continuous time.
key-action-faster = Faster time
    .description = Speed up continuous time.
key-action-abilities = Ability shortcuts
    .description = Use a bound ability. Assign slots in Skills.
key-action-log-up = Scroll log up
    .description = Read earlier log messages.
key-action-log-down = Scroll log down
    .description = Read newer log messages.
key-action-log-end = Latest log
    .description = Return to the latest log messages.

key-action-join-accept = Accept request
    .description = When a player asks to join, accept the request.
key-action-join-reject = Reject request
    .description = When a player asks to join, reject the request.
key-action-join-ban = Ban requester
    .description = When a player asks to join, ban their address.

ui-projectile-blocked = Projectile blocked


ui-buff-bleeding = Bleeding
ui-buff-stun = Stunned
ui-buff-stagger = Staggered
ui-buff-hamstring = Hamstrung
ui-buff-parry = Parry


ui-weapon-accuracy = Accuracy { $value }%
ui-weapon-critical-chance = Critical chance { $value }%
ui-weapon-critical-damage = Critical damage { $value }%
ui-weapon-penetration = Penetration { $value }%
ui-weapon-bleed = Bleed chance { $value }%
ui-weapon-stun = Stun chance { $value }%
ui-weapon-stagger = Stagger chance { $value }%
ui-weapon-hamstring = Hamstring chance { $value }%
ui-crossbow-loaded = Loaded
ui-crossbow-unloaded = Unloaded (fire to reload)
ui-shield-block = Block { $chance }% / absorb { $absorption }%
ui-attack-preview-defense = Par. { $parry }% Block { $block }%

ui-shield-ranged = Ranged block { $value }%
ui-attack-preview-critical-damage = Crit. damage: { $damage }
