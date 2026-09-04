# 🎲 Catan 3D — Unity Game Documentation & Development Guide

A full 3D implementation of the classic strategy board game **Settlers of Catan**, built with **Unity (Universal Render Pipeline - URP)** and **C#**.

---

## 📖 Table of Contents
1. [Game Overview](#-game-overview)
   - [Gameplay Screenshots](#️-gameplay-screenshots)
2. [How to Run the Game](#-how-to-run-the-game)
3. [Camera Controls](#-camera-controls)
4. [Models, Prefabs & Color Coding](#-models-prefabs--color-coding)
   - [Terrain Models & Hex Prefabs](#1-terrain-models--prefabs-hex-tiles)
   - [Player Pieces & Custom 3D Models](#2-player-pieces--custom-3d-models)
   - [Robber Model](#3-robber-model)
   - [Port & Docking Models](#4-port--docking-models)
   - [Interactive Graph Prefabs & UI](#5-interactive-graph-prefabs--ui)
5. [Development Timeline & Feature Breakdown](#-development-timeline--feature-breakdown)
   - [Phase 1: 3D Assets & Terrain Setup](#phase-1-3d-assets--terrain-setup)
   - [Phase 2: Board Generation & Graph Topology](#phase-2-board-generation--graph-topology)
   - [Phase 3: Settlement & Road Placement Rules](#phase-3-settlement--road-placement-rules)
   - [Phase 4: Turn System, Hotseat Multiplayer & Dice Rolling](#phase-4-turn-system-hotseat-multiplayer--dice-rolling)
   - [Phase 5: Resource Management & Dice-Based Production](#phase-5-resource-management--dice-based-production)
   - [Phase 6: Initial Placement Phase (Snake Draft) & Starting Hands](#phase-6-initial-placement-phase-snake-draft--starting-hands)
   - [Phase 7: The Robber & Rolling a 7](#phase-7-the-robber--rolling-a-7)
   - [Phase 8: Cities Upgrade & High-Tier Production](#phase-8-cities-upgrade--high-tier-production)
   - [Phase 9: Victory Points, Longest Road & Win Conditions](#phase-9-victory-points-longest-road--win-conditions)
   - [Phase 10: Player-to-Player Trading System](#phase-10-player-to-player-trading-system)
   - [Phase 11: Development Cards (Knights, Road Building, Year of Plenty, Monopoly, Victory Points)](#phase-11-development-cards)
   - [Phase 12: 3D Orbit Camera System](#phase-12-3d-orbit-camera-system)
   - [Phase 13: Bank & Maritime Port Trading](#phase-13-bank--maritime-port-trading)
   - [Phase 14: Custom 3D Player Models & Color Prefabs](#phase-14-custom-3d-player-models--color-prefabs)
   - [Phase 15: Custom 3D Character Robber Model](#phase-15-custom-3d-character-robber-model)
   - [Phase 16: High-Fidelity 3D Terrain Tile Models](#phase-16-high-fidelity-3d-terrain-tile-models)
   - [Phase 17: 3D Port Piers, Trade Ships & Docking System](#phase-17-3d-port-piers-trade-ships--docking-system)
   - [Phase 18: In-Game Quick Info Panel & Scene Migration](#phase-18-in-game-quick-info-panel--scene-migration)
6. [Basic Rules Summary](#-basic-rules-summary)
7. [Project Structure](#-project-structure)

---

## 🌟 Game Overview
In this Catan adaptation, 4 players compete on a modular hexagonal island to gather resources (**Wood, Brick, Sheep, Wheat, Ore**), build settlements, upgrade them to cities, construct roads, trade with other players and the bank, play tactical development cards, and race to achieve victory points.

---

## 🖼️ Gameplay Screenshots
A walkthrough of a full game session, from launch to victory.

| | |
| :---: | :---: |
| **Starting Screen**<br>Main menu shown on game launch.<br>![Starting Screen](Screenshots/01_starting_screen.png) | **Initial Board Setup**<br>Freshly generated hex board during the Snake Draft placement phase.<br>![Initial Board Setup](Screenshots/02_initial_board_setup.png) |
| **First Dice Roll**<br>The dice manager producing the game's opening roll.<br>![First Dice Roll](Screenshots/03_first_dice_roll.png) | **Info Screen**<br>Collapsible in-game reference panel with rules and building costs.<br>![Info Screen](Screenshots/04_info_screen.png) |
| **Rolling a 7 — Moving the Robber**<br>A 7 was rolled, sending the active player into `MoveRobber` state.<br>![Rolling a 7 - Move the Robber](Screenshots/05_last_roll_7_move_bandit.png) | **Development Card Purchased**<br>A player buying a card from the development card deck.<br>![Development Card Bought](Screenshots/06_bought_dev_card.png) |
| **Requesting a Player Trade**<br>Trade Panel used to propose a resource offer to another player.<br>![Request Player Trading](Screenshots/07_request_player_trading.png) | **Accepting a Trade Offer**<br>The receiving player reviewing and accepting the trade offer.<br>![Accept Offer](Screenshots/08_accept_offer.png) |
| **Invalid Road Placement**<br>Attempting to build a road on an illegal edge — highlighted red.<br>![Invalid Building Road](Screenshots/09_invalid_building_road.png) | **Valid Road Placement**<br>A legal road edge highlighted green and ready to build.<br>![Valid Building Road](Screenshots/10_valid_building_road.png) |
| **Invalid Settlement Placement**<br>Settlement blocked by the distance rule — highlighted red.<br>![Invalid Building Settlement](Screenshots/11_invalid_building_settlement.png) | **Longest Road & Settlement Built**<br>A player extending their road network and claiming the Longest Road bonus.<br>![Build Longest Road and Settlement](Screenshots/12_build_longest_road_and_settlement.png) |
| **City Successfully Built**<br>A settlement upgraded to a city, doubling its resource yield.<br>![Valid City Built](Screenshots/13_valid_city_built.png) | **Beneficial 3:1 Port Trade**<br>Using a generic port to trade 3 identical resources for 1 of choice.<br>![Beneficial Trade - Dock Owner 3:1](Screenshots/14_beneficial_trade_dock_owner_3_1.png) |
| **Beneficial 2:1 Port Trade**<br>Using a specific resource port for a favorable 2:1 bank exchange.<br>![Beneficial Trade - Resource 2:1](Screenshots/15_beneficial_trade_resource_2_1.png) | **Victory Screen**<br>The `WinnerPanel` displaying the winning player once the VP threshold is reached.<br>![Victory Screen](Screenshots/16_victory_screen.png) |

---

## 🚀 How to Run the Game

1. **Prerequisites**: Unity Editor 6 / 2022+ with Universal Render Pipeline (URP) support.
2. **Open Project**: Open the project folder in Unity Hub.
3. **Open Main Scene**: In the Project window, navigate to `Assets/Scenes/Scene.unity` and double-click to load it.
4. **Play**: Click the **Play** button (`▶`) at the top of the Unity Editor.
5. **Game Flow**:
   - The game starts automatically in the **Initial Placement Phase (Snake Draft)**.
   - Players take turns placing their initial 2 Settlements and 2 Roads.
   - Once setup concludes, normal turn cycles begin (Roll Dice ➔ Trade ➔ Build / Buy Cards ➔ End Turn).

---

## 🎥 Camera Controls
The scene includes an interactive camera controller (`CameraController.cs`):

| Action | Control |
| :--- | :--- |
| **Pan Camera** | Hold **Middle Mouse Button** and drag |
| **Orbit / Rotate** | Hold **Right Mouse Button** and drag (horizontal orbit & vertical tilt 25°–89°) |
| **Zoom In / Out** | Scroll **Mouse Wheel** (clamped between 5 and 20 units) |
| **Reset View** | **Double Right-Click** |

---

## 🎨 Models, Prefabs & Color Coding

### 1. Terrain Models & Prefabs (Hex Tiles)
The board features custom 3D low-poly terrain meshes (`mountain_tile`) mapped to resource types:

| 3D Model Asset | Tile Prefab | Terrain Type | Produced Resource | Tile Visual / Features |
| :--- | :--- | :--- | :--- | :--- |
| `Catan_Forest_1m.obj` | `forest.prefab` | **Forest** | 🌲 **Wood** (Lumber) | Dense green pine/deciduous trees |
| `hills.obj` | `hills.prefab` | **Hills** | 🧱 **Brick** (Clay) | Terraced reddish-brown clay quarry hills |
| `pasture.obj` | `pasture.prefab` | **Pasture** | 🐑 **Sheep** (Wool) | Lush green grassland & rolling meadows |
| `field.obj` | `field.prefab` | **Fields** | 🌾 **Wheat** (Grain) | Golden plowed wheat fields |
| `Catan_Mountain_1m.obj` | `mountain.prefab` | **Mountains** | 🪨 **Ore** (Stone) | Elevated stony mountain peaks |
| `desert.obj` | `desert.prefab` | **Desert** | 🚫 *None* | Barren sandy dunes / Robber starting post |

### 2. Player Pieces & Custom 3D Models
The game supports 4 hotseat players (`PlayerColor.cs`) with custom-modeled 3D structures and color-specific prefabs:

- **Player Colors**:
  - **Player 1**: Red (`Color.red` / `crvena`)
  - **Player 2**: Blue (`Color.blue` / `plava`)
  - **Player 3**: White (`Color.white` / `bijela`)
  - **Player 4**: Orange (`new Color(1f, 0.5f, 0f)` / `narancasta`)

- **Custom 3D Structure Models (`Assets/Prefabs/blender_models/`)**:
  - **Settlements (`selo.fbx`)**: Detailed village cottage models placed on hex vertices (Value: 1 VP, produces 1 resource).
    - Prefabs: `selo_crvena.prefab`, `selo_plava.prefab`, `selo_bijela.prefab`, `selo_narancasta.prefab`.
  - **Cities (`grad.fbx`)**: Fortified stronghold castle models replacing settlements (Value: 2 VP, produces 2 resources).
    - Prefabs: `grad_crvena.prefab`, `grad_plava.prefab`, `grad_bijela.prefab`, `grad_narancasta.prefab`.
  - **Roads (`most.fbx`)**: Segmented wooden bridge/road structures placed along hex edges.
    - Prefabs: `most_crvena.prefab`, `most_plava.prefab`, `most_bijela.prefab`, `most_narancasta.prefab`.

### 3. Robber Model
- **`Robber_brook.prefab` (`brook.fbx`)**: Stylized 3D character pawn with custom textures and materials (`body_brook`, `face_brook`, `wear_brook`, `pl_brook_cake01_diff`). Placed on hex tiles to block resources and steal from players.

### 4. Port & Docking Models
- **`Port.prefab` (`ship_7.fbx`)**: 3D trading vessel moored offshore with TextMeshPro 3D floating rate banners.
- **`pier.prefab` (`pier.fbx`)**: 3D wooden docking planks connecting coastal vertex pairs directly to the trading ship.

### 5. Interactive Graph Prefabs & UI
- **`Vertex.prefab`**: Interactive corner node with hover highlighting (Green/Red) and click detection for settlement/city construction.
- **`Edge.prefab`**: Interactive edge collider with hover highlighting (Green/Red) and click detection for road construction.
- **`InfoPanel`**: In-game collapsible quick-reference overlay providing gameplay rules and cost summaries.

---

## 🛠 Development Timeline & Feature Breakdown
*(Ordered according to the official Unity Version Control / Plastic SCM commit history)*

```mermaid
timeline
    title Catan Implementation Timeline
    Phase 1 : 3D Terrain FBX Models & Prefabs
    Phase 2 : Board Graph Topology (Vertices & Edges)
    Phase 3 : Settlement & Road Placement Rules
    Phase 4 : Turn Loop, Hotseat Players & Dice Manager
    Phase 5 : Resource Assignment & Production Engine
    Phase 6 : Snake Draft Setup & Building Costs
    Phase 7 : Robber Activation & Roll 7 Mechanics
    Phase 8 : City Upgrades
    Phase 9 : Victory Points & Longest Road Algorithm
    Phase 10 : Player-to-Player Trading
    Phase 11 : Development Cards (Full Deck & Effects)
    Phase 12 : 3D Orbit & Pan Camera System
    Phase 13 : Maritime Port & Bank Trading
    Phase 14 : Custom 3D Player Models & Color Prefabs
    Phase 15 : Custom 3D Character Robber Model
    Phase 16 : High-Fidelity 3D Terrain Tile Models
    Phase 17 : 3D Port Piers, Trade Ships & Docking System
    Phase 18 : Quick Info Panel UI & Scene Migration
```

---

### Phase 1: 3D Assets & Terrain Setup
- Imported 3D terrain models and created initial hexagonal board templates.
- Created prefabricated hex tiles with integrated TextMeshPro number tokens and 3D colliders.
- Added ocean plane backdrop to establish island setting.

---

### Phase 2: Board Generation & Graph Topology
- **Axial Hex Grid Generation (`HexBoard.cs`)**:
  - Arranges 19 hex tiles in a radius-2 hexagonal layout using axial coordinate mapping:
    $$\text{World } X = \text{width} \cdot (q + 0.5 \cdot r)$$
    $$\text{World } Z = \text{height} \cdot 0.75 \cdot r$$
  - Fixed tile composition shuffled at start: 4 Forests, 4 Pastures, 4 Fields, 3 Hills, 3 Mountains, 1 Desert.
  - Number tokens shuffled and placed on all non-desert tiles: `[2, 3, 3, 4, 4, 5, 5, 6, 6, 8, 8, 9, 9, 10, 10, 11, 11, 12]`.
- **Topological Graph Network (`BoardGraph.cs`)**:
  - Evaluates the 6 corners of each hex tile.
  - Uses rounded coordinate hashes (`Vector3Int` with millimeter precision) to merge overlapping corners into **54 unique `HexVertex` instances** and **72 unique `HexEdge` instances**.
  - Cross-references adjacent tiles, neighbouring vertices, and connected edges.

---

### Phase 3: Settlement & Road Placement Rules
- **Interactive Hover & Click System**:
  - `HexVertex.cs` and `HexEdge.cs` handle mouse hover and selection.
  - Highlights **Green** if valid, **Red** if invalid, and flashes red on illegal action attempts.
- **Distance Rule Enforcement**:
  - A settlement can only be built if **none** of its directly adjacent neighbor vertices contain a settlement or city.
- **Connectivity Check**:
  - During normal turns, settlements and roads must connect to the player's existing road network.

---

### Phase 4: Turn System, Hotseat Multiplayer & Dice Rolling
- **Player State & Turn Management (`GameManager.cs`)**:
  - Manages 4 local players (`Player 1` to `Player 4`).
  - Implements a state machine (`TurnState`): `InitialSettlement` ➔ `InitialRoad` ➔ `WaitingForRoll` ➔ `Building` ➔ `Trading` ➔ `MoveRobber` ➔ `ChoosingVictim` ➔ `RoadBuilding`.
- **Dice System (`DiceManager.cs`)**:
  - Rolls two 6-sided dice ($1\text{--}6 + 1\text{--}6 = 2\text{--}12$).
  - Enforces 1 roll per turn before entering the trading and building phases.

---

### Phase 5: Resource Management & Dice-Based Production
- **Production Engine (`ResourceManager.cs`)**:
  - When a number ($2\text{--}6, 8\text{--}12$) is rolled, the system scans all tiles matching that number.
  - If a tile is **not blocked by the Robber**, all settlements on adjacent vertices receive **1 resource**, and cities receive **2 resources** of that tile's type.

---

### Phase 6: Initial Placement Phase (Snake Draft) & Starting Hands
- **Snake Draft Order**:
  1. **Round 1 (Forward)**: Player 1 ➔ Player 2 ➔ Player 3 ➔ Player 4 (1 Settlement + 1 connected Road).
  2. **Round 2 (Reverse)**: Player 4 ➔ Player 3 ➔ Player 2 ➔ Player 1 (1 Settlement + 1 connected Road).
- **Starting Resources**:
  - Immediately upon placing their **second settlement** in Round 2, the player receives 1 starting resource card for every adjacent non-desert hex tile (`GiveStartingResources`).
- **Standard Building Costs**:
  | Item | Wood | Brick | Sheep | Wheat | Ore |
  | :--- | :---: | :---: | :---: | :---: | :---: |
  | **Road** | 1 | 1 | - | - | - |
  | **Settlement** | 1 | 1 | 1 | 1 | - |
  | **City Upgrade** | - | - | - | 2 | 3 |
  | **Development Card** | - | - | 1 | 1 | 1 |

---

### Phase 7: The Robber & Rolling a 7
- **Robber Initialization**: Starts on the Desert tile.
- **Roll 7 Trigger**:
  - No resources are produced on a 7.
  - Triggers `TurnState.MoveRobber`.
- **Relocating the Robber**:
  - The current player clicks any hex tile to place the robber.
  - The tile is marked `hasRobber = true`, disabling all future resource payouts from that tile until moved.
- **Victim Selection & Theft**:
  - The system identifies all opponents with resources who own settlements/cities adjacent to the robber's new tile.
  - If 0 victims: Proceeds to Building phase.
  - If 1 victim: Automatically steals 1 random resource from them.
  - If multiple victims: Opens `VictimSelectionPanel` for the player to select their target.

---

### Phase 8: Cities Upgrade & High-Tier Production
- **City Upgrade Mechanic (`Settlement.UpgradeToCity()`)**:
  - Players click their existing settlement during `TurnState.Building`.
  - Costs **3 Ore + 2 Wheat**.
  - Replaces the settlement model with the corresponding player's city prefab (`grad_*`).
  - Increases its victory point value from 1 to **2 VP**.
  - Upgrades harvest yield from 1 to **2 resources per roll**.

---

### Phase 9: Victory Points, Longest Road & Win Conditions
- **Victory Points Composition**:
  $$\text{Total VP} = \text{Settlements (1 each)} + \text{Cities (2 each)} + \text{Longest Road (2)} + \text{Largest Army (2)} + \text{VP Dev Cards (1 each)}$$
- **Longest Road Algorithm (`LongestRoadManager.cs`)**:
  - Uses recursive Depth-First Search (DFS) graph traversal across player road networks.
  - Minimum 5 continuous road segments required to qualify.
  - Opponent settlements on intervening vertices break road continuity.
  - Awards **2 Victory Points** to the holder; dynamically transfers if an opponent establishes a strictly longer road.
- **Win Condition & Replay**:
  - `CheckForWinner()` verifies if any player has achieved the victory threshold (currently set to 3 VP for testing / expandable to standard 10 VP).
  - Triggers `WinnerPanel` and provides a `Replay` button to reset and regenerate the board.

---

### Phase 10: Player-to-Player Trading System
- **Trading Workflow (`TradePanelUI.cs`, `TradeOfferPanelUI.cs`)**:
  1. Active player opens the Trade Panel.
  2. Selects resources to **Give** and resources to **Receive** (using increment/decrement buttons).
  3. Posts the `TradeOffer`.
  4. Other players view the offer modal with **Accept** and **Decline** options.
  5. The game validates inventory on both sides and executes an atomic transfer.

---

### Phase 11: Development Cards
A randomized 25-card deck (`DevelopmentCardDeck.cs`):

| Card Type | Deck Count | Functionality |
| :--- | :---: | :--- |
| **Knight** | 14 | Moves the Robber, triggers stealing, and increments `KnightsPlayed`. The first player to 3 Knights earns **Largest Army** (2 VP). |
| **Victory Point** | 5 | Immediately awards **+1 permanent Victory Point**. |
| **Road Building** | 2 | Activates `TurnState.RoadBuilding`, allowing the player to place **2 free roads** without resource costs. |
| **Year of Plenty** | 2 | Opens `YearOfPlentyPanelUI` to pick **any 2 free resources** from the bank. |
| **Monopoly** | 2 | Opens `MonopolyPanelUI` to name 1 resource type; **all other players must surrender all cards** of that resource to you. |

*Rule Constraint: Players may only play 1 development card per turn, and cannot play cards purchased on the same turn.*

---

### Phase 12: 3D Orbit & Pan Camera System
- Smooth mouse-driven camera controls with bounds clamping:
  - Middle-click drag: Panning across the board ($X, Z \in [-12, 12]$).
  - Right-click drag: Orbiting azimuth and elevation ($25^\circ\text{--}89^\circ$).
  - Scroll wheel: Zoom distance ($5\text{--}20$ units).
  - Double right-click: Instant smooth reset to default overview.

---

### Phase 13: Bank & Maritime Port Trading
- **Port System (`BoardGraph.AssignPorts()`)**:
  - 9 fixed coastal ports assigned to pairs of coastal vertices:
    - **4 Generic 3:1 Ports**: Trade any 3 identical resources for 1 of choice.
    - **5 Specific 2:1 Ports**: Trade 2 Wood, 2 Brick, 2 Sheep, 2 Wheat, or 2 Ore for 1 of choice.
- **Port Access**:
  - Building a settlement on a port vertex unlocks that port's trade rate for the player.
- **Bank Trade Interface (`BankTradePanelUI.cs`)**:
  - Dynamically calculates the player's best available trade rate:
    - **2:1** if holding the matching specific port.
    - **3:1** if holding a generic 3:1 port.
    - **4:1** default bank exchange rate.

---

### Phase 14: Custom 3D Player Models & Color Prefabs
- Replaced basic primitives with tailored low-poly 3D models created in Blender:
  - **Settlement (`selo.fbx`)**: Unique house/village structure.
  - **City (`grad.fbx`)**: High-tier multi-tower fortress.
  - **Road (`most.fbx`)**: Structured stone/wood bridge segment.
- Built four distinct colored prefabs per piece type (`_crvena`, `_plava`, `_bijela`, `_narancasta` in `Assets/Prefabs/blender_prefabs/`):
  - `Settlements/selo_*.prefab`
  - `Cities/grad_*.prefab`
  - `Roads/most_*.prefab`
- Updated `HexVertex.cs`, `HexEdge.cs`, and `Settlement.cs` with direct serialized prefab mappings for each player color.

---

### Phase 15: Custom 3D Character Robber Model
- Integrated a full 3D character pawn model (`Robber_brook.prefab` from `brook.fbx`).
- Configured multi-submesh textures and materials (`body_brook`, `face_brook`, `hair_brook`, `met_brook`, `parts_brook`, `wear_brook`).
- Adjusted scale, orientation, and vertical offset on hex tiles during board placement and robber relocation.

---

### Phase 16: High-Fidelity 3D Terrain Tile Models
- Upgraded the terrain tiles with dedicated 3D modeled hex meshes (`Assets/Prefabs/blender_models/mountain_tile/`):
  - `Catan_Forest_1m.obj` ➔ `forest.prefab`
  - `hills.obj` ➔ `hills.prefab`
  - `pasture.obj` ➔ `pasture.prefab`
  - `field.obj` ➔ `field.prefab`
  - `Catan_Mountain_1m.obj` ➔ `mountain.prefab`
  - `desert.obj` ➔ `desert.prefab`
- Integrated tile colliders, number token mounts, and resource bindings in `HexBoard.cs`.

---

### Phase 17: 3D Port Piers, Trade Ships & Docking System
- Replaced flat port markers with a dynamic 3D maritime port system (`PortView.cs`):
  - **Trade Ships (`Port.prefab` / `ship_7.fbx`)**: Moored in deep water facing away from the island center, displaying floating 3D TextMeshPro banners for port rates (`3:1`, `2:1 🌲`, `2:1 🧱`, etc.).
  - **Docking Piers (`pier.prefab` / `pier.fbx`)**: Dynamically instantiated wooden plank bridges bridging each of the two coastal vertices directly to the offshore vessel.
  - Configured orientation math (`Quaternion.LookRotation`) for plank alignment and ship docking vectors.

---

### Phase 18: In-Game Quick Info Panel & Scene Migration
- **Quick Info Panel (`InfoPanel.cs`)**:
  - Added a collapsible in-game reference modal allowing players to quickly consult turn phases, building recipes, and trading rules without leaving the match.
- **Scene Migration & Cleanup**:
  - Promoted and configured the unified main scene at `Assets/Scenes/Scene.unity`.
  - Updated build settings (`EditorBuildSettings.asset`) and removed legacy placeholder assets.

---

## 📜 Basic Rules Summary

```
+---------------------------------------------------------------+
|                      TURN CYCLE SUMMARY                       |
+---------------------------------------------------------------+
| 1. ROLL DICE                                                  |
|    - Rolled 2-12 (except 7): All matching tiles produce.      |
|    - Rolled 7: Move Robber, block tile, steal 1 card.         |
|                                                               |
| 2. TRADE PHASE                                                |
|    - Trade with players (propose offers, negotiate).          |
|    - Trade with Bank (4:1 default, 3:1 generic, 2:1 specific).|
|                                                               |
| 3. BUILD / BUY PHASE                                          |
|    - Road (1 Wood, 1 Brick)                                   |
|    - Settlement (1 Wood, 1 Brick, 1 Sheep, 1 Wheat)           |
|    - City Upgrade (3 Ore, 2 Wheat)                            |
|    - Development Card (1 Sheep, 1 Wheat, 1 Ore)               |
|                                                               |
| 4. END TURN                                                   |
|    - Passes turn clockwise to the next player.                |
+---------------------------------------------------------------+
```

---

## 📂 Project Structure

```
Assets/
├── Prefabs/
│   ├── blender_models/         # 3D FBX/OBJ source assets & textures
│   │   ├── mountain_tile/      # Forest, Hills, Pasture, Field, Mountain, Desert
│   │   ├── Port_plank/         # Pier wooden dock model & textures
│   │   ├── Port_ship/          # Trade ship model & textures
│   │   ├── Robber_brook/       # Robber character model & textures
│   │   ├── grad.fbx            # City structure mesh
│   │   ├── most.fbx            # Road/Bridge structure mesh
│   │   └── selo.fbx            # Settlement structure mesh
│   ├── blender_prefabs/        # Configured gameplay prefabs
│   │   ├── Cities/             # Color-coded City prefabs (Red, Blue, White, Orange)
│   │   ├── Roads/              # Color-coded Road prefabs (Red, Blue, White, Orange)
│   │   ├── Settlements/        # Color-coded Settlement prefabs (Red, Blue, White, Orange)
│   │   ├── Tile_prefabs/       # 3D Hex Tile prefabs with colliders and TMP tokens
│   │   ├── Materials_Colors/   # Player color materials
│   │   ├── pier.prefab         # Coastal docking pier plank
│   │   ├── Port.prefab         # Coastal trade ship with PortView
│   │   └── Robber_brook.prefab # 3D character Robber prefab
│   ├── DevelopmentCardButton.prefab
│   ├── Edge.prefab             # Interactive road placement edge
│   ├── PlayerOffer.prefab      # Trade offer row UI prefab
│   ├── TradePlayerButton.prefab
│   ├── Vertex.prefab           # Interactive settlement placement vertex
│   └── VictimButton.prefab     # Robber victim selection UI button
├── Scenes/
│   └── Scene.unity             # Main playable Catan game scene
└── Scripts/
    ├── Board/                  # Board generation, graph topology, camera, game manager, UI
    │   ├── BankTradePanelUI.cs
    │   ├── BoardGraph.cs
    │   ├── CameraController.cs
    │   ├── DevelopmentCardDeck.cs
    │   ├── DevelopmentCardUI.cs
    │   ├── DiceManager.cs
    │   ├── GameManager.cs
    │   ├── GameUI.cs
    │   ├── HexBoard.cs
    │   ├── HexEdge.cs
    │   ├── HexTile.cs
    │   ├── HexVertex.cs
    │   ├── InfoPanel.cs
    │   ├── LongestRoadManager.cs
    │   ├── MonopolyPanelUI.cs
    │   ├── Player.cs
    │   ├── PlayerOfferUI.cs
    │   ├── PortView.cs
    │   ├── ResourceManager.cs
    │   ├── Road.cs
    │   ├── Settlement.cs
    │   ├── TerrainExtensions.cs
    │   ├── TradeOffer.cs
    │   ├── TradeOfferPanelUI.cs
    │   ├── TradePanelUI.cs
    │   ├── TradingUI.cs
    │   └── YearOfPlentyPanelUI.cs
    └── Data/                   # Enums & data models (ResourceType, PlayerColor, PortType, TurnState, etc.)
```
