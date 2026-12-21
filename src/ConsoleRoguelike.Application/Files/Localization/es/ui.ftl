# El nombre de este idioma, como lo escriben sus hablantes.
language-name = Español

## Pantalla principal

ui-map-title = MAPA
ui-rest-title = DESCANSO DEL GRUPO
ui-rest-duration = { $hours } horas
ui-rest-price = ${ $price } por persona / ${ $total } total
ui-rest-wake = Despertar a las { $time }, día { $day }
ui-rest-recovery = Recuperación de hasta { $percent }% de HP y maná
ui-rest-confirm = Descansar
ui-shop-hours = 06:00-20:00
ui-shop-hours-always = Abierto 24 horas
ui-shop-hours-closed = 06:00-20:00, abre 06:00
ui-log-title = REGISTRO
ui-character-title = PERSONAJE
ui-look-title = CASILLA
# Los renglones del panel del personaje tienen 22 caracteres como máximo
ui-character-none = Sin objetivo elegido
ui-look-no-inhabitant = Sin habitante visible
ui-look-items = Objetos tirados: { $count }
ui-character-hostile = Hostil
ui-character-away = Ausente
# No dice "muerto" porque no se sabe el género del personaje
ui-character-dead = Sin vida
ui-turn-hero = Tu turno
# Los nombres tienen hasta 16 caracteres, así que quedan 6
ui-turn-player = Juega { $player }
# Todos los jugadores con vida están ausentes
ui-turn-waiting = Esperando jugadores
# In continuous time, while the hero's action waits for the tick
ui-turn-queued = Acción en cola
time-mode-TurnBased = Tiempo por turnos
time-mode-Continuous = Tiempo continuo
# The button has 20 characters at most
ui-time-switch = [Tab] Cambiar tiempo
# 1 is the fastest speed of continuous time, and 3 the slowest
ui-speed = [F1][F2] Velocidad { $speed }

## Conversaciones

ui-dialog-title = Diálogo
ui-dialog-npc = NPC

## Fin de la partida

ui-game-over-title = FIN DE LA PARTIDA
ui-game-over-hero = Moriste
ui-game-over-party = Tu grupo murió
# Los botones tienen 38 caracteres como máximo
ui-game-over-main-menu = [Enter] Volver al menú principal
ui-game-over-lobby = [Enter] Volver a la sala

## Títulos de las listas

ui-inventory-title = INVENTARIO
ui-loot-title = BOTÍN
ui-steal-title = ROBAR
ui-buy-title = COMPRAR
ui-sell-title = VENDER
ui-skills-title = SKILLS
ui-details-title = DETALLES

## Columnas de las listas. 10 caracteres como máximo, menos las dos primeras.

ui-column-item = Objeto
ui-column-skills = Skills y habilidades
ui-column-weight = Peso
ui-column-condition = Estado
ui-column-quality = Calidad
ui-column-value = Valor
ui-column-steal = Robo%
ui-column-buy-price = Precio C.
ui-column-sell-price = Precio V.
ui-not-applicable = N/A

## Filas y pies de las listas

# Varios objetos del mismo tipo: "3 Manzanas"
ui-item-stack = { $count } { $item }
# Antes del nombre de un objeto equipado. 3 caracteres como máximo.
ui-equipped-mark = (E)
ui-inventory-footer = < Llevás { $count ->
    [one] { $count } objeto
   *[other] { $count } objetos
} ({ $weight }kg) y [c:r f:AnsiYellowBright]${ $gold }[c:u] >
ui-trade-footer = < Tu oro : [c:r f:AnsiYellowBright]${ $heroGold }[c:u] - Oro del comerciante : [c:r f:AnsiYellowBright]${ $traderGold }[c:u] >
ui-steal-footer = < Tu Robo ({ $stealing }) contra su Detección ({ $detection }) >
ui-casting-footer = < Lanzando { $ability } >
ui-using-footer = < Usando { $item } >
ui-skills-footer = Nivel total de skills : { $level }

## Detalles de la selección. 46 caracteres como máximo.

