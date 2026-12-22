## Objetos. $count es la cantidad. El género decide los artículos y las terminaciones de las palabras que lo acompañan:
## masculine, feminine, masculine-plural, feminine-plural, y feminine-un para los femeninos que usan "un" ("un Hacha adornada").

item-RawMeat = { $count ->
    [one] Carne cruda
   *[other] Carnes crudas
}
    .gender = feminine
    .description = Un trozo de carne recién cortada, que todavía gotea sangre y tiene un fuerte olor a hierro. Es mejor cocinarla antes de comerla
    .use = Restaura { $foodRestoration }{ RESOURCE("Food") } y tiene un 10% de probabilidad de contagiar una enfermedad

item-RottenMatter = Restos podridos
    .gender = masculine-plural
    .description = Una masa de restos orgánicos en descomposición, desde carne podrida hasta frutas y verduras pasadas
    .use = Restaura { $foodRestoration }{ RESOURCE("Food") } y tiene un 75% de probabilidad de contagiar una enfermedad

item-BlackPotion = { $count ->
    [one] Poción negra
   *[other] Pociones negras
}
    .gender = feminine
    .description = Un frasco con un jarabe denso y burbujeante de color negro
    .use = Restaura { $manaRestoration }{ $manaSymbols }

item-RedPotion = { $count ->
    [one] Poción roja
   *[other] Pociones rojas
}
    .gender = feminine
    .description = Un frasco con un líquido rojo
    .use = Restaura { $manaRestoration }{ $manaSymbols }

item-BluePotion = { $count ->
    [one] Poción azul
   *[other] Pociones azules
}
    .gender = feminine
    .description = Un frasco con una sustancia azul brillante. Adentro se ven formas que aparecen y se disuelven cada tanto
    .use = Restaura { $manaRestoration }{ $manaSymbols }

item-GreenPotion = { $count ->
    [one] Poción verde
   *[other] Pociones verdes
}
    .gender = feminine
    .description = Un frasco con luces verdes que giran en una mezcla verde y espumosa
    .use = Restaura { $manaRestoration }{ $manaSymbols }

item-MulticolorPotion = { $count ->
    [one] Poción multicolor
   *[other] Pociones multicolor
}
    .gender = feminine
    .description = Un frasco con una sustancia que cambia de color todo el tiempo. Su contenido también parece pasar de líquido a gaseoso al azar
    .use = Restaura { $manaRestoration }{ $manaSymbols }

item-EmptyFlask = { $count ->
    [one] Frasco vacío
   *[other] Frascos vacíos
}
    .gender = masculine
    .description = Un pequeño frasco de vidrio, vacío desde que alguien se tomó su poción. Todavía conserva un leve olor a lo que tenía adentro

item-BlackBerry = { $count ->
    [one] Baya negra
   *[other] Bayas negras
}
    .gender = feminine
    .description = Una pequeña fruta negra
    .use = Restaura { $manaRestoration }{ RESOURCE("BlackMana") } y { $foodRestoration }{ RESOURCE("Food") }

item-RedBerry = { $count ->
    [one] Baya roja
   *[other] Bayas rojas
}
    .gender = feminine
    .description = Una pequeña fruta roja
    .use = Restaura { $manaRestoration }{ RESOURCE("RedMana") } y { $foodRestoration }{ RESOURCE("Food") }

item-BlueBerry = { $count ->
    [one] Baya azul
   *[other] Bayas azules
}
    .gender = feminine
    .description = Una pequeña fruta azul
    .use = Restaura { $manaRestoration }{ RESOURCE("BlueMana") } y { $foodRestoration }{ RESOURCE("Food") }

item-GreenBerry = { $count ->
    [one] Baya verde
   *[other] Bayas verdes
}
    .gender = feminine
    .description = Una pequeña fruta verde
    .use = Restaura { $manaRestoration }{ RESOURCE("GreenMana") } y { $foodRestoration }{ RESOURCE("Food") }

item-PurpleBerry = { $count ->
    [one] Baya violeta
   *[other] Bayas violetas
}
    .gender = feminine
    .description = Una pequeña baya violeta con olor a carbón
    .use = Cura el veneno

item-Apple = { $count ->
    [one] Manzana
   *[other] Manzanas
}
    .gender = feminine
    .description = Una manzana pequeña y deliciosa
    .use = Restaura { $foodRestoration }{ RESOURCE("Food") }

item-BroadSword = { $count ->
    [one] Espada ancha
   *[other] Espadas anchas
}
    .gender = feminine
    .description = Una espada robusta de hoja ancha, forjada para la fuerza bruta y la resistencia en el campo de batalla

item-Claymore = { $count ->
    [one] Claymore
   *[other] Claymores
}
    .gender = feminine
    .description = Una enorme espada a dos manos nacida en las tierras altas, entre guerreros rudos. Es un arma de dominio de casi un metro y medio de largo

