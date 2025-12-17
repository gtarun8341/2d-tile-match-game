# 2D Tile Match Puzzle Game (Unity)

## Game Description

This is a **2D Tile Match Puzzle Game** inspired by games like **Zen Match**.  
The player matches identical tiles on a grid while following valid tile
matching rules. The game consists of multiple **predefined levels** with
increasing complexity.

The objective is to clear all tiles in each level by making valid matches
and progress through all levels to win the game.

---

## Gameplay Features

- Grid-based tile layout (6x6)
- Tile matching system with valid match rules
- Multi-turn path-based tile matching
- Gravity system where tiles fall after matches
- Level progression (5 levels)
- Match counter (score)
- Level Complete & You Win screens
- Restart and Main Menu support

---

## Core Mechanics

### Tile Matching

- Player selects two identical tiles
- Tiles must be **free** and **path-connected** to be matched
- A tile is considered **free** if:
  - There is no tile above it
  - At least one side (left or right) is free
- A valid path:
  - Can have multiple turns
  - Cannot pass through other tiles
  - Can move only through empty cells
- When a valid match is found, both tiles are removed from the grid

---

### Gravity System

- After tiles are removed, tiles above fall down to fill empty spaces
- Gravity is applied column-wise
- Implemented using a bottom-up scan of the grid

---

### Level System

- The game contains **5 predefined levels**
- Each level defines:
  - Grid size
  - Optional blocked cells
- When all tiles are cleared:
  - The next level loads automatically
- After completing the final level:
  - A **"You Win"** screen is displayed

---

### Dead Board Handling

- If no valid matches remain on the board:
  - The remaining tiles are reshuffled automatically
- This ensures the game never gets stuck

---

## UI Features

### Main Menu

- Start Game button
- Quit Game button

### In-Game UI

- Current Level display
- Match Count display

### End Screens

- Level Complete panel
- You Win panel
- Restart and Quit options

---

## Implementation Details

### Scripts Overview

- `GridManager`  
  Handles grid creation, tile placement, gravity, reshuffle logic, and path validation

- `Tile`  
  Represents individual tile data and click interaction

- `MatchManager`  
  Handles tile selection, match validation, and removal logic

- `GravityManager`  
  Applies gravity after tiles are removed

- `LevelManager`  
  Controls level loading, progression, and win conditions

- `UIManager`  
  Updates level text and match counter UI

- `TileSpriteDatabase`  
  ScriptableObject used to manage tile icon sprites

---

## How to Run the Game

1. Open the project in **Unity 2021.3.45f2**
2. Ensure the following scenes are added to **Build Settings**:
   - `MainMenu`
   - `Game`
3. Open the **MainMenu** scene
4. Click **Play**
5. Use mouse clicks to select and match tiles

---

## Challenges Faced

### 1. Path-Based Tile Matching

Searched google and found bfs is best for this multi turn games.

Implementing multi-turn path validation without passing through other tiles
was challenging. This was solved using a **Breadth-First Search (BFS)** based
algorithm that only allows traversal through empty cells.

### 2. Dead Board Detection

The game could reach a state with no valid matches. This was handled by
scanning all remaining tiles and reshuffling the board if no valid match
exists.

---

## Repository Link

https://github.com/gtarun8341/2d-tile-match-game.git