ui-details-nothing = Nada elegido
ui-no-item-selected = Ningún objeto elegido
ui-items-selected = { $count ->
    [one] { $count } objeto elegido
   *[other] { $count } objetos elegidos
}
# Estos títulos tienen 24 caracteres como máximo, y sus valores van después
ui-item-weight = Peso :
ui-item-condition = Estado :
ui-item-quality = Calidad :
ui-item-value = Valor :
ui-item-average-condition = Estado prom. :
ui-item-average-quality = Calidad prom. :
# Con dos partes del cuerpo: "[Equipable en Mano principal, Mano secundaria]"
ui-item-equippable = [Equipable en { $bodyParts }]
ui-item-two-handed = [A dos manos]
ui-item-defense = [Defensa]
ui-item-resistance = { $resistance } : { $value }
ui-item-melee = [Cuerpo a cuerpo]
ui-item-ranged = [A distancia]
ui-item-range = Alcance: { $range }
ui-item-ammo = Munición: { $ammo } ({ $count } disponibles)
ui-item-ranged-hit = Precisión (de cerca): { $hit }%
ui-item-crit = Crítico al acertar: { $crit }%
ui-attack-preview-first = Primer ataque
ui-attack-preview-second = Segundo ataque
ui-attack-preview-chances = Prec { $hit }% Crít { $crit }%
ui-attack-preview-damage = Daño esp.: { $expectedDamage }
ui-gather-hint = [H] Recolectar
ui-gather-title = RECOLECCIÓN
ui-gather-select = Elegí un recurso
ui-gather-yield = Produce: { $item }
ui-gather-tool = Usás: { $tool }
ui-gather-condition = Estado { $condition } (-{ $cost })
ui-gather-quality = Calidad { $min }-{ $max }
ui-item-damage = Daño: { $damage }
ui-item-on-hit = <Al golpear>
ui-item-use = [Usar]
# Lo que cuesta usar o lanzar algo. $cost es como "5" y el símbolo de un recurso, unidos por "+".
ui-cost = Costo: { $cost }
# Una bonificación o penalización de un objeto: "+5 Fuerza". $value tiene su signo.
ui-mutator = { $value } { $name }
ui-ability-cast = [Lanzar]
ui-ability-level-required = Requiere nivel { $level } del skill
ui-ability-not-enough-resources = No te alcanzan los recursos para lanzarla
ui-skill-trained-by = [Se entrena con]
ui-skill-level-grants = [Cada nivel otorga]
ui-skill-level = Nivel actual : { $level }
ui-skill-level-with-bonus = Nivel actual : { $level } (bono { $bonus })
ui-skill-xp = XP actual : { $xp }%
ui-skill-mastered = Dominado

## Acciones sobre la selección. 46 caracteres como máximo, y 12 para ui-buy y ui-sell.

ui-drop = [G] Soltar
ui-drop-all = [G] Soltar todo
ui-equip = [E] Equipar
ui-unequip = [E] Desequipar
ui-equip-in = [E] Equipar: { $bodyPart }
ui-equip-in-second = [Shift+E] Equipar: { $bodyPart }
ui-move-to = [E] Mover: { $bodyPart }
ui-move-to-second = [Shift+E] Mover: { $bodyPart }
ui-unequip-second = [Shift+E] Desequipar
ui-equip-two-handed = [E] Equipar: Ambas manos
ui-use-on-self = [F] Usar en vos
ui-use-on-tile = [F] Usar en una casilla
ui-use-on-item = [F] Usar en un objeto
ui-cast-on-self = [F] Lanzar en vos
ui-cast-on-tile = [F] Lanzar en una casilla
ui-cast-on-item = [F] Lanzar en un objeto
ui-pick-up = [G] Agarrar
ui-pick-all-up = [G] Agarrar todo
ui-steal = [T] Robar ({ $chance })
ui-steal-all = [T] Robar todo ({ $chance })
ui-buy = [B] Comprar
ui-buy-not-enough-gold = [B] Comprar (No te alcanza el oro)
ui-buy-all = [B] Comprar todo
ui-buy-all-not-enough-gold = [B] Comprar todo (No te alcanza el oro)
ui-buy-price = Precio de compra : ${ $price }
ui-sell = [B] Vender
ui-sell-not-enough-gold = [B] Vender (Al comerciante le falta oro)
ui-sell-all = [B] Vender todo
ui-sell-all-not-enough-gold = [B] Vender todo (Al comerciante le falta oro)
ui-sell-price = Precio de venta : ${ $price }
# Los botones tienen 38 caracteres como máximo
ui-switch-to-sell = [{ $shortcut }] Cambiar a vender
ui-switch-to-buy = [{ $shortcut }] Cambiar a comprar

## El banco

