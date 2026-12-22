### Los mensajes del registro. No tienen un largo máximo, más allá del ancho de la pantalla.
###
### Los nombres traen lo que la oración puede necesitar para concordar. $item, por ejemplo, también da:
###   $itemGender: el género escrito junto al nombre del objeto (.gender).

# Un objeto con su artículo, incluido en otros mensajes: "una Manzana", "un Hacha de mano", "unos Guantes"
log-item-with-article = { $itemGender ->
    [feminine] una { $item }
    [masculine-plural] unos { $item }
    [feminine-plural] unas { $item }
   *[masculine] un { $item }
}

# Alguien que recibe la acción: "al Lobo", "a la Rata gigante", "a Héroe Ana"
log-to-target = { $targetGender ->
    [feminine] a la { $target }
    [person] a { $target }
   *[masculine] al { $target }
}

# Alguien al principio de un mensaje: "El Lobo", "La Rata gigante", "Héroe Ana"
log-the-character = { $characterGender ->
    [feminine] La { $character }
    [person] { $character }
   *[masculine] El { $character }
}

# La parte del cuerpo donde se equipa un objeto: "en la Mano principal", "en los Pies"
log-on-body-part = { $bodyPartGender ->
    [feminine] en la { $bodyPart }
    [masculine-plural] en los { $bodyPart }
    [feminine-plural] en las { $bodyPart }
   *[masculine] en el { $bodyPart }
}

# La parte del cuerpo de donde se saca un objeto: "de la Mano principal", "del Cuello"
log-off-body-part = { $bodyPartGender ->
    [feminine] de la { $bodyPart }
    [masculine-plural] de los { $bodyPart }
    [feminine-plural] de las { $bodyPart }
   *[masculine] del { $bodyPart }
}

## Objetos. Los mensajes sobre varios objetos solo se usan para dos o más.

log-item-bought = Compraste { log-item-with-article } por ${ $price }
log-items-bought = Compraste { $count } objetos por ${ $price }
log-item-sold = Vendiste { log-item-with-article } por ${ $price }
log-items-sold = Vendiste { $count } objetos por ${ $price }
log-item-dropped = Soltaste { log-item-with-article }
log-items-dropped = Soltaste { $count } objetos
log-item-picked-up = Agarraste { log-item-with-article }
log-items-picked-up = Agarraste { $count } objetos
log-item-stolen = Le robaste { log-item-with-article } { log-to-target }
log-items-stolen = Le robaste { $count } objetos { log-to-target }
log-item-steal-failed = ¡[c:r f:AnsiRedBright]Fallaste[c:u] al robarle { log-item-with-article } { log-to-target }!
log-items-steal-failed = ¡[c:r f:AnsiRedBright]Fallaste[c:u] al robarle { $count } objetos { log-to-target }!
log-item-equipped = Equipaste { $item } { log-on-body-part }
log-item-unequipped = Desequipaste { $item } { log-off-body-part }
log-food-eaten = Comiste { log-item-with-article } y recuperaste { $food }{ RESOURCE("Food") }
log-food-eaten-by-character = { log-the-character } comió { log-item-with-article } y recuperó { $food }{ RESOURCE("Food") }
log-food-eaten-without-restoration = Comiste { log-item-with-article }
log-food-eaten-by-character-without-restoration = { log-the-character } comió { log-item-with-article }
log-drink-drunk = Tomaste { log-item-with-article } y recuperaste { $food }{ RESOURCE("Food") }
log-drink-drunk-by-character = { log-the-character } tomó { log-item-with-article } y recuperó { $food }{ RESOURCE("Food") }
log-drink-drunk-without-restoration = Tomaste { log-item-with-article }
log-drink-drunk-by-character-without-restoration = { log-the-character } tomó { log-item-with-article }
log-berry-eaten = Comiste { log-item-with-article } y recuperaste { $mana }{ $manaSymbol } y { $food }{ RESOURCE("Food") }
log-potion-drunk = Tomaste { log-item-with-article } y recuperaste { $manaGains }

## Combate

