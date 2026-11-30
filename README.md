# RobotCAMSphere One Adventure

A VR evasion and puzzle game built in **Unity 6**, where you control a **robosphere** through challenge rooms and then race to the final gate while being hunted by a growing swarm of enemy AI. Play on **Android with VR headsets and controllers**, or on **Windows PC with a controller (no headset needed)** by running the project in Unity.

## Gameplay Videos

**Android (VR headset + controllers):**

[filename of Android video]

**Windows (PC + controller):**

[filename of Windows video]

> To embed a video so it plays right in the README, edit the file on GitHub and drag and drop the video file into the editor. GitHub will generate a link that turns into a playable video once committed. Videos are also available directly in the repository files.

## Gameplay

Roll the robosphere through the map, solve challenges to open doors, then outrun the enemy and reach the final gate to win.

### Challenges
- **Push the Box:** push a box onto a target spot to open a door.
- **Target Shooting:** hit a target to unlock another door.
- **Evade the Enemy AI:** choose the best path through the map and collect **speed boosters** along the way to stay faster than the enemy.

### Enemy AI
- The enemy uses Unity's **NavMesh** to chase the player.
- **Touching the enemy decreases your health bar.** When the health bar is empty, you die and the game restarts.
- **The enemy multiplies over time**, so the difficulty increases the longer you take.

### Win Condition
Reach the **final gate** to win the game.

## Platforms

| Platform | Input | VR headset | How to play |
|---|---|---|---|
| **Android** | Controllers | Yes, supported | Install the APK |
| **Windows PC** | Controller | No, not required | Clone and run in Unity |

## Play the Game

### Android (VR headset + controllers)
1. Download **`RobotCAMSphereOneAdventureV1.1.apk`** from this repository.
2. Transfer it to your Android device or headset.
3. Enable **Install from unknown sources** if prompted, then install the APK.
4. Launch **RobotCAMSphere One Adventure** and connect your controllers.

> Alternatively, install with ADB:
> ```bash
> adb install RobotCAMSphereOneAdventureV1.1.apk
> ```

### Windows PC (controller, no headset)
There is no `.exe` build, so the game is played by running the project in the Unity Editor:
1. Install **Unity 6** via Unity Hub.
2. Clone the repository:
   ```bash
   git clone https://github.com/[your-username]/[your-repo].git
   ```
3. In Unity Hub choose **Add**, then select the Unity project folder and open it with Unity 6.
4. Open the scene `Robot Animations Demo`.
5. Connect your controller and press **Play**.

> If the enemy doesn't move, select the ground object, open its **NavMesh Surface** component and click **Bake**.

## Controls
| Action | Controller input |
|---|---|
| Move robosphere | [e.g. left thumbstick] |
| Shoot | [e.g. right trigger] |
| Push objects | Roll into them |
| Collect speed boosters | Roll over them |

## Documentation
The full **Application Report** (`application report.docx`) is included alongside the Unity project and covers the design and development of the game.

## Built With
- **Unity 6**
- **AI Navigation package** (NavMesh Surface)
- **[XR package, e.g. XR Interaction Toolkit]**
- C#

## Project Structure
```
├── RobotCAMSphereOneAdventureV1.1.apk   # Android build
├── application report.docx              # Project report
├── [demo videos]                        # Android and Windows gameplay
└── [Unity project folder]/
    └── Assets/
        ├── Scenes/
        ├── Scripts/     # Enemy AI, health, spawning, speed boosters, etc.
        └── Prefabs/
```

## Roadmap
- [ ] Screen flash and camera shake on hit
- [ ] Knockback when touched by the enemy
- [ ] More challenge rooms
- [ ] Sound effects and music
- [ ] Windows standalone build

## Credits
- Robot and enemy assets: [asset pack / creator and link]
- Prototype map: [source]

## Author
**[Your Name]**: [GitHub profile link]

## License
[e.g. MIT]
