### Los menús de antes y durante una partida. Las teclas entre corchetes son las mismas en todos los idiomas.

## Compartidos. Los títulos de los campos tienen 12 caracteres como máximo (6 para menu-name), y los botones 38.

menu-back = [Esc] Volver
menu-name = Nombre
menu-address = Dirección
menu-port = Puerto
menu-name-missing = Escribí tu nombre
menu-port-invalid = El puerto debe ser un número del 1 al 65535

## Menú principal

menu-start-new-game = [N] Nueva partida
menu-start-load = [L] Cargar partida
menu-start-host = [H] Crear una partida
menu-start-join = [J] Unirse a una partida
menu-start-exit = [Esc] Salir
# Cambia al idioma siguiente. $language es el nombre del actual.
menu-start-language = [I] Idioma: { $language }

## Crear una partida y unirse a una

menu-host-title = CREAR UNA PARTIDA
# 38 caracteres como máximo
menu-host-different-versions-off = [F4] Permitir otras versiones (no)
menu-host-different-versions-on = [F4] Permitir otras versiones (sí)
menu-host-confirm = [Enter] Crear
menu-join-title = UNIRSE A UNA PARTIDA
menu-join-confirm = [Enter] Unirse
menu-join-lan-games = Partidas en tu red
# El nombre de una partida en la lista: 34 caracteres como máximo
menu-join-game-of = Partida de { $player }
menu-join-game-of-someone = Partida de alguien
menu-join-searching = Buscando partidas... Para unirte a una de otra red, escribí su dirección.
# 14 caracteres como máximo
menu-join-in-lobby = En la sala
# 14 caracteres como máximo
menu-join-playing = Jugando
menu-join-another-version = Otra versión
menu-join-another-version-allowed = Se permite otra versión
menu-join-keys = [Arriba/Abajo] Elegir una partida   [Tab] Campo siguiente
menu-join-address-missing = Escribí la dirección del anfitrión

## Por qué no se pudo unir

menu-rejected-version = El anfitrión juega con otra versión del juego
menu-rejected-invalid-name = Ese nombre no se puede usar
menu-rejected-name-in-use = Alguien en la partida ya tiene ese nombre
menu-rejected-full = La partida está llena
menu-rejected-already-started = La partida ya empezó, y no estás entre sus jugadores
menu-rejected-declined = El anfitrión no te dejó entrar
menu-rejected-banned = El anfitrión te bloqueó de sus partidas
menu-rejected-unknown = No se pudo conectar con la partida

## Cargar

menu-load-title = CARGAR PARTIDA
menu-load-port-note = Las partidas con otros jugadores se crean en este puerto
menu-load-confirm = [Enter] Cargar
menu-load-no-saves = No hay partidas guardadas
menu-load-single-player = Un jugador
menu-load-nothing-selected = No hay ninguna partida para cargar
menu-load-keys = [Arriba/Abajo] Elegir

## Lo que está pasando mientras el jugador espera

menu-waiting-cancel = [Esc] Cancelar
menu-opening-creation = Abriendo la creación de personaje...
menu-loading = Cargando '{ $save }'...
menu-starting = Iniciando la partida...
menu-connecting = Conectando con { $address }...
menu-waiting-approval = Esperando que el anfitrión te deje entrar...
menu-creating-world = Creando el mundo...
menu-selecting-character = Eligiendo el personaje...
menu-choice-not-sent = No se pudo enviar la elección del personaje.
menu-host-failed = No se puede crear la partida en el puerto { $port }: { $reason }
menu-join-failed = No se pudo entrar a la partida
menu-connection-failed = No se pudo conectar: { $reason }
menu-connection-lost = Se perdió la conexión con la partida: { $reason }

## Sala. Los textos largos de la izquierda tienen 78 caracteres como máximo.

menu-lobby-title = SALA
menu-lobby-start = [Enter] Iniciar la partida
menu-lobby-ready = [R] Listo
menu-lobby-not-ready = [R] No listo
menu-lobby-create-character = [C] Crear personaje
menu-lobby-edit-character = [C] Editar personaje
menu-lobby-choose-character = [C] Elegir personaje
menu-lobby-leave = [Esc] Salir
menu-lobby-loaded = Partida cargada: '{ $save }'. Elijan entre los personajes originales:
menu-lobby-loaded-note = Los personajes de quienes no se unan no hacen nada hasta que lo hagan.
menu-lobby-addresses = Los demás se unen con una de estas direcciones:
menu-lobby-address = { $address }  puerto { $port }
menu-lobby-firewall = Si el firewall pregunta, permití el juego en redes privadas para que entren.
menu-lobby-everyone-ready = Todos están listos
menu-lobby-waiting-players = Esperando que todos estén listos
menu-lobby-waiting-host = Esperando que el anfitrión inicie la partida
menu-lobby-character-needed = Elegí un personaje para poder estar listo
menu-lobby-living-needed = Alguien tiene que elegir un personaje vivo para empezar
menu-lobby-players = Jugadores ({ $count }/{ $capacity })
# El estado de un jugador: 10 caracteres como máximo
menu-lobby-state-host = Anfitrión
menu-lobby-state-ready = Listo
menu-lobby-state-not-ready = No listo
menu-lobby-choosing = Eligiendo...
menu-lobby-away = Ausente
menu-lobby-you = (vos)
menu-lobby-bans = Direcciones bloqueadas
menu-lobby-no-bans = No hay nadie bloqueado
menu-lobby-bans-keys = [Arriba/Abajo] Elegir [Supr] Desbloquear

## Jugadores que piden entrar. 48 caracteres como máximo.

menu-requests-title = PEDIDOS PARA ENTRAR
menu-requests-none = Nadie está pidiendo entrar
menu-requests-more = ...y { $count } más
menu-requests-keys = [F1] Aceptar [F2] Rechazar [F3] Bloquear

## Menú durante una partida. 60 caracteres como máximo.

menu-pause-title = MENÚ
menu-pause-resume = [Esc] Continuar
menu-pause-save = [S] Guardar la partida
menu-pause-end = [L] Terminar la partida para todos
menu-pause-leave = [L] Dejar la partida
menu-pause-main-menu = [L] Volver al menú principal
menu-pause-end-warning = Todos van a volver al menú principal.
menu-pause-lost-warning = Esta partida se va a perder.
menu-pause-confirm = ¿Lo confirmás?
menu-pause-yes = [Y] Sí
menu-pause-no = [N] No

## Guardar. 58 caracteres como máximo.

menu-save-title = GUARDAR LA PARTIDA
menu-save-submit = [Enter] Guardar
menu-save-back = [Esc] Volver
menu-saving = Guardando...
menu-saved = Guardada como '{ $save }'
menu-save-impossible = Esta partida no se puede guardar

menu-keyboard-settings = Configuración del teclado

menu-keyboard-settings-shortcut = [K] Configuración del teclado
