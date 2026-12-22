### The messages of the log. They have no maximum length besides the width of the screen.
###
### Names come with what the sentence may need to agree with them. $item, for example, also gives:
###   $itemGender: the gender written next to the name of the item (.gender), or "none".
###   $itemInitial: "vowel" or "consonant".

# An item with its article, included in other messages: "an Apple", "a Steel Long Sword", "Gloves"
log-item-with-article = { $itemGender ->
    [plural] { $item }
   *[other] { $itemInitial ->
        [vowel] an { $item }
       *[other] a { $item }
    }
}

## Items. The messages about several items are only used for two or more.

log-item-bought = You bought { log-item-with-article } for ${ $price }
log-items-bought = You bought { $count } items for ${ $price }
log-item-sold = You sold { log-item-with-article } for ${ $price }
log-items-sold = You sold { $count } items for ${ $price }
log-item-dropped = You dropped { log-item-with-article }
log-items-dropped = You dropped { $count } items
log-item-picked-up = You picked up { log-item-with-article }
log-items-picked-up = You picked up { $count } items
log-item-stolen = You stole { log-item-with-article } from { $target }
log-items-stolen = You stole { $count } items from { $target }
log-item-steal-failed = You [c:r f:AnsiRedBright]failed[c:u] to steal { log-item-with-article } from { $target }!
log-items-steal-failed = You [c:r f:AnsiRedBright]failed[c:u] to steal { $count } items from { $target }!
log-item-equipped = You equipped { $item } on { $bodyPart }
log-item-unequipped = You unequipped { $item } off { $bodyPart }
log-food-eaten = You ate { log-item-with-article } and restored { $food }{ RESOURCE("Food") }
log-food-eaten-by-character = { $character } ate { log-item-with-article } and restored { $food }{ RESOURCE("Food") }
log-food-eaten-without-restoration = You ate { log-item-with-article }
log-food-eaten-by-character-without-restoration = { $character } ate { log-item-with-article }
log-drink-drunk = You drank { log-item-with-article } and restored { $food }{ RESOURCE("Food") }
log-drink-drunk-by-character = { $character } drank { log-item-with-article } and restored { $food }{ RESOURCE("Food") }
log-drink-drunk-without-restoration = You drank { log-item-with-article }
log-drink-drunk-by-character-without-restoration = { $character } drank { log-item-with-article }
log-berry-eaten = You ate { log-item-with-article } and restored { $mana }{ $manaSymbol } and { $food }{ RESOURCE("Food") }
log-potion-drunk = You drank { log-item-with-article } and restored { $manaGains }

## Combat

log-attack-by-hero = You attacked { $target } for { $damage } Damage
log-attack-on-hero = { $attacker } attacked you for { $damage } Damage
log-shot-by-hero = You shot { $target } for { $damage } Damage
log-shot-on-hero = { $attacker } shot you for { $damage } Damage
log-attack-missed-by-hero = You missed { $target }
log-attack-missed-on-hero = { $attacker } missed you
log-attack-dodged-by-target = { $target } dodged your attack
log-attack-dodged-by-hero = You dodged the attack from { $attacker }
log-attack-critical-by-hero = Critical hit on { $target } for { $damage } Damage!
log-attack-critical-on-hero = { $attacker } critically hit you for { $damage } Damage!
log-on-hit = On Hit : { $effect }
log-character-died = { $character } died!
log-character-hostile = { $character } is now hostile to you!
log-guards-hostile = The guards are now hostile to you!
log-nothing-to-attack = Nothing to attack in that position
log-too-far-to-attack = You are too far away to attack that
log-nothing-to-steal = Nothing to steal in that position
log-too-far-to-steal = You are too far away to steal from that

## Abilities

log-spark = You cast { ability-SparkAbility } on { $target } dealing { $damage } dmg
log-berrycraft = You created { log-item-with-article }!
log-mystic-augment = You improve your { $item }'s quality by { $quality }!
log-rotting-feast = You withered { log-item-with-article } and regained { $healing }{ RESOURCE("Hp") }!

## Other characters and things

log-signpost-read = The signpost reads : '{ $message }'
log-trade-refused = { $character } doesn't want to trade with you
log-character-in-the-way = { $character } is in your way

## Why an action can't be performed

log-action-invalid = You can't do that
log-action-insufficient-gold = There isn't enough gold
log-action-invalid-movement = You can't go there
log-action-invalid-target = That isn't a valid target
log-action-item-not-found = That item isn't there anymore
log-action-nothing-equipped = There is nothing equipped there
log-action-not-enough-skill = You do not have the required skill level.
log-action-not-enough-resources = You don't have enough resources
log-action-not-enough-ammo = You don't have enough ammunition
log-action-no-ranged-weapon = You have no ranged weapon equipped
log-action-out-of-sight = You can't see that position
log-action-out-of-range = That is too far away
log-action-resource-full = { $resource } is already full
log-action-unable-to-equip = That item can't be equipped there