item-Gladius = Gladius
    .gender = masculine
    .description = Corto, brutal y eficiente, el gladius es una espada hecha para filas cerradas y muertes rápidas

item-GreatSword = { $count ->
    [one] Espadón
   *[other] Espadones
}
    .gender = masculine
    .description = Un arma imponente forjada para la guerra. Su enorme hoja a dos manos está hecha para destrozar armaduras, escudos y huesos de un solo golpe

item-LongSword = { $count ->
    [one] Espada larga
   *[other] Espadas largas
}
    .gender = feminine
    .description = Un arma de equilibrio refinado, la favorita de caballeros, mercenarios y aventureros curtidos de todos los reinos

item-Scimitar = { $count ->
    [one] Cimitarra
   *[other] Cimitarras
}
    .gender = feminine
    .description = Elegante y mortal, la cimitarra tiene una hoja de un solo filo, apenas curva, pensada para tajos veloces y amplios

item-ShortSword = { $count ->
    [one] Espada corta
   *[other] Espadas cortas
}
    .gender = feminine
    .description = En el límite entre una daga y una espada, está pensada para cortes y estocadas rápidas

item-Cinquedea = { $count ->
    [one] Cinquedea
   *[other] Cinquedeas
}
    .gender = feminine
    .description = Una daga de hoja ancha, que se ensancha mucho cerca de la base. Su nombre significa 'cinco dedos', por el ancho de la hoja

item-MainGauche = { $count ->
    [one] Main Gauche
   *[other] Main Gauches
}
    .gender = feminine
    .description = Una daga de defensa que suele acompañar a un estoque u otra hoja de duelo. Está hecha para atrapar, trabar o desviar las hojas enemigas

item-Pugio = { $count ->
    [one] Pugio
   *[other] Pugios
}
    .gender = masculine
    .description = Un arma corta con una hoja en forma de hoja de árbol, de hombros anchos y punta afilada

item-Rondel = { $count ->
    [one] Rondel
   *[other] Rondeles
}
    .gender = masculine
    .description = Un arma de precisión fría y quirúrgica. Su hoja larga, como una aguja, está reforzada para atravesar armaduras y carne

item-Stiletto = { $count ->
    [one] Estilete
   *[other] Estiletes
}
    .gender = masculine
    .description = Una hoja fina y estilizada, hecha casi exclusivamente para una cosa: perforar

item-Tomahawk = { $count ->
    [one] Tomahawk
   *[other] Tomahawks
}
    .gender = masculine
    .description = Liviano y endiabladamente rápido, el tomahawk es un hacha de una mano nacida de la supervivencia y la emboscada

item-HandAxe = { $count ->
    [one] Hacha de mano
   *[other] Hachas de mano
}
    .gender = feminine-un
    .description = El hacha de mano es un arma sin vueltas. Con una hoja de un solo filo y un mango compacto, es fácil de llevar y rápida de desenfundar

item-BeardedAxe = { $count ->
    [one] Hacha barbada
   *[other] Hachas barbadas
}
    .gender = feminine-un
    .description = El hacha barbada tiene una característica 'barba' en forma de gancho en la base de la hoja, que le da un filo mortal y usos inesperados

item-Hatchet = { $count ->
    [one] Hachuela
   *[other] Hachuelas
}
    .gender = feminine
    .description = La hachuela es la prima menor del hacha de mano, tan compacta que cuelga del cinturón o se esconde bajo una capa

item-BattleAxe = { $count ->
    [one] Hacha de batalla
   *[other] Hachas de batalla
}
    .gender = feminine-un
    .description = Un arma icónica de cabeza pesada, hecha para destrozar armaduras y huesos de un solo golpe

item-LochaberAxe = { $count ->
    [one] Hacha de Lago
   *[other] Hachas de Lago
}
    .gender = feminine-un
    .description = Un hacha de asta enorme, forjada para romper filas y arrancar a los jinetes de sus monturas

item-Labrys = Labrys
    .gender = masculine
    .description = Un hacha con enormes hojas iguales a cada lado del mango, que permite golpes giratorios continuos en manos de un guerrero hábil

item-MorningStar = { $count ->
    [one] Morgenstern
   *[other] Morgensterns
}
    .gender = masculine
    .description = Una bola de metal maciza erizada de púas, montada sobre un mango corto. Es un arma de una elegancia salvaje

item-Mace = { $count ->
    [one] Maza
   *[other] Mazas
}
    .gender = feminine
    .description = Simple, sólida y absolutamente implacable, la maza es un arma hecha para aplastar

item-SpikedMace = { $count ->
    [one] Maza con púas
   *[other] Mazas con púas
}
    .gender = feminine
    .description = Une la fuerza aplastante de una maza con la mordida de una hoja: la maza con púas es un híbrido cruel

item-WarHammer = { $count ->
    [one] Martillo de guerra
   *[other] Martillos de guerra
}
    .gender = masculine
    .description = El martillo de guerra es una herramienta de brutalidad precisa: un arma forjada para romper huesos y abrir armaduras a golpes

