### The menus before and during a game. The keys in brackets are the same in every language.

## Shared. The titles of the fields have 12 characters at most (6 for menu-name), and the buttons 38.

menu-back = [Esc] Back
menu-name = Name
menu-address = Address
menu-port = Port
menu-name-missing = Write your name
menu-port-invalid = The port must be a number from 1 to 65535

## Start menu

menu-start-new-game = [N] New game
menu-start-load = [L] Load game
menu-start-host = [H] Host a game
menu-start-join = [J] Join a game
menu-start-exit = [Esc] Exit
# Changes to the next language. $language is the name of the current one.
menu-start-language = [I] Language: { $language }

## Hosting and joining

menu-host-title = HOST A GAME
# 38 characters at most
menu-host-different-versions-off = [F4] Allow different versions (off)
menu-host-different-versions-on = [F4] Allow different versions (on)
menu-host-confirm = [Enter] Host
menu-join-title = JOIN A GAME
menu-join-confirm = [Enter] Join
menu-join-lan-games = Games on your network
# The name of a game in the list: 34 characters at most
menu-join-game-of = { $player }'s game
menu-join-game-of-someone = Someone's game
menu-join-searching = Looking for games... Hosts on other networks can be joined by their address.
# 14 characters at most
menu-join-in-lobby = In the lobby
# 14 characters at most
menu-join-playing = Playing
menu-join-another-version = Another version
menu-join-another-version-allowed = Different version allowed
menu-join-keys = [Up/Down] Choose a game   [Tab] Next field
menu-join-address-missing = Write the host's address

## Why joining failed

menu-rejected-version = The host plays a different version of the game
menu-rejected-invalid-name = That name can't be used
menu-rejected-name-in-use = Someone in the game already has that name
menu-rejected-full = The game is full
menu-rejected-already-started = The game already started, and you aren't one of its players
menu-rejected-declined = The host didn't let you in
menu-rejected-banned = The host banned you from their games
menu-rejected-unknown = Couldn't connect to the game

## Loading

menu-load-title = LOAD GAME
menu-load-port-note = Saves with other players are hosted on this port
menu-load-confirm = [Enter] Load
menu-load-no-saves = There are no saved games
menu-load-single-player = Single player
menu-load-nothing-selected = There is no save to load
menu-load-keys = [Up/Down] Select

## What is going on while the player waits

menu-waiting-cancel = [Esc] Cancel
menu-opening-creation = Opening character creation...
menu-loading = Loading '{ $save }'...
menu-starting = Starting the game...
menu-connecting = Connecting to { $address }...
menu-waiting-approval = Waiting for the host to let you in...
menu-creating-world = Creating the world...
menu-selecting-character = Selecting character...
menu-choice-not-sent = The character choice couldn't be sent.
menu-host-failed = The game can't be hosted on port { $port }: { $reason }
menu-join-failed = Couldn't join the game
menu-connection-failed = Couldn't connect: { $reason }
menu-connection-lost = The connection with the game was lost: { $reason }

## Lobby. The long texts on the left have 78 characters at most.

menu-lobby-title = LOBBY
menu-lobby-start = [Enter] Start the game
menu-lobby-ready = [R] Ready
menu-lobby-not-ready = [R] Not ready
menu-lobby-create-character = [C] Create character
menu-lobby-edit-character = [C] Edit character
menu-lobby-choose-character = [C] Choose character
menu-lobby-leave = [Esc] Leave
menu-lobby-loaded = Loaded game '{ $save }'. Choose from its original party:
menu-lobby-loaded-note = The characters of those who don't join do nothing until they do.
menu-lobby-addresses = Others join with one of these addresses:
menu-lobby-address = { $address }  port { $port }
menu-lobby-firewall = If the firewall asks, allow the game on private networks so others can join.
menu-lobby-everyone-ready = Everyone is ready
menu-lobby-waiting-players = Waiting for everyone to be ready
menu-lobby-waiting-host = Waiting for the host to start the game
menu-lobby-character-needed = Choose a character to get ready
menu-lobby-living-needed = Someone has to choose a living character to start
menu-lobby-players = Players ({ $count }/{ $capacity })
# The state of a player: 10 characters at most
menu-lobby-state-host = Host
menu-lobby-state-ready = Ready
menu-lobby-state-not-ready = Not ready
menu-lobby-choosing = Choosing...
menu-lobby-away = Away
menu-lobby-you = (you)
menu-lobby-bans = Banned addresses
menu-lobby-no-bans = Nobody is banned
menu-lobby-bans-keys = [Up/Down] Select [Del] Unban

## Players asking to join. 48 characters at most.

menu-requests-title = JOIN REQUESTS
menu-requests-none = Nobody is asking to join
menu-requests-more = ...and { $count } more
menu-requests-keys = [F1] Accept [F2] Reject [F3] Ban

## Menu during a game. 60 characters at most.

menu-pause-title = MENU
menu-pause-resume = [Esc] Resume
menu-pause-save = [S] Save the game
menu-pause-end = [L] End the game for everyone
menu-pause-leave = [L] Leave the game
menu-pause-main-menu = [L] Back to the main menu
menu-pause-end-warning = Everyone will be sent back to the main menu.
menu-pause-lost-warning = This game will be lost.
menu-pause-confirm = Are you sure?
menu-pause-yes = [Y] Yes
menu-pause-no = [N] No

## Saving. 58 characters at most.

menu-save-title = SAVE THE GAME
menu-save-submit = [Enter] Save
menu-save-back = [Esc] Back
menu-saving = Saving...
menu-saved = Saved as '{ $save }'
menu-save-impossible = This game can't be saved

menu-keyboard-settings = Keyboard settings

menu-keyboard-settings-shortcut = [K] Keyboard settings
