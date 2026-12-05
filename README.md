
# Depth Protocol

**A first-person underwater exploration prototype built with Unity and C#.**

Depth Protocol is a personal game development project set in an underwater cave system with mysterious technological ruins. I started it to practice C# programming and learn how to build and connect gameplay systems in Unity.

The current prototype has a working exploration loop, reusable puzzle mechanics, a functional main menu, pause menu, settings system, and a multi-slot save and load system. I'm also developing and testing additional gameplay mechanics in a separate sandbox scene before integrating them into the main level.

## Screenshots

| Memory fragment interaction | Code-locked door |
| --- | --- |
| ![Memory fragment interaction prompt in the cave](Screenshots/memory-fragment.png) | ![Door access code interface](Screenshots/code-door.png) |

| Underwater cave prototype | PuzzleSandbox test scene |
| --- | --- |
| ![Underwater cave environment](Screenshots/underwater-cave.png) | ![Unity editor showing the PuzzleSandbox scene and switches](Screenshots/puzzle-sandbox.png) |

## Playable Prototype

The main gameplay scene currently has a working exploration loop:

1. Explore an underwater cave and find a locked door.
2. Search a side path for a memory fragment.
3. Read the fragment to discover an access code.
4. Return to the door, enter the code, and unlock the path forward.

Players can save their progress and return to the game across multiple sessions.

## Systems I've Built

**Player movement**
- Rigidbody-based floating movement with camera-relative WASD controls
- Vertical movement, smooth acceleration, and sprinting with an FOV change
- Mouse look with pitch limits and camera tilt

**Interaction and UI**
- SphereCast-based detection of nearby interactable objects
- Reusable C# interaction components and context-sensitive prompts
- Interactable object highlighting
- Memory fragment panels, a reactive reticle, and a code-entry interface

**Doors and puzzles**
- Code-locked doors with keypad-style input
- Door unlocking logic separated from door movement
- Reusable puzzle switches and a configurable puzzle manager
- Support for multiple puzzle completion conditions
- Event-driven puzzle completion using UnityEvents

**Main menu and pause menu**
- Main menu with gameplay and settings navigation
- In-game pause and resume functionality
- Shared settings interface accessible from both menus
- Reusable confirmation dialogs
- New Game, Continue, and Load Game functionality
- Save and load interfaces accessible from the pause menu
- Return to main menu and quit functionality
- Gameplay input and cursor management while paused

**Settings system**
- Persistent settings saved between game sessions using PlayerPrefs
- Master, music, and sound effect volume controls
- Adjustable mouse sensitivity and invert Y-axis option
- Resolution and display mode selection
- VSync and frame rate limits
- Graphics quality presets
- Adjustable texture quality, shadows, antialiasing, and render scale
- Runtime Universal Render Pipeline configuration

**Save and load system**
- JSON-based save files stored locally
- Multiple independent save slots
- Persistent player position, rotation, and camera orientation
- Persistent door, memory fragment, puzzle switch, and puzzle manager states
- Reusable persistence architecture using an ISaveable interface
- Automatic unique save IDs for scene objects and prefab instances
- Cross-scene loading and game state restoration
- Continue functionality that loads the most recent valid save
- Reusable save slot and save panel UI components
- Save overwrite, loading, and deletion confirmations
- Separate save files for sandbox testing

## PuzzleSandbox

I use a separate `PuzzleSandbox` scene to build and test new puzzle elements before adding them to the main prototype. The scene includes working switches connected to a puzzle manager.

The puzzle manager currently supports three completion conditions:

- All switches active
- Any switch active
- An exact number of switches active

Keeping experimental mechanics separate makes it easier to test behavior and troubleshoot issues without changing the main gameplay loop.

The sandbox also uses separate save files, allowing me to test gameplay persistence without affecting the main gameplay saves.

## Project Structure

The project is organized into separate script categories based on their responsibilities.

- `Animation_Scripts/` - Door movement and puzzle switch animations
- `Interaction_Scripts/` - Interactable objects, doors, switches, and memory fragments
- `Manager_Scripts/` - Game, puzzle, menu, settings, save, and UI management
- `Player_Scripts/` - Player movement and camera controls
- `Save_Scripts/` - Save data structures and reusable persistence components
- `UI_Scripts/` - Reusable UI components and interfaces

The project currently contains three main scenes:

- `MainMenu.unity` - Main menu, save selection, and settings interface
- `Prototype_01.unity` - Main gameplay prototype
- `PuzzleSandbox.unity` - Puzzle development and testing environment

## Controls

| Input | Action |
| --- | --- |
| W, A, S, D | Movement |
| Mouse | Look around |
| Space | Ascend |
| C | Descend |
| Left Shift | Sprint |
| E | Interact |
| Escape | Pause / menu navigation |

## Tools and Technical Focus

- **Engine:** Unity
- **Language:** C#
- **Rendering:** Universal Render Pipeline (URP)
- **Other tools:** Unity Physics, Unity UI, Unity Audio Mixer, ProBuilder, Unity Asset Store environment assets
- **Version control:** Git and GitHub
- **Skills practiced:** Object-oriented programming, modular gameplay systems, event-driven programming, interfaces, JSON serialization, data persistence, UI development, testing, and debugging

## Development Roadmap

**Implemented**
- [x] Underwater player movement
- [x] First-person camera controls
- [x] Reusable interaction system
- [x] Memory fragment system
- [x] Code-locked doors
- [x] Configurable switch puzzles
- [x] Puzzle testing environment
- [x] Main menu
- [x] Pause menu
- [x] Persistent settings system
- [x] Audio, control, display, and graphics settings
- [x] Reusable confirmation dialogs
- [x] Multi-slot save and load system
- [x] Player and world state persistence
- [x] Cross-scene save loading
- [x] Main menu and pause menu save integration
- [x] Sandbox save isolation

**Planned**
- [ ] Additional puzzle mechanics
- [ ] Integration of switch puzzles into the main gameplay scene
- [ ] Expanded underwater environments
- [ ] Game progression and objectives
- [ ] Automatic checkpoint system
- [ ] Environmental storytelling
- [ ] Underwater ambience and sound effects
- [ ] Lighting and visual improvements
- [ ] Performance optimization
- [ ] Standalone playable demo

## Opening the Project

1. Clone or download this repository.
2. Open the project folder in Unity Hub.
3. Use the Unity Editor version indicated in `ProjectSettings/ProjectVersion.txt`, or a compatible version.
4. Open `Assets/Scenes/MainMenu.unity` and enter Play mode.
5. Select New Game to enter the main gameplay prototype, or Continue or Load Game to resume existing progress.
6. Press Escape during gameplay to access the pause menu and save or load game progress.
7. To explore the puzzle testing environment, open `Assets/Scenes/PuzzleSandbox.unity`.

This is a Unity project rather than a packaged standalone game build.

## Project Status

**Early playable prototype - actively in development.**

The core player movement, interaction, puzzle, menu, settings, and save systems have been implemented. Current development is focused on expanding the gameplay experience, integrating additional puzzle mechanics, and improving the underwater environment.

## Author

**Izaiah Razon**  
Computer Engineering student, University of Hawaiʻi at Mānoa