item-GreatHammer = { $count ->
    [one] Gran martillo
   *[other] Grandes martillos
}
    .gender = masculine
    .description = Un arma imponente a dos manos: el gran martillo es pura fuerza destructiva hecha objeto

item-GreatFlail = { $count ->
    [one] Gran mangual
   *[other] Grandes manguales
}
    .gender = masculine
    .description = El gran mangual es un arma colosal y caótica: un asta larga con varias cabezas pesadas con púas que cuelgan de cadenas

item-ShortBow = { $count ->
    [one] Arco corto
   *[other] Arcos cortos
}
    .gender = masculine
    .description = Compacto, rápido y fácil de manejar, el arco corto es el arma preferida de hostigadores, exploradores y guardabosques ágiles

item-RecurveBow = { $count ->
    [one] Arco recurvo
   *[other] Arcos recurvos
}
    .gender = masculine
    .description = El arco recurvo tiene palas elegantes, curvadas hacia afuera, que guardan más energía y dan más fuerza en un tamaño compacto

item-LongBow = { $count ->
    [one] Arco largo
   *[other] Arcos largos
}
    .gender = masculine
    .description = El arco largo es un arma de guerra imponente, casi tan alta como quien la usa.

item-CrabBow = { $count ->
    [one] Arco cangrejo
   *[other] Arcos cangrejo
}
    .gender = masculine
    .description = El arco cangrejo es un arma rara y exótica, conocida por sus palas cortas, gruesas y muy curvadas, que recuerdan a las pinzas de un cangrejo

item-CompoundBow = { $count ->
    [one] Arco compuesto
   *[other] Arcos compuestos
}
    .gender = masculine
    .description = El arco compuesto usa un sistema de poleas, levas y cables de tensión para dar una potencia extraordinaria con un esfuerzo mínimo

item-HandCrossbow = { $count ->
    [one] Ballesta de mano
   *[other] Ballestas de mano
}
    .gender = feminine
    .description = La ballesta de mano es un arma pequeña y fácil de ocultar, la favorita de espías, pícaros y asesinos

item-Arbalest = { $count ->
    [one] Ballesta pesada
   *[other] Ballestas pesadas
}
    .gender = feminine
    .description = La ballesta pesada es el titán de las ballestas. Enorme y reforzada, lanza virotes gruesos que destrozan armaduras a gran distancia

item-LightCrossbow = { $count ->
    [one] Ballesta ligera
   *[other] Ballestas ligeras
}
    .gender = feminine
    .description = La ballesta ligera es el arma habitual de milicias, viajeros y aventureros, por su equilibrio entre facilidad y confianza

item-LeverCrossbow = { $count ->
    [one] Ballesta de palanca
   *[other] Ballestas de palanca
}
    .gender = feminine
    .description = La ballesta de palanca es un arma ingeniosa y eficiente, con un sistema de palanca que permite recargar rápido sin perder potencia

item-WindlassCrossbow = { $count ->
    [one] Ballesta de torno
   *[other] Ballestas de torno
}
    .gender = feminine
    .description = Esta ballesta se recarga de forma más lenta y pausada, a cambio de una potencia inmensa y una gran capacidad de perforar armaduras

item-Vest = { $count ->
    [one] Chaleco
   *[other] Chalecos
}
    .gender = masculine
    .description = Una armadura ligera que protege el pecho

item-Gloves = Guantes
    .gender = masculine-plural
    .description = Guantes suaves y abrigados

item-Boots = Botas
    .gender = feminine-plural
    .description = Botas cómodas para viajar

item-Coif = { $count ->
    [one] Cofia
   *[other] Cofias
}
    .gender = feminine
    .description = Una prenda para la cabeza, parecida a una capucha, que protege y queda bien

item-Pants = { $count ->
    [one] Pantalón
   *[other] Pantalones
}
    .gender = masculine
    .description = Una armadura ligera que protege las piernas

item-Platemail = { $count ->
    [one] Coraza de placas
   *[other] Corazas de placas
}
    .gender = feminine
    .description = Un conjunto pesado de peto y espaldar, forjado para desviar hojas y absorber los golpes al torso.

item-Gauntlets = Guanteletes
    .gender = masculine-plural
    .description = Guantes duros articulados en las uniones, que protegen las manos y permiten agarrar y controlar el arma

item-Greaves = Grebas
    .gender = feminine-plural
    .description = Protectores para las canillas, que cuidan de los golpes la parte baja de las piernas y los pies

item-Helmet = { $count ->
    [one] Yelmo
   *[other] Yelmos
}
    .gender = masculine
    .description = Un yelmo de acero macizo que protege el cráneo y la cara, a menudo con visera o protector nasal

item-Legguards = Musleras
    .gender = feminine-plural
    .description = Armadura de placas para los muslos y las rodillas, que ofrece una gran defensa sin restringir del todo el movimiento de las piernas.