## Services of the city

log-announcement = { $character } announces: '{ $announcement }'
log-talk-refused = { $character } doesn't want to talk to you
log-rested = You rested { $hours } hours for ${ $price }, recovering HP and mana. Wake time { $time }
log-rest-outside = { $character } must be alive and inside the inn
log-rest-cannot-pay = { $character } cannot afford the rest
log-rest-invalid-duration = Choose between 4 and 24 hours of rest
log-shop-closed = The shop is closed until 06:00
log-shop-closing-soon = The shop closes in one hour (20:00)
log-shop-closed-ejected = The shop has closed. You were moved outside
log-item-deposited = You deposited { log-item-with-article }
log-items-deposited = You deposited { $count } items
log-item-withdrawn = You withdrew { log-item-with-article }
log-items-withdrawn = You withdrew { $count } items
log-gold-deposited = You deposited ${ $price }
log-gold-withdrawn = You withdrew ${ $price }

## Players

log-hero-died = You are dead. Another player can resurrect you at your headstone.
log-player-resurrected = { $performer } resurrected { $resurrected }!
log-not-your-turn = It's not your turn
log-player-back = { $player } is back
log-player-left = { $player } left the game. Their character passes its turns until they come back
log-player-left-waiting = { $player } left the game
log-player-left-continuous = { $player } left the game. Their character does nothing until they come back
log-party-taken = { $player } took the party to another area
log-target-moved = The target moved
log-time-continuous = The game changed to continuous time
log-time-continuous-by-hero = You switched to continuous time
log-time-continuous-by-player = { $player } switched to continuous time
log-time-turn-based = The game changed to turn-based time
log-time-turn-based-by-hero = You switched to turn-based time
log-time-turn-based-by-player = { $player } switched to turn-based time
log-speed-by-hero = You set the speed to { $speed }
log-speed-by-player = { $player } set the speed to { $speed }
# The log has 149 characters for each message
log-game-waiting = The game waits for a player with a living character. Saving and loading it again allows choosing one of those characters.

## Crafting

log-item-crafted = You crafted { log-item-with-article }
log-recipe-learned = You learned to craft: { $recipe }
log-skill-level-up = Your { $skill } skill reached level { $level }
log-recipe-unlocked = Your skills unlocked a new recipe: { $recipe }
log-campfire-placed = You lit a campfire
log-campfire-put-out = You put out the campfire
log-action-source-not-found = What you need to craft it isn't near anymore
log-action-recipe-known = You already know that recipe

## Gathering

log-gather-hint = Press [H] and click the resource to gather it
log-nothing-to-gather = There's nothing to gather there
log-gather-needs-pickaxe = You need a pickaxe
log-gather-needs-rod = You need a fishing rod
log-gather-needs-axe = You need an axe, sword or dagger
log-action-not-enough-condition = The tool is too worn
log-resource-gathered = Gathered { $item } (quality { $quality }). { $tool } condition: { $condition }
log-resource-gathered-depleted = Gathered { $item } (quality { $quality }), node depleted. { $tool } condition: { $condition }

log-ability-cooldown = That ability is on cooldown.
log-ability-sword-required = You need an equipped sword.
log-passive-activated = Passive activated: { $ability }.
log-passive-deactivated = Passive deactivated: { $ability }.
log-rest-outside-tent = { $character } must be inside the tent.

log-buff-applied = You gained { $buff }.
log-buff-expired = { $buff } ended.

log-combat-time-switch = Combat started. Time switched to turn-based.
log-ability-unavailable = That ability is currently unavailable.
log-ice-bolt-hit = Ice Bolt hits { $target } for { $damage } damage.
log-ice-bolt-impact = Ice Bolt strikes the ground or an obstacle.

log-ice-bolt-miss = Ice Bolt deals no damage to { $target }.

log-projectile-obstacle = Your shot hits an obstacle.
log-projectile-ground = Your shot lands on the ground.


log-attack-parried-by-target = { $target } parried your attack.
log-attack-parried-by-hero = You parried { $attacker }'s attack.
log-attack-blocked-by-target = { $target } blocked your attack and took { $damage } damage ({ $absorbed } absorbed).
log-attack-blocked-by-hero = You blocked { $attacker }'s attack and took { $damage } damage ({ $absorbed } absorbed).


log-crossbow-reloaded = You reloaded your crossbow.
log-crossbow-reload-required = Reload your crossbow first.
log-bleeding-on-hero = You bleed for { $damage } damage.
log-bleeding-on-target = { $target } bleeds for { $damage } damage.
