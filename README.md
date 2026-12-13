# Last Outpost

**A third-person zombie survival and defense game built with Unity and C#.**

![Unity 6](https://img.shields.io/badge/Unity-6-222222?logo=unity&logoColor=white)
![C%23](https://img.shields.io/badge/C%23-Programming-512BD4)
![URP](https://img.shields.io/badge/Rendering-URP-0078D4)
![Platform](https://img.shields.io/badge/Platform-Windows-0078D4)
![License](https://img.shields.io/badge/License-MIT-green)

<p align="center">
  <img src="docs/demo/gameplay.gif" alt="Last Outpost gameplay — zombie combat, aiming and live HUD" width="720">
</p>

## Overview

Last Outpost is a 3D action game set in a zombie-infested underground metro. The player must survive increasingly challenging enemy waves, manage ammunition, earn resources, unlock weapons and defeat the final boss.

Developed as a final game development course project, Last Outpost focuses on both gameplay and software design: reusable combat systems, enemy AI, event-driven interfaces and coordinated game-state management.

## How to Play

- **Survive:** eliminate enemies to complete each wave and earn resources.
- **Upgrade:** use the shop to unlock weapons and improve your combat options.
- **Defend:** protect the designated zone and keep your character alive.
- **Win:** complete the final wave by defeating the boss.

The game ends in defeat if the player dies or an enemy triggers the protected goal zone.

### Controls

| Input | Action |
| --- | --- |
| `↑` / `↓` | Move forward / backward |
| Mouse movement (horizontal) | Turn the character and camera |
| Left mouse button | Fire the equipped weapon or throw a grenade |
| Hold right mouse button | Aim / zoom |
| Mouse wheel | Adjust weapon aim |
| `R` | Reload the equipped firearm |
| `1` / `2` / `3` | Switch between weapon slots |
| `Space` | Pause / resume the game; access the shop from the pause menu |
| `Esc` | Toggle cursor access to HUD elements without pausing |
| Mouse hover | Reveal additional HUD information when the cursor is unlocked |

## Gameplay Features

### Cinematic Introduction

A scripted opening sequence combines character navigation, camera transitions, audio and screen fades to establish the atmosphere before handing control to the player.

<p align="center">
  <img src="docs/demo/cinematic-intro.gif" alt="Cinematic introduction in the metro" width="720">
</p>

### Combat & Weapons

Pistol, rifle and grenade share a common weapon abstraction, allowing weapon switching, ammunition tracking and HUD updates to work through the same interface. Firearms use raycast-based shooting, with laser guidance and a dedicated aiming mode. The grenade uses Rigidbody physics and area-of-effect damage.

| Weapon switching & firearm combat | Grenade throwing & explosion |
| :---: | :---: |
| <img src="docs/demo/weapon-system.gif" alt="Weapon switching and rifle combat" width="400"> | <img src="docs/demo/grenade.gif" alt="Grenade throw and explosion" width="400"> |

### Shop & Economy

Enemy eliminations reward the player with resources. The shop displays weapon specifications, purchase prices and ownership status, while the economy system checks whether a purchase is affordable.

<p align="center">
  <img src="docs/demo/shop.gif" alt="Weapon selection and purchase in the shop" width="720">
</p>

### Enemy AI, Waves & Boss Fight

The wave system progressively increases the enemy count in regular waves and supports a dedicated final boss encounter. Enemies use Unity NavMesh navigation, attack animations and hit reactions.

- **Standard zombie:** pursues and attacks the player.
- **Deviant zombie:** enters a rage state with increased movement speed and damage at close range.
- **Boss:** introduces a darkness ability and a dedicated cinematic and audio sequence.

<p align="center">
  <img src="docs/demo/boss-fight.gif" alt="Final boss encounter" width="720">
</p>

### Victory & Defeat

The result interface reacts to game-state events, displays the appropriate outcome and plays dedicated audio. The player can restart or quit from the result screen.

| Victory | Defeat |
| :---: | :---: |
| <img src="docs/demo/victory.gif" alt="Victory screen" width="400"> | <img src="docs/demo/defeat.png" alt="Defeat screen" width="400"> |

## Technical Architecture

The project uses component-based Unity development alongside object-oriented C# design. Gameplay systems communicate through dedicated methods and events rather than making UI components responsible for game rules.

### Game Lifecycle

`GameManager` coordinates the game state. `IntroManager` hands control to gameplay, `WaveManager` reports progression, and `GameResultUI` responds to the final outcome.

```mermaid
flowchart TD
    Intro[Intro] -->|Intro completed| Playing[Playing]
    Playing -->|All waves cleared| Victory[Victory]
    Playing -->|Player dies or goal breached| Defeat[Defeat]
```

### Weapon Model

The common `Gun` abstraction allows `WeaponManager` and the HUD to work with different weapon types without duplicating their selection or display logic.

```mermaid
classDiagram
    direction TB
    Gun <|-- PistolGun
    Gun <|-- RifleGun
    Gun <|-- GrenadeGun
    GrenadeGun --> GrenadeProjectile : launches
```

Firearms and grenade explosions use the `IDamageable` contract, implemented by `Health`. C# events connect the game, weapon, health and resource systems to their respective UI components.

### System Responsibilities

| System | Main components | Responsibility |
| --- | --- | --- |
| Game flow | `GameManager`, `IntroManager`, `WaveManager` | Introduction, wave orchestration, progression and game outcomes |
| Player & camera | `PlayerController`, `FpsCamera`, `WeaponAimController` | Rigidbody movement, camera transitions and aiming |
| Combat | `Gun`, `WeaponManager`, `PlayerCombatController`, `GrenadeProjectile` | Weapon selection, ammunition, shooting and projectile behavior |
| Enemies | `ZombieEnemyBase`, `ZombieType1`, `ZombieType2`, `ZombieType3Boss` | Navigation, attacks and specialized enemy behavior |
| Health & damage | `Health`, `IDamageable`, `EnemyDeathReporter` | Damage handling, death events and enemy defeat reporting |
| Economy | `ResourceManager`, `ShopMenuManager` | Resource balance, purchases and weapon unlocking |
| UI | `HudManager`, `HealthHud`, `KillsHud`, `ResourcesHud`, `ObjectiveProgressBar`, `GameResultUI` | Event-driven feedback and game results |
| Effects & utilities | `AudioManager`, `VfxObjectPool`, `PooledVfx`, `ValidatorReferences` | Audio, reusable visual effects and Inspector reference validation |

### Design & Implementation Highlights

- **Inheritance and polymorphism:** the `Gun` and `ZombieEnemyBase` abstractions share common behavior while allowing specialized implementations.
- **Interface-based damage:** `IDamageable` provides a common contract for firearm hits and grenade explosions.
- **Event-driven UI:** C# events notify HUD and result components of changes to health, weapons, resources and progression.
- **Object pooling:** reusable VFX instances reduce repeated instantiation for combat effects.
- **Coroutines and game states:** timed cinematic sequences, weapon switching, grenade explosions and wave transitions are coordinated through Unity coroutines and explicit game states.
- **Runtime reference injection:** spawned enemies receive their gameplay references from `WaveManager`.
- **Configurable gameplay:** serialized fields, NaughtyAttributes and reference validation support iteration through the Unity Inspector.

## Technology Stack

| Technology | Usage |
| --- | --- |
| Unity 6 (`6000.0.25f1`) | Game engine |
| C# | Gameplay and application logic |
| Universal Render Pipeline (`17.0.3`) | Rendering, lighting and post-processing |
| Cinemachine (`3.1.6`) | Third-person camera and aiming transitions |
| AI Navigation (`2.0.4`) | Enemy pathfinding and character navigation |
| Unity Physics | Rigidbody movement, raycasts and area-of-effect detection |
| Unity UI / TextMesh Pro | HUD, menus and result screens |
| Unity Animator | Character and weapon animations |
| LeanTween | Smooth camera transitions |
| NaughtyAttributes | Inspector organization |
| Git / Git LFS | Version control and large FBX assets |

## Getting Started

### Prerequisites

- Unity Hub and Unity Editor **6000.0.25f1**
- Git and Git LFS
- Windows Build Support if you want to create a Windows executable

### Run Locally

Clone the repository and download the large assets tracked by Git LFS:

```bash
git lfs install
git clone https://github.com/Balde01/LastOutpost.git
cd LastOutpost
git lfs pull
```

1. Open Unity Hub and add the project located in `unity/LastOutpost/`.
2. Open it with the Unity version specified above and let the editor import assets and resolve dependencies.
3. Open `Assets/_Project/Scenes/Main.unity`.
4. Enter Play mode.

To create a standalone Windows build, open **File > Build Profiles**, select Windows, ensure the `Main` scene is included and choose **Build**.

## Project Structure

```text
LastOutpost/
├── docs/
│   ├── analysis/            # Requirements and intro flow
│   ├── demo/                # Gameplay demonstrations
│   ├── uml/                 # PlantUML source files
│   └── uml-visual/          # Rendered diagrams
├── unity/LastOutpost/
│   ├── Assets/
│   │   ├── _ExternalAssets/ # Third-party assets and tools
│   │   └── _Project/        # Game-specific assets and code
│   │       ├── Animations/
│   │       ├── Audio/
│   │       ├── Prefabs/
│   │       ├── Scenes/
│   │       ├── Scripts/
│   │       │   ├── Enemies/
│   │       │   ├── Environment/
│   │       │   ├── Managers/
│   │       │   ├── Player/
│   │       │   └── UI/
│   │       └── UI/
│   ├── Packages/
│   └── ProjectSettings/
├── LICENSE
└── README.md
```

## Design Documentation

The repository also includes the original analysis and UML design artifacts. These document the initial design and may differ from the current implementation.

| Document | Source | Diagram |
| --- | --- | --- |
| Requirements analysis | [Markdown](docs/analysis/requirements.md) | — |
| Cinematic intro flow | [Markdown](docs/analysis/intro-flow.md) | — |
| Class diagram | [PlantUML](docs/uml/class-diagram.puml) | [View diagram](docs/uml-visual/class-diagram-visual.png) |
| Game state diagram | [PlantUML](docs/uml/state-gameflow.puml) | [View diagram](docs/uml-visual/state-gameflow-visual.png) |
| Intro sequence diagram | [PlantUML](docs/analysis/sequence-intro.puml) | [View diagram](docs/uml-visual/sequence-intro.puml.png) |

## Project Status

The current project contains one gameplay scene with the core combat, wave, shop, boss and result systems. Planned improvements include an in-game controls tutorial and multi-level scene management.

## Author & Credits

Developed by **[Abdourahamane Baldé](https://github.com/Balde01)** as a game development course project in Techniques de l'informatique at Collège O'Sullivan de Québec.

The game incorporates third-party models, animations, audio, visual effects and development tools. These assets remain subject to their respective authors' terms and licenses.

## License

See the repository's [MIT License](LICENSE). Third-party assets and tools are subject to their own licenses.