item-Ring = { $count ->
    [one] Anillo
   *[other] Anillos
}
    .gender = masculine
    .description = Una banda circular que se lleva en el dedo. Puede servir como símbolo de estatus o como protección

item-Necklace = { $count ->
    [one] Collar
   *[other] Collares
}
    .gender = masculine
    .description = Un cordón, una cadena o una banda que se lleva en el cuello, a menudo con un dije o un amuleto.

item-SparkWand = { $count ->
    [one] Varita de chispas
   *[other] Varitas de chispas
}
    .gender = feminine
    .description = Una varita mágica que cada tanto emite pequeños arcos de energía

item-InertWand = { $count ->
    [one] Varita inerte
   *[other] Varitas inertes
}
    .gender = feminine
    .description = Una varita cuya magia se agotó por completo. Ya no responde a ninguna orden, aunque su artesanía todavía tiene algo de valor

item-Bread = { $count ->
    [one] Pan
   *[other] Panes
}
    .gender = masculine
    .description = Una hogaza crocante, horneada esta mañana
    .use = Restaura { $foodRestoration }{ RESOURCE("Food") }

item-Cheese = { $count ->
    [one] Queso
   *[other] Quesos
}
    .gender = masculine
    .description = Una porción de queso duro que dura semanas
    .use = Restaura { $foodRestoration }{ RESOURCE("Food") }

item-CookedMeat = { $count ->
    [one] Carne cocida
   *[other] Carnes cocidas
}
    .gender = feminine
    .description = Un trozo de carne asado al fuego
    .use = Restaura { $foodRestoration }{ RESOURCE("Food") }

item-Beer = { $count ->
    [one] Cerveza
   *[other] Cervezas
}
    .gender = feminine
    .description = Una jarra espumosa de cerveza local
    .use = Restaura { $foodRestoration }{ RESOURCE("Food") }

item-MeatStew = { $count ->
    [one] Guiso de carne
   *[other] Guisos de carne
}
    .gender = masculine
    .description = Un guiso caliente de carne y verduras
    .use = Restaura { $foodRestoration }{ RESOURCE("Food") }

item-Carrot = { $count ->
    [one] Zanahoria
   *[other] Zanahorias
}
    .gender = feminine
    .description = Una raíz naranja y crocante, todavía con algo de tierra
    .use = Restaura { $foodRestoration }{ RESOURCE("Food") }

item-Potato = { $count ->
    [one] Papa
   *[other] Papas
}
    .gender = feminine
    .description = Un humilde tubérculo que llena la panza
    .use = Restaura { $foodRestoration }{ RESOURCE("Food") }

item-Cabbage = { $count ->
    [one] Repollo
   *[other] Repollos
}
    .gender = masculine
    .description = Una cabeza grande de hojas verdes y apretadas
    .use = Restaura { $foodRestoration }{ RESOURCE("Food") }

item-Tomato = { $count ->
    [one] Tomate
   *[other] Tomates
}
    .gender = masculine
    .description = Un tomate rojo, maduro y jugoso
    .use = Restaura { $foodRestoration }{ RESOURCE("Food") }

item-Onion = { $count ->
    [one] Cebolla
   *[other] Cebollas
}
    .gender = feminine
    .description = Hace llorar a quien cocina y mejora cualquier plato
    .use = Restaura { $foodRestoration }{ RESOURCE("Food") }

item-Garlic = { $count ->
    [one] Ajo
   *[other] Ajos
}
    .gender = masculine
    .description = Un bulbo picante que, según dicen, aleja a los malos espíritus
    .use = Restaura { $foodRestoration }{ RESOURCE("Food") }

item-BlankScroll = { $count ->
    [one] Pergamino en blanco
   *[other] Pergaminos en blanco
}
    .gender = masculine
    .description = Un pergamino sin nada escrito

## Categorías de objetos

item-category-ConsumablePotion = Consumible - Poción
item-category-ConsumableFoodIngredient = Comida - Ingrediente
item-category-ConsumableFoodBasic = Comida - Básica
item-category-ConsumableDish = Comida - Plato
item-category-ConsumableDrink = Comida - Bebida
item-category-ScrollRed = Pergamino - Rojo
item-category-ScrollGreen = Pergamino - Verde
item-category-ScrollBlue = Pergamino - Azul
item-category-ScrollBlack = Pergamino - Negro
item-category-WeaponSword = Arma - Espada
item-category-WeaponAxe = Arma - Hacha
item-category-WeaponBlunt = Arma - Contundente
item-category-WeaponDagger = Arma - Daga
item-category-WeaponBow = Arma - Arco
item-category-Ammunition = Munición
item-category-WeaponCrossbow = Arma - Ballesta
item-category-Shield = Escudo
item-category-ArmorHeavy = Armadura - Pesada
item-category-ArmorLight = Armadura - Ligera
item-category-Ring = Anillo
item-category-Necklace = Collar
item-category-Tool = Herramienta
item-category-Wand = Varita
item-category-Rotten = Restos podridos
item-category-Valuable = Objeto de valor
item-category-ValuableGold = Objeto de valor - Oro
item-category-Misc = Varios
item-category-ScrollBlank = Pergamino - En blanco
item-category-Recipe = Receta

