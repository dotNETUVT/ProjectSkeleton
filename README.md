# Survival in Middle-earth

Small SDL/.NET game made on top of the ProjectSkeleton starter.

## Description

Survival in Middle-earth is a simple Vampire Survivors style arena game. At the start the player chooses between two characters:

- Aragorn - warrior, more health, melee sword attack with left click.
- Gandalf - mage, less health, ranged magic attack with left click.

Orcs, Uruk-hai and Trolls spawn around the arena and walk toward the player. The player moves around, attacks with the mouse, defeats enemies and collects green XP orbs. After each level up, the game pauses and the player chooses one stat upgrade: damage, health, or speed/attack rate.

The player wins by surviving 90 seconds or reaching level 8. The player loses when HP reaches 0. The best score is saved in `save.json`.

## Controls

- `1` in menu: choose Aragorn
- `2` in menu: choose Gandalf
- `WASD` or arrow keys: move
- `Q`: move up-left
- `E`: move up-right
- Left mouse click: attack toward the mouse
- `1`, `2`, `3` after level up: choose upgrade
- `R`: return to menu after win/loss
- `Escape`: quit

## Build and run

```bash
dotnet run
```

## Requirements covered

- Game loop: input, update, render.
- User input: character selection, movement, mouse attack, upgrade selection, restart/quit.
- Win/loss condition: survive/reach level 8 or die.
- Game state: player, enemies, shots, orbs, level, XP, timer, high score.
- Persistence: high score saved to `save.json`.
- C# features used: inheritance, interface, LINQ, generics, pattern matching.
