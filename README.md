# Birds Hunter

## Overview

**Birds Hunter** is a simple shooting game developed in C#.

In the game:

- A hunter continuously moves from left to right across the screen.
- The objective is to eliminate all birds by shooting them.
- Bullets are fired by pressing **Enter**.
- The game can be exited at any time by pressing **Q**.

---

## Controls

| Key | Action |
|------|----------|
| Enter | Fire a bullet |
| Q | Exit the game |

---

## Requirements

Before running the project, make sure the following dependency is installed:

- **StbImageSharp** version 2.30.15 (used for loading and displaying images)

---

## Build & Run

1. Open a terminal in the project directory.
2. Restore the required packages:

```bash
dotnet restore
```

3. Build the project:

```bash
dotnet build
```

4. Run the project:

```bash
dotnet run
```

---

## Notes

- Ensure that all required image assets are present in the project directory.
- Make sure the StbImage dependency is correctly installed before launching the game.