## Materiales. El nombre del objeto es el de uno hecho con ese material.

material-Iron = Hierro
    .item-name = { $itemName } de hierro

material-Steel = Acero
    .item-name = { $itemName } de acero

## Telas. El nombre del objeto es el de uno hecho con esa tela.

fabric-Cloth = Tela
    .item-name = { $itemName } de tela

fabric-Leather = Cuero
    .item-name = { $itemName } de cuero

fabric-Hardleather = Cuero duro
    .item-name = { $itemName } de cuero duro

## Encantamientos. $itemName ya incluye el material o la tela.

enchantment-ArcanistEnchantment = { $itemName } { $gender ->
    [feminine] arcana
    [feminine-un] arcana
    [masculine-plural] arcanos
    [feminine-plural] arcanas
   *[masculine] arcano
}
enchantment-ArchmageEnchantment = { $itemName } del Archimago
enchantment-WardingEnchantment = { $itemName } de Protección
enchantment-GildedEnchantment = { $itemName } { $gender ->
    [feminine] adornada
    [feminine-un] adornada
    [masculine-plural] adornados
    [feminine-plural] adornadas
   *[masculine] adornado
}
enchantment-ScoutingEnchantment = { $itemName } de Vigía

## Crafteo

item-Hop = { $count ->
    [one] Lúpulo
   *[other] Lúpulos
}
    .gender = masculine
    .description = Un cono verde de una planta trepadora. Amargo por sí solo, le da su sabor a la cerveza
    .use = Restaura { $foodRestoration }{ RESOURCE("Food") }

item-Yeast = { $count ->
    [one] Levadura
   *[other] Levaduras
}
    .gender = feminine
    .description = Una pasta pálida y quebradiza que está viva. Convierte el agua y el grano en algo mejor
    .use = Restaura { $foodRestoration }{ RESOURCE("Food") }

item-WoodLog = { $count ->
    [one] Leño
   *[other] Leños
}
    .gender = masculine
    .description = Un pedazo seco de una rama, bueno para quemar o para trabajarlo

item-WaterFlask = { $count ->
    [one] Frasco de agua
   *[other] Frascos de agua
}
    .gender = masculine
    .description = Un frasco de agua limpia, para craftear donde no hay
    .crafting = se vacía

item-Torch = { $count ->
    [one] Antorcha
   *[other] Antorchas
}
    .gender = feminine
    .description = Luz para la mano secundaria, y fuego para craftear hasta que se gasta
    .crafting = -10 de estado

item-CampfireKit = { $count ->
    [one] Kit de fogata
   *[other] Kits de fogata
}
    .gender = masculine
    .description = Leños y yesca atados, listos para encenderse en el suelo
    .use = Enciende una fogata junto a vos por { $rounds } rondas

item-IronIngot = { $count ->
    [one] Lingote de hierro
   *[other] Lingotes de hierro
}
    .gender = masculine
    .description = Una barra de hierro, lista para el yunque

item-SteelIngot = { $count ->
    [one] Lingote de acero
   *[other] Lingotes de acero
}
    .gender = masculine
    .description = Una barra de acero, más difícil de encontrar y mejor para forjar

item-MeatStewRecipeItem = { $count ->
    [one] Receta de guiso de carne
   *[other] Recetas de guiso de carne
}
    .gender = feminine

item-BeerRecipeItem = { $count ->
    [one] Receta de cerveza
   *[other] Recetas de cerveza
}
    .gender = feminine

item-BluePotionRecipeItem = { $count ->
    [one] Receta de poción azul
   *[other] Recetas de poción azul
}
    .gender = feminine

item-ShortSwordRecipeItem = { $count ->
    [one] Receta de espada corta
   *[other] Recetas de espada corta
}
    .gender = feminine

item-LongSwordRecipeItem = { $count ->
    [one] Receta de espada larga
   *[other] Recetas de espada larga
}
    .gender = feminine

item-GreatSwordRecipeItem = { $count ->
    [one] Receta de espadón
   *[other] Recetas de espadón
}
    .gender = feminine

item-SparkWandRecipeItem = { $count ->
    [one] Receta de varita de chispas
   *[other] Recetas de varita de chispas
}
    .gender = feminine

# Los tienen todos los objetos de receta
item-recipe =
    .description = Una página con pasos, cantidades y las manchas de quien los siguió antes
    .use = Leela para aprender a craftear: { $recipe }

# Las categorías de la pantalla de crafteo
recipe-category-Survival = Supervivencia
    .description = Lo que te mantiene con vida lejos de la ciudad
recipe-category-Food = Comida
    .description = Comidas que valen más que sus ingredientes
recipe-category-Drinks = Bebidas
    .description = Preparaciones para tomar
recipe-category-Alchemy = Alquimia
    .description = Pociones y otras mezclas