log-attack-by-hero = Atacaste { log-to-target } e hiciste { $damage } de daño
log-attack-on-hero = { $attackerGender ->
    [feminine] La { $attacker }
    [person] { $attacker }
   *[masculine] El { $attacker }
} te atacó y te hizo { $damage } de daño
log-shot-by-hero = Le disparaste { log-to-target } e hiciste { $damage } de daño
log-shot-on-hero = { $attacker } te disparó y te hizo { $damage } de daño
log-attack-missed-by-hero = Fallaste al atacar { log-to-target }
log-attack-missed-on-hero = { $attacker } falló su ataque contra vos
log-attack-dodged-by-target = { $target } esquivó tu ataque
log-attack-dodged-by-hero = Esquivaste el ataque de { $attacker }
log-attack-critical-by-hero = ¡Golpe crítico { log-to-target } por { $damage } de daño!
log-attack-critical-on-hero = ¡{ $attacker } te hizo un golpe crítico de { $damage } de daño!
log-on-hit = Al golpear : { $effect }
log-character-died = ¡{ log-the-character } murió!
log-character-hostile = ¡{ log-the-character } ahora es hostil!
log-guards-hostile = ¡Los guardias ahora son hostiles!
log-nothing-to-attack = No hay nada para atacar en esa posición
log-too-far-to-attack = Eso está demasiado lejos para atacarlo
log-nothing-to-steal = No hay nada para robar en esa posición
log-too-far-to-steal = Eso está demasiado lejos para robarle

## Habilidades

log-spark = Lanzaste { ability-SparkAbility } { $targetGender ->
    [feminine] sobre la { $target }
    [person] sobre { $target }
   *[masculine] sobre el { $target }
} e hiciste { $damage } de daño
log-berrycraft = ¡Creaste { log-item-with-article }!
log-mystic-augment = ¡Mejoraste en { $quality } la calidad de tu { $item }!
log-rotting-feast = ¡Marchitaste { log-item-with-article } y recuperaste { $healing }{ RESOURCE("Hp") }!

## Otros personajes y cosas

log-signpost-read = El cartel dice : '{ $message }'
log-trade-refused = { log-the-character } no quiere comerciar con vos
log-character-in-the-way = { log-the-character } está en tu camino

## Por qué no se puede hacer una acción

log-action-invalid = No podés hacer eso
log-action-insufficient-gold = No alcanza el oro
log-action-invalid-movement = No podés ir ahí
log-action-invalid-target = Ese no es un objetivo válido
log-action-item-not-found = Ese objeto ya no está ahí
log-action-nothing-equipped = No hay nada equipado ahí
log-action-not-enough-skill = No tenés el nivel de skill requerido.
log-action-not-enough-resources = No te alcanzan los recursos
log-action-not-enough-ammo = No tenés suficiente munición
log-action-no-ranged-weapon = No tenés un arma a distancia equipada
log-action-out-of-sight = No podés ver esa posición
log-action-out-of-range = Eso está demasiado lejos
log-action-resource-full = { $resource } ya está al máximo
log-action-unable-to-equip = Ese objeto no se puede equipar ahí

## Servicios de la ciudad

log-announcement = { log-the-character } anuncia: '{ $announcement }'
log-talk-refused = { log-the-character } no quiere hablar con vos
log-rested = Descansaste { $hours } horas por ${ $price } y recuperaste HP y maná. Te despertaste a las { $time }
log-rest-outside = { $character } tiene que estar con vida y dentro de la posada
log-rest-cannot-pay = { $character } no tiene suficiente oro para descansar
log-rest-invalid-duration = Elegí entre 4 y 24 horas de descanso
log-shop-closed = El comercio está cerrado hasta las 06:00
log-shop-closing-soon = El comercio cierra en una hora (20:00)
log-shop-closed-ejected = El comercio cerró. Te trasladaron afuera
log-item-deposited = Depositaste { log-item-with-article }
log-items-deposited = Depositaste { $count } objetos
log-item-withdrawn = Retiraste { log-item-with-article }
log-items-withdrawn = Retiraste { $count } objetos
log-gold-deposited = Depositaste ${ $price }
log-gold-withdrawn = Retiraste ${ $price }

## Jugadores