ui-deposit-title = DEPOSITAR
ui-withdraw-title = RETIRAR
ui-deposit = [B] Depositar
ui-withdraw = [B] Retirar
ui-deposit-gold = [G] Depositar oro
ui-withdraw-gold = [G] Retirar oro
ui-gold-amount = Cantidad de oro
ui-stash-footer = < Tu oro : [c:r f:AnsiYellowBright]${ $heroGold }[c:u] - Depósito : [c:r f:AnsiYellowBright]${ $traderGold }[c:u] >
# Los botones tienen 22 caracteres como máximo, y el de confirmar, 18
ui-switch-to-withdraw = [{ $shortcut }] Retirar
ui-switch-to-deposit = [{ $shortcut }] Depositar
ui-gold-confirm = [Enter] Confirmar

## El tablero con mapa

ui-map-board-title = Mapa de Lindernix
ui-map-board-armory = Armería de Rickard
ui-map-board-apothecary = Botica de Ilvana
ui-map-board-emporium = Emporio de Arbolo
ui-map-board-pantry = Despensa de Crystalys
ui-map-board-jewellery = Joyería de Voldo
ui-map-board-inn = Posada
ui-map-board-bank = Banco
ui-map-board-castle = Castillo y mazmorra
ui-map-board-crier = Pregonero
ui-map-board-park = Parque
ui-map-board-premises = Se alquila
ui-map-board-general-store = Almacén de Bob

## Crafteo. 46 caracteres como máximo, menos el título, la columna y el pie.

ui-crafting-title = CRAFTEO
ui-column-recipes = Recetas
ui-crafting-footer = < { $known ->
    [one] { $known } receta conocida
   *[other] { $known } recetas conocidas
}, { $craftable } para craftear ahora >
# Al final de la fila de una receta. 8 caracteres como máximo.
ui-crafting-new = Nueva
ui-crafting-nothing-selected = Ninguna receta seleccionada
ui-crafting-empty = No hay recetas para mostrar
ui-crafting-category-known = Conocidas: { $known } de { $total }
ui-crafting-category-craftable = Se pueden craftear ahora: { $craftable }
ui-crafting-makes = [Produce]
ui-crafting-quality = Calidad { $quality } (+{ $bonus }% por crafteo)
ui-crafting-requires = [Requiere]
# Los objetos que se usarían. Puede ocupar dos filas.
ui-crafting-uses = usa: { $items }
ui-crafting-needs = necesita { $providers }
ui-crafting-needs-nearby = tiene que estar cerca
ui-crafting-nearby = { $provider }, cerca
# Lo que se usa y qué le pasa: "Antorcha, -10 de condición"
ui-crafting-spent = { $provider }, { $use }
ui-crafting-craft = [F] Craftear
ui-crafting-queued = En cola: { $recipe }
ui-crafting-missing = Falta: { $missing }
ui-crafting-not-enough-resources = No te alcanzan los recursos para craftear
ui-crafting-learn-by-reading = Leé su receta para aprenderla
# Puede ocupar dos filas
ui-crafting-learn-by-skill = Aprendela con { $skills }, o leé su receta
ui-crafting-skill-level = { $skill } { $level }
ui-crafting-cheapest = [E] Ingredientes: los más baratos
ui-crafting-most-valuable = [E] Ingredientes: los más valiosos
ui-crafting-hide-unknown = [R] Ocultar recetas desconocidas
ui-crafting-show-unknown = [R] Mostrar recetas desconocidas
ui-crafting-only-craftable-off = [V] Solo las que se pueden craftear: no
ui-crafting-only-craftable-on = [V] Solo las que se pueden craftear: sí

## El crafteo en los detalles de los objetos

ui-item-crafted-by = { $gender ->
    [feminine] Crafteada por { $crafter }
    [feminine-un] Crafteada por { $crafter }
    [masculine-plural] Crafteados por { $crafter }
    [feminine-plural] Crafteadas por { $crafter }
   *[masculine] Crafteado por { $crafter }
}
ui-item-recipe-known = Ya aprendida
# Estos pueden ocupar tres filas
ui-item-used-in = Se usa en: { $recipes }
ui-item-used-in-more = Se usa en: { $recipes } y { $count } más

ui-unlock-recipe = Receta
ui-unlock-passive = Pasiva
ui-unlock-active = Activa
ui-passive-active = Activa
ui-passive-inactive = Inactiva
ui-ability-cooldown = Recarga: { $rounds } rondas
ui-ability-cooldown-remaining = Lista en { $rounds } rondas
ui-recipe-base-requirement = { $skill } base: { $level }
ui-recipe-learned = Aprendida
ui-recipe-unlocked = Desbloqueada
ui-recipe-locked = Bloqueada
ui-skill-base-level = Nivel base: { $level }