recipe-category-Wands = Varitas
    .description = Magia puesta en varitas
recipe-category-Scrolls = Pergaminos
    .description = Magia escrita en pergaminos
recipe-category-Swords = Espadas
    .description = Espadas, forjadas en un yunque
recipe-category-Axes = Hachas
    .description = Hachas, forjadas en un yunque
recipe-category-BluntWeapons = Armas contundentes
    .description = Mazas, martillos y manguales
recipe-category-Daggers = Dagas
    .description = Hojas cortas
recipe-category-Bows = Arcos
    .description = Arcos y lo que disparan
recipe-category-Crossbows = Ballestas
    .description = Ballestas y lo que disparan
recipe-category-HeavyArmor = Armadura pesada
    .description = Protección hecha de metal
recipe-category-LightArmor = Armadura ligera
    .description = Protección hecha de tela
recipe-category-Jewelry = Joyería
    .description = Anillos y collares

# Lo que piden las recetas además de ingredientes, y quién lo da. Lo que lo da, con 36 caracteres como máximo.
crafting-source-Fire = Fuego
    .providers = hogar, fogata, antorcha o Chispa
crafting-source-Water = Agua
    .providers = agua, frasco de agua
crafting-source-Anvil = Yunque
    .providers = un yunque cerca

# Los grupos de ingredientes
ingredient-group-Vegetable = Cualquier verdura
ingredient-group-BaseMetalIngot = Lingotes de un metal

## Gathering
item-Pickaxe = { $count ->
    [one] Pico
   *[other] Picos
}
    .gender = masculine
    .description = Sirve para extraer minerales de las vetas

item-FishingRod = { $count ->
    [one] Caña de pescar
   *[other] Cañas de pescar
}
    .gender = feminine
    .description = Sirve para pescar en los ríos

item-CopperOre = { $count ->
    [one] Mineral de cobre
   *[other] Minerales de cobre
}
    .gender = masculine
    .description = Mineral para fabricar bronce

item-TinOre = { $count ->
    [one] Mineral de estaño
   *[other] Minerales de estaño
}
    .gender = masculine
    .description = Mineral para fabricar bronce

item-Coal = { $count ->
    [one] Carbón
   *[other] Trozos de carbón
}
    .gender = masculine
    .description = Combustible mineral para fabricar acero

item-IronOre = { $count ->
    [one] Mineral de hierro
   *[other] Minerales de hierro
}
    .gender = masculine
    .description = Mineral para fabricar lingotes de hierro

item-BronzeIngot = { $count ->
    [one] Lingote de bronce
   *[other] Lingotes de bronce
}
    .gender = masculine
    .description = Una barra de bronce lista para el yunque

item-SmallFish = { $count ->
    [one] Pescado chico
   *[other] Pescados chicos
}
    .gender = masculine
    .description = Un pescado chico que se puede comer crudo o cocinar
    .use = Restaura { $foodRestoration }{ RESOURCE("Food") }

item-BigFish = { $count ->
    [one] Pescado grande
   *[other] Pescados grandes
}
    .gender = masculine
    .description = Un pescado grande que se puede comer crudo o cocinar
    .use = Restaura { $foodRestoration }{ RESOURCE("Food") }

item-CookedFish = { $count ->
    [one] Pescado cocido
   *[other] Pescados cocidos
}
    .gender = masculine
    .description = Pescado cocido al fuego
    .use = Restaura { $foodRestoration }{ RESOURCE("Food") }

material-Bronze = Bronce
    .item-name = { $itemName } de bronce

recipe-category-Ingots = Lingotes
    .description = Fundí minerales para fabricar lingotes
ingredient-group-Fish = Cualquier pescado

item-Arrow = { $count ->
    [one] Flecha
   *[other] Flechas
}
    .gender = feminine
    .description = Un proyectil para un arco
item-Bolt = { $count ->
    [one] Virote
   *[other] Virotes
}
    .gender = masculine
    .description = Un proyectil para una ballesta

item-AloeVera = { $count ->
    [one] Aloe vera
   *[other] Aloe vera
}
    .description = Planta medicinal utilizada para elaborar pociones curativas.
    .gender = masculine

item-ClothRoll = { $count ->
    [one] Rollo de tela
   *[other] Rollos de tela
}
    .description = Tela para fabricar cuerdas y refugios.
    .gender = masculine

item-Rope = { $count ->
    [one] Cuerda
   *[other] Cuerdas
}
    .description = Una cuerda resistente.
    .gender = feminine

item-Tent = { $count ->
    [one] Tienda
   *[other] Tiendas
}
    .description = Un refugio portátil pesado para el grupo.
    .gender = feminine
    .use = Armá un refugio

item-LightHealingPotion = { $count ->
    [one] Poción de curación leve
   *[other] Pociones de curación leve
}
    .description = Una poción que restaura la salud.
    .gender = feminine
    .use = Restaura { $healing }{ RESOURCE("Hp") }


