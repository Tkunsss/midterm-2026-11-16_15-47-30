# Midterm Obstacle Course
Video link: https://youtu.be/Csx-FMmqQxI 
<br>A Unity 3D obstacle-course game. Guide the player through the course, avoid hazards, activate checkpoints, and reach the finish.

## What this project does

The project is a 3D platforming game built around a course of floating platforms and hazards. The player runs and jumps through the level while moving obstacles and rolling barrels create timing challenges. Collectible coins provide optional rewards, and checkpoints save a respawn location so a fall does not always send the player back to the beginning. Reach the finish trigger to complete the course and open the victory screen.

The game also includes a start screen, an in-game HUD, camera look and zoom controls, and an **EXIT GAME** option on both the start and victory screens. The victory screen also has a **PLAY AGAIN** option.

## Requirements

- Git
- Unity Hub
- Unity Editor **6000.3.8f1** (Unity 6.3 LTS)

The project uses the Unity Input System, UGUI, and Universal Render Pipeline. Unity Package Manager installs the packages listed in `Packages/manifest.json` when the project opens.

## Get the project from GitHub

Clone the repository:

```bash
git clone https://github.com/Tkunsss/midterm-2026-11-16_15-47-30.git
```

In Unity Hub:

1. Select **Add** (or **Add project from disk**).
2. Select the cloned project folder, the one containing `Assets`, `Packages`, and `ProjectSettings`.
3. If prompted to choose an Editor version, select **6000.3.8f1**.
4. Open the project and wait for Unity to import assets and resolve packages.

## Open and play

1. In the Project window, open `Assets/Scenes/SampleScene.unity`.
2. Press the Unity Editor **Play** button.
3. Select **START GAME** on the start screen, or **EXIT GAME** to close the game.
4. Reach the finish trigger to see the victory screen. Select **PLAY AGAIN** to reload the course, or **EXIT GAME** to close the game.

## Controls

| Input | Action |
| --- | --- |
| W / A / S / D | Move |
| Space | Jump |
| Mouse movement | Look around |
| Mouse wheel | Zoom camera |
| Escape | Show the cursor |
| Left mouse button | Lock the cursor again |

## Project layout

- `Assets/Scenes/` — game scenes
- `Assets/Scripts/` — player movement, camera, hazards, checkpoints, and runtime game UI
- `Assets/` — models, materials, prefabs, and other game assets
- `Packages/manifest.json` — Unity package dependencies
- `ProjectSettings/` — Unity project and editor settings

## Troubleshooting

- **Packages still loading:** Wait for Unity Package Manager to finish resolving dependencies before entering Play mode.
- **Wrong Editor version:** Open the project with Unity **6000.3.8f1** to match `ProjectSettings/ProjectVersion.txt`.
- **Missing project files after cloning:** Make sure Git finished cloning and open the repository root folder, not its `Assets` subfolder.
- **UI or controls not responding:** Check that the Console has no compile errors and that the project is using the Input System configured by the project settings.