ui-buff-stealth = Sigilo
ui-buff-evasion = Evasión
ui-buff-cloak = Manto de sombras
ui-buff-adrenaline = Adrenalina
ui-tent-pack = Desarmar tienda
ui-gather-depletion = Agotamiento: { $chance }%

ui-ability-list-cooldown = [CD:{ $rounds }]
ui-ability-list-cooldown-remaining = [CD:{ $rounds }, quedan { $remaining }]
ui-crafting-learn-by-skill-only = Aprendela con { $skills }

ui-ability-bar = Habilidades
ui-ability-bind = Pulsa 1-9 para asignar un atajo
ui-ability-bound = Atajo { $slot } (Supr para quitar)
ui-key-action = Acción
ui-key-binding = Tecla: { $key }
key-action-north = Mover al norte
    .description = Muévete una casilla al norte.
key-action-south = Mover al sur
    .description = Muévete una casilla al sur.
key-action-west = Mover al oeste
    .description = Muévete una casilla al oeste.
key-action-east = Mover al este
    .description = Muévete una casilla al este.
key-action-pass = Pasar turno
    .description = Espera sin moverte.
key-action-inventory = Inventario
    .description = Abre tu inventario.
key-action-pickup = Recoger objetos
    .description = Recoge objetos de tu posición.
key-action-skills = Habilidades
    .description = Consulta tus habilidades.
key-action-craft = Fabricación
    .description = Abre la pantalla de fabricación.
key-action-steal = Robar
    .description = Selecciona a quién robar.
key-action-attack = Atacar
    .description = Selecciona un objetivo para atacar.
key-action-gather = Recolectar
    .description = Selecciona un recurso para recolectar.
key-action-look = Mirar
    .description = Mantén pulsada la tecla para inspeccionar una casilla.
key-action-zoom-in = Acercar
    .description = Acerca el mapa.
key-action-zoom-out = Alejar
    .description = Aleja el mapa.
key-action-pause = Menú de pausa
    .description = Abre el menú de pausa.
key-action-time = Cambiar modo de tiempo
    .description = Cambia entre tiempo continuo y por turnos.
key-action-slower = Ralentizar tiempo
    .description = Ralentiza el tiempo continuo.
key-action-faster = Acelerar tiempo
    .description = Acelera el tiempo continuo.
key-action-abilities = Atajos de habilidades
    .description = Usa una habilidad asignada desde Habilidades.
key-action-log-up = Desplazar registro arriba
    .description = Lee mensajes anteriores.
key-action-log-down = Desplazar registro abajo
    .description = Lee mensajes más recientes.
key-action-log-end = Últimos mensajes
    .description = Vuelve a los últimos mensajes.

key-action-join-accept = Aceptar solicitud
    .description = Acepta una solicitud para unirse a la partida.
key-action-join-reject = Rechazar solicitud
    .description = Rechaza una solicitud para unirse a la partida.
key-action-join-ban = Bloquear solicitud
    .description = Bloquea la dirección del jugador que solicita unirse.

ui-projectile-blocked = Proyectil bloqueado


ui-buff-bleeding = Sangrado
ui-buff-stun = Aturdido
ui-buff-stagger = Desequilibrado
ui-buff-hamstring = Inmovilizado
ui-buff-parry = Parada


ui-weapon-accuracy = Precisión { $value }%
ui-weapon-critical-chance = Prob. de crítico { $value }%
ui-weapon-critical-damage = Daño crítico { $value }%
ui-weapon-penetration = Penetración { $value }%
ui-weapon-bleed = Prob. de sangrado { $value }%
ui-weapon-stun = Prob. de aturdir { $value }%
ui-weapon-stagger = Prob. de desequilibrar { $value }%
ui-weapon-hamstring = Prob. de inmovilizar { $value }%
ui-crossbow-loaded = Cargada
ui-crossbow-unloaded = Descargada (dispará para recargar)
ui-shield-block = Bloqueo { $chance }% / absorción { $absorption }%
ui-attack-preview-defense = Par. { $parry }% Bloq. { $block }%

ui-shield-ranged = Bloqueo a distancia { $value }%
ui-attack-preview-critical-damage = Daño crítico: { $damage }