item-TentRecipeItem = { $count ->
    [one] Receta de tienda
   *[other] Recetas de tienda
}
    .gender = feminine

item-Hemp = { $count ->
    [one] Cáñamo
   *[other] Cáñamo
}
    .gender = masculine
    .description = Fibras vegetales para fabricar cuerdas.

recipe-HempRope = Cuerda (cáñamo)

item-OpenFacedHelmet = { $count ->
    [one] Yelmo abierto
   *[other] Yelmos abiertos
}
    .gender = masculine
    .description = Yelmo abierto

item-GreatHelm = { $count ->
    [one] Gran yelmo
   *[other] Grandes yelmos
}
    .gender = masculine
    .description = Gran yelmo

item-NasalHelm = { $count ->
    [one] Yelmo nasal
   *[other] Yelmos nasales
}
    .gender = masculine
    .description = Yelmo nasal

item-Spangenhelm = { $count ->
    [one] Yelmo segmentado
   *[other] Yelmos segmentados
}
    .gender = masculine
    .description = Yelmo segmentado

item-ChainCoif = { $count ->
    [one] Cofia de malla
   *[other] Cofias de malla
}
    .gender = feminine
    .description = Cofia de malla

item-Hood = { $count ->
    [one] Capucha
   *[other] Capuchas
}
    .gender = feminine
    .description = Capucha

item-PaddedCap = { $count ->
    [one] Gorro acolchado
   *[other] Gorros acolchados
}
    .gender = masculine
    .description = Gorro acolchado

item-RitualHeadband = { $count ->
    [one] Cinta ritual
   *[other] Cintas rituales
}
    .gender = feminine
    .description = Cinta ritual

item-MysticHood = { $count ->
    [one] Capucha mística
   *[other] Capuchas místicas
}
    .gender = feminine
    .description = Capucha mística

item-RitualCowl = { $count ->
    [one] Capucha ritual
   *[other] Capuchas rituales
}
    .gender = feminine
    .description = Capucha ritual

item-Breastplate = { $count ->
    [one] Peto
   *[other] Petos
}
    .gender = masculine
    .description = Peto

item-FullPlate = { $count ->
    [one] Armadura de placas completa
   *[other] Armaduras de placas completas
}
    .gender = feminine
    .description = Armadura de placas completa

item-ScaleShirt = { $count ->
    [one] Camisa de escamas
   *[other] Camisas de escamas
}
    .gender = feminine
    .description = Camisa de escamas

item-Chainmail = { $count ->
    [one] Cota de malla
   *[other] Cotas de malla
}
    .gender = feminine
    .description = Cota de malla

item-Brigandine = { $count ->
    [one] Brigantina
   *[other] Brigantinas
}
    .gender = feminine
    .description = Brigantina

item-Jacket = { $count ->
    [one] Chaqueta
   *[other] Chaquetas
}
    .gender = feminine
    .description = Chaqueta

item-Gambeson = { $count ->
    [one] Gambesón
   *[other] Gambesones
}
    .gender = masculine
    .description = Gambesón

item-ChannelersRobe = { $count ->
    [one] Túnica de canalización
   *[other] Túnicas de canalización
}
    .gender = feminine
    .description = Túnica de canalización

item-WardweaversRobe = { $count ->
    [one] Túnica de protección
   *[other] Túnicas de protección
}
    .gender = feminine
    .description = Túnica de protección

item-RitualRobe = { $count ->
    [one] Túnica ritual
   *[other] Túnicas rituales
}
    .gender = feminine
    .description = Túnica ritual

item-MittenGauntlets = Guanteletes de manopla
    .gender = masculine-plural
    .description = Guanteletes de manopla

item-PlateGauntlets = Guanteletes de placas
    .gender = masculine-plural
    .description = Guanteletes de placas

item-MailGloves = Guantes de malla
    .gender = masculine-plural
    .description = Guantes de malla

item-ScaleGloves = Guantes de escamas
    .gender = masculine-plural
    .description = Guantes de escamas

item-RivetedGloves = Guantes remachados
    .gender = masculine-plural
    .description = Guantes remachados

item-FingerlessGloves = Guantes sin dedos
    .gender = masculine-plural
    .description = Guantes sin dedos

item-ReinforcedGloves = Guantes reforzados
    .gender = masculine-plural
    .description = Guantes reforzados

item-SilkenWraps = Vendas de seda
    .gender = feminine-plural
    .description = Vendas de seda

item-ChannelingGloves = Guantes de canalización
    .gender = masculine-plural
    .description = Guantes de canalización

item-RitualGloves = Guantes rituales
    .gender = masculine-plural
    .description = Guantes rituales

item-Poleyns = Rodilleras de placas
    .gender = feminine-plural
    .description = Rodilleras de placas

item-PlateLegguards = Grebas de placas
    .gender = feminine-plural
    .description = Grebas de placas

item-MailLeggings = Calzas de malla
    .gender = feminine-plural
    .description = Calzas de malla