log-hero-died = Moriste. Otro jugador puede resucitarte en tu lápida.
log-player-resurrected = ¡{ $performer } resucitó a { $resurrected }!
log-not-your-turn = No es tu turno
log-player-back = { $player } volvió
log-player-left = { $player } dejó la partida. Su personaje pasa sus turnos hasta que vuelva
log-player-left-waiting = { $player } dejó la partida
log-player-left-continuous = { $player } dejó la partida. Su personaje no hace nada hasta que vuelva
log-party-taken = { $player } llevó al grupo a otra zona
log-target-moved = El objetivo se movió
log-time-continuous = La partida pasó a tiempo continuo
log-time-continuous-by-hero = Pasaste a tiempo continuo
log-time-continuous-by-player = { $player } pasó a tiempo continuo
log-time-turn-based = La partida pasó a tiempo por turnos
log-time-turn-based-by-hero = Pasaste a tiempo por turnos
log-time-turn-based-by-player = { $player } pasó a tiempo por turnos
log-speed-by-hero = Pusiste la velocidad en { $speed }
log-speed-by-player = { $player } puso la velocidad en { $speed }
# Cada mensaje del registro tiene 149 caracteres
log-game-waiting = La partida espera a un jugador con un personaje vivo. Si se guarda y se carga de nuevo, se puede elegir uno de esos personajes.

## Crafteo

log-item-crafted = Crafteaste { log-item-with-article }
log-recipe-learned = Aprendiste a craftear: { $recipe }
log-skill-level-up = Tu skill de { $skill } llegó al nivel { $level }
log-recipe-unlocked = Tus skills desbloquearon una receta nueva: { $recipe }
log-campfire-placed = Encendiste una fogata
log-campfire-put-out = Apagaste la fogata
log-action-source-not-found = Lo que necesitás para craftearlo ya no está cerca
log-action-recipe-known = Ya conocés esa receta

## Recolección

log-gather-hint = Presioná [H] y hacé clic en el recurso para recolectarlo
log-nothing-to-gather = No hay nada para recolectar ahí
log-gather-needs-pickaxe = Necesitás un pico
log-gather-needs-rod = Necesitás una caña de pescar
log-gather-needs-axe = Necesitás un hacha, espada o daga
log-action-not-enough-condition = La herramienta está muy gastada
log-resource-gathered = Recolectaste { $item } (calidad { $quality }). Estado de { $tool }: { $condition }
log-resource-gathered-depleted = Recolectaste { $item } (calidad { $quality }), recurso agotado. Estado de { $tool }: { $condition }

log-ability-cooldown = Esa habilidad está en tiempo de recarga.
log-ability-sword-required = Necesitás una espada equipada.
log-passive-activated = Habilidad pasiva activada: { $ability }.
log-passive-deactivated = Habilidad pasiva desactivada: { $ability }.
log-rest-outside-tent = { $character } debe estar dentro de la tienda.

log-buff-applied = Obtienes { $buff }.
log-buff-expired = { $buff } ha terminado.

log-combat-time-switch = Comenzó el combate. El tiempo pasa por turnos.
log-ability-unavailable = Esa habilidad no está disponible ahora.
log-ice-bolt-hit = El proyectil de hielo alcanza a { $target } e inflige { $damage } de daño.
log-ice-bolt-impact = El proyectil de hielo impacta contra el suelo o un obstáculo.

log-ice-bolt-miss = El proyectil de hielo no inflige daño a { $target }.

log-projectile-obstacle = Tu disparo impacta contra un obstáculo.
log-projectile-ground = Tu disparo cae al suelo.


log-attack-parried-by-target = { $target } paró tu ataque.
log-attack-parried-by-hero = Paraste el ataque de { $attacker }.
log-attack-blocked-by-target = { $target } bloqueó tu ataque y recibió { $damage } de daño ({ $absorbed } absorbido).
log-attack-blocked-by-hero = Bloqueaste el ataque de { $attacker } y recibiste { $damage } de daño ({ $absorbed } absorbido).


log-crossbow-reloaded = Recargaste tu ballesta.
log-crossbow-reload-required = Primero recargá tu ballesta.
log-bleeding-on-hero = Sufrís { $damage } de daño por sangrado.
log-bleeding-on-target = { $target } sufre { $damage } de daño por sangrado.
