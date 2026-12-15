# El nombre de este idioma, como lo escriben sus hablantes.
language-name = Español

## Pantalla principal

ui-map-title = MAPA
ui-log-title = REGISTRO
ui-character-title = PERSONAJE
# Los renglones del panel del personaje tienen 22 caracteres como máximo
ui-character-none = Sin objetivo elegido
ui-character-hostile = Hostil
ui-character-away = Ausente
# No dice "muerto" porque no se sabe el género del personaje
ui-character-dead = Sin vida
ui-turn-hero = Tu turno
# Los nombres tienen hasta 16 caracteres, así que quedan 6
ui-turn-player = Juega { $player }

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
ui-item-defense = [Defensa]
ui-item-resistance = { $resistance } : { $value }
ui-item-melee = [Cuerpo a cuerpo]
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
ui-skill-xp = XP actual : { $xp }%

## Acciones sobre la selección. 46 caracteres como máximo, y 12 para ui-buy y ui-sell.

ui-drop = [G] Soltar
ui-drop-all = [G] Soltar todo
ui-equip = [E] Equipar
ui-unequip = [E] Desequipar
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