item-ScaleLeggings = Calzas de escamas
    .gender = feminine-plural
    .description = Calzas de escamas

item-SplintedLeggings = Calzas laminadas
    .gender = feminine-plural
    .description = Calzas laminadas

item-Breeches = Calzones
    .gender = masculine-plural
    .description = Calzones

item-PaddedLeggings = Calzas acolchadas
    .gender = feminine-plural
    .description = Calzas acolchadas

item-MysticTrousers = Pantalones místicos
    .gender = masculine-plural
    .description = Pantalones místicos

item-ChannelingSkirt = { $count ->
    [one] Falda de canalización
   *[other] Faldas de canalización
}
    .gender = feminine
    .description = Falda de canalización

item-RitualLegwraps = Vendas rituales
    .gender = feminine-plural
    .description = Vendas rituales

item-Sabatons = Escarpes
    .gender = masculine-plural
    .description = Escarpes

item-PlateBoots = Botas de placas
    .gender = feminine-plural
    .description = Botas de placas

item-MailBoots = Botas de malla
    .gender = feminine-plural
    .description = Botas de malla

item-ScaleBoots = Botas de escamas
    .gender = feminine-plural
    .description = Botas de escamas

item-SplintedBoots = Botas laminadas
    .gender = feminine-plural
    .description = Botas laminadas

item-SoftShoes = Zapatos blandos
    .gender = masculine-plural
    .description = Zapatos blandos

item-ReinforcedBoots = Botas reforzadas
    .gender = feminine-plural
    .description = Botas reforzadas

item-MysticSlippers = Zapatillas místicas
    .gender = feminine-plural
    .description = Zapatillas místicas

item-ChannelingBoots = Botas de canalización
    .gender = feminine-plural
    .description = Botas de canalización

item-RitualShoes = Zapatos rituales
    .gender = masculine-plural
    .description = Zapatos rituales

item-RedStaff = { $count ->
    [one] Bastón rojo
   *[other] Bastóns rojo
}
    .gender = masculine
    .description = Bastón rojo

item-BlueStaff = { $count ->
    [one] Bastón azul
   *[other] Bastóns azul
}
    .gender = masculine
    .description = Bastón azul

item-GreenStaff = { $count ->
    [one] Bastón verde
   *[other] Bastóns verde
}
    .gender = masculine
    .description = Bastón verde

item-BlackStaff = { $count ->
    [one] Bastón negro
   *[other] Bastóns negro
}
    .gender = masculine
    .description = Bastón negro

item-PrismaticStaff = { $count ->
    [one] Bastón prismático
   *[other] Bastóns prismático
}
    .gender = masculine
    .description = Bastón prismático

item-Buckler = { $count ->
    [one] Broquel
   *[other] Broquels
}
    .gender = masculine
    .description = Broquel

item-RoundShield = { $count ->
    [one] Escudo redondo
   *[other] Escudos redondo
}
    .gender = masculine
    .description = Escudo redondo

item-KiteShield = { $count ->
    [one] Escudo de cometa
   *[other] Escudos de cometa
}
    .gender = masculine
    .description = Escudo de cometa

item-TowerShield = { $count ->
    [one] Escudo de torre
   *[other] Escudos de torre
}
    .gender = masculine
    .description = Escudo de torre

item-HardsteelIngot = { $count ->
    [one] Lingote de acero duro
   *[other] Lingotes de acero duro
}
    .gender = masculine
    .description = Lingote de acero duro

item-VolcaniteIngot = { $count ->
    [one] Lingote de volcanita
   *[other] Lingotes de volcanita
}
    .gender = masculine
    .description = Lingote de volcanita

item-LeatherRoll = { $count ->
    [one] Rollo de cuero
   *[other] Rollos de cuero
}
    .gender = masculine
    .description = Rollo de cuero

item-HardleatherRoll = { $count ->
    [one] Rollo de cuero duro
   *[other] Rollos de cuero duro
}
    .gender = masculine
    .description = Rollo de cuero duro

item-ElegantLeatherRoll = { $count ->
    [one] Rollo de cuero elegante
   *[other] Rollos de cuero elegante
}
    .gender = masculine
    .description = Rollo de cuero elegante

item-MagicLeatherRoll = { $count ->
    [one] Rollo de cuero mágico
   *[other] Rollos de cuero mágico
}
    .gender = masculine
    .description = Rollo de cuero mágico

item-category-WeaponStaff = Bastones

item-category-ArmorMedium = Armadura - Media

item-category-ArmorRobe = Armadura - Túnicas

material-Hardsteel = Acero duro
    .item-name = { $itemName } de acero duro

material-Volcanite = Volcanita
    .item-name = { $itemName } de volcanita

fabric-ElegantLeather = Cuero elegante
    .item-name = { $itemName } de cuero elegante

fabric-MagicLeather = Cuero mágico
    .item-name = { $itemName } de cuero mágico

ingredient-group-BaseFabricRoll = Cualquier rollo de tela
