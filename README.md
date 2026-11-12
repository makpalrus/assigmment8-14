# Skybound

<<<<<<< Updated upstream
Skybound is a single-player 2D mobile platformer made with Unity. Jump between platforms, collect coins, avoid enemies and reach the finish flag.
=======
Skybound is a single-player 2D platformer made in Unity for a mobile game development course. Jump between platforms, collect coins, avoid enemies and reach the finish flag.
>>>>>>> Stashed changes

## Levels

| Level | Goal |
| --- | --- |
<<<<<<< Updated upstream
| Level 1 | Learn the controls and collect 6 coins. |
| Level 2 | Collect 10 coins and avoid the Patroller, Shooter and Charger. |
| Level 3 | Collect 10 coins and defeat the boss. |

Collect every coin to open the finish flag. On level three, the boss must also be defeated.

Finishing a level unlocks the next one. Unlocked levels are saved and can be selected from the menu.
=======
| Level 1 | Learn the controls, use platforms and collect 6 coins. |
| Level 2 | Collect 10 coins and avoid the Patroller, Shooter and Charger. |
| Level 3 | Collect 10 coins and defeat the five-HP boss. |

Collect every coin to open the finish flag. On level three, the boss must also be defeated. Finishing a level unlocks the next one. The level selection screen shows saved progress.
>>>>>>> Stashed changes

## Controls

| Action | Phone | Keyboard / mouse |
| --- | --- | --- |
| Move | On-screen joystick | A/D or arrow keys |
| Jump | Jump button | Space |
| Attack on level 3 | Attack button | X or left mouse button |
| Pause | Pause button | Escape |

<<<<<<< Updated upstream
The pause menu includes Resume, Restart, Menu and volume controls. Reset Progress requires confirmation.

## Run the project

1. Open the project in **Unity 6000.3.0f1**.
2. Open `Assets/Scenes/MainMenu.unity`.
3. Enter Play Mode.
4. Press PLAY and select a level.

The main scenes are:

- `MainMenu`
- `Level_1`
- `Level_2`
- `Level_3`

The `Game` scene is a compatibility entry that redirects to the selected level.

## Progress and best time

The game saves:

- Unlocked and completed levels.
- The fastest complete-run time.
- Master, Music and Sound volume settings.

Save data is stored as JSON in `Application.persistentDataPath`.

**BEST SCORE means the fastest total time for completing Level 1 → Level 2 → Level 3. A lower time is better.**

Starting directly from level two or three is practice and cannot replace the complete-run record.

The timer stops during pause. Restarting the current level keeps the accumulated run time. PLAY AGAIN after victory starts a new run.

The result screen shows:

- **YOUR TIME**
- **BEST SCORE**
- **NEW RECORD!** when the result improves

Missing or invalid save data falls back to defaults.

## Assignments

| Assignment | Features |
| --- | --- |
| 8–9: Mobile UI | Main menu, HUD, pause, level selection, anchors, Canvas Scaler and SafeArea. |
| 10: Enemy AI | Three enemy state machines, vision checks, attack warnings and recovery. |
| 11: Data and Saves | ScriptableObject balance data, three LevelData assets, JSON saves and progress reset. |
| 12: Sound Pass | Sound effects, two music tracks, crossfade, AudioMixer, pause snapshot and saved volume settings. |
| 13: Juice Pass | Particles, hit flash, boss dissolve, camera shake, hit stop, post-processing and FPS counter. |

## Enemy behaviour

- **Patroller:** patrols between points, follows the player and warns before attacking.
- **Shooter:** prepares its attack, gives a warning and fires a projectile.
- **Charger:** warns before a fast dash and rests after the attack.
- **Boss:** appears on level three, fires projectiles and takes damage during its recovery phase.

Enemy vision uses distance, angle and a Physics2D Raycast. Walls block vision.

## Visual effects

Effects are configured on all three levels:

- Jump and landing dust.
- Coin and heart pickup particles.
- Hit particles and a white flash.
- Camera shake and hit stop.
- Death particles.
- Post-processing and an FPS counter.

The final victory has its own particle effect. The boss dissolves when it dies.

Post-processing uses **Bloom, Color Adjustments and Vignette**.

To compare effects in Play Mode:

1. Toggle **Effects On** on `JuiceEffects` for particles, flash, shake and hit stop.
2. Toggle the **Volume component checkbox** on `Post FX (Volume)` for post-processing.

The Volume checkbox changes post-processing only. Changes made in Play Mode are temporary.

## Script structure

| Script | Main responsibility |
| --- | --- |
| `Player` | Input, movement, jumping and shooting. |
| `PlayerHealth` | Damage, healing and temporary invulnerability. |
| `EnemyBrain` | Shared enemy vision, facing and movement. |
| `Patroller`, `Shooter`, `Charger`, `Boss` | Individual enemy state machines. |
| `EnemyProjectile` | Projectile movement, collisions and lifetime. |
| `LevelLoader` | Scene loading, player setup and enemy waves. |
| `RunProgress` | Complete-run progress and record eligibility. |
| `GameUI` | Gameplay buttons, pause and level completion. |
| `GameHUD` | Hearts, coins, time and boss health. |
| `GamePanels` | HUD, pause and result panels. |
| `GameTimer` | Counting and formatting time. |
| `JuiceEffects` | Particle effects and calls to effect components. |
| `HitFlash` | White flash after a hit. |
| `CameraShake` | Camera movement after a hit. |
| `HitStop` | Short pause after a hit. |
| `FpsCounter` | Frame-rate display. |
| `SaveSystem`, `SaveManager`, `SaveData` | JSON saving and progress data. |
| `GameAudio`, `MusicManager`, `PauseAudio` | Sound events, music transitions and pause audio. |

The project contains **38 C# scripts** in `Assets/Scripts`.

Scene objects use Inspector references to their `GameUI`. Spawned enemies receive this reference from `LevelLoader`. There is no `GameUI` singleton.

Persistent audio, music and save services use shared instances and `DontDestroyOnLoad`.

## Data and Inspector setup

Balance assets are stored in `Assets/Resources/Data`:

- `PlayerStats`
- `EnemyStats`
- `ItemStats`
- `LevelData`

Animations are configured in Animation and Animator. Button and slider events are assigned in the Inspector. Particle prefabs, materials and the Shader Graph are stored in `Assets/VFX`.

## Testing

Unity compilation and Play Mode checks covered:

- Transitions through all three levels.
- Coin collection and HUD updates.
- Damage and healing.
- Pause and resume.
- Hit flash and hit stop.
- Victory and defeat panels.
- Complete-run records and practice runs.

The original player save was restored after automated checks.

Phone testing was completed by the project author. Device recordings and FPS/Profiler screenshots are separate assignment evidence.

## Art

The base platformer sprites come from the supplied **Simple 2D Platformer BE2** pack.

Background images are stored in `Assets/Art`. The interface uses Unity uGUI.

`Assets/VFX/SlimeBoss.png` was generated with an image tool using a supplied visual reference. The particle texture is a small procedural soft-alpha image.

## Audio sources and licenses

The music and sound effects listed below use **CC0 1.0 Universal**.

Sources:

- Kenney — [Digital Audio](https://kenney.nl/assets/digital-audio)
- Kenney — [Interface Sounds](https://kenney.nl/assets/interface-sounds)
- Kenney — [Music Jingles](https://kenney.nl/assets/music-jingles)
- Louswan — [Overworld Theme](https://opengameart.org/content/overworld-theme-0)
- [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/)

| Game file | Original file | Author / pack |
| --- | --- | --- |
| `jump.ogg` | `Audio/phaseJump1.ogg` | Kenney / Digital Audio |
| `land.ogg` | `Audio/drop_001.ogg` | Kenney / Interface Sounds |
| `coin.ogg` | `Audio/highUp.ogg` | Kenney / Digital Audio |
| `heal.ogg` | `Audio/powerUp3.ogg` | Kenney / Digital Audio |
| `hurt.ogg` | `Audio/zap1.ogg` | Kenney / Digital Audio |
| `hurt_2.ogg` | `Audio/zap2.ogg` | Kenney / Digital Audio |
| `hurt_3.ogg` | `Audio/spaceTrash1.ogg` | Kenney / Digital Audio |
| `death.ogg` | `Audio/phaserDown1.ogg` | Kenney / Digital Audio |
| `click.ogg` | `Audio/click_001.ogg` | Kenney / Interface Sounds |
| `unlock.ogg` | `Audio/threeTone1.ogg` | Kenney / Digital Audio |
| `levelComplete.ogg` | `Audio/8-Bit jingles/jingles_NES08.ogg` | Kenney / Music Jingles |
| `win.ogg` | `Audio/Steel jingles/jingles_STEEL03.ogg` | Kenney / Music Jingles |
| `lose.ogg` | `Audio/error_004.ogg` | Kenney / Interface Sounds |
| `patrolwarning.ogg` | `Audio/tone1.ogg` | Kenney / Digital Audio |
| `shooterwarning.ogg` | `Audio/twoTone1.ogg` | Kenney / Digital Audio |
| `chargerwarning.ogg` | `Audio/lowThreeTone.ogg` | Kenney / Digital Audio |
| `strike.ogg` | `Audio/pepSound2.ogg` | Kenney / Digital Audio |
| `shoot.ogg` | `Audio/laser1.ogg` | Kenney / Digital Audio |
| `dash.ogg` | `Audio/phaserUp1.ogg` | Kenney / Digital Audio |
| `menu.wav` | `platformer.wav` | Louswan / Overworld Theme |
| `level.wav` | `platformer_alt_0.wav` | Louswan / Overworld Theme |

License notices are included in `Assets/Resources/Audio/Licenses`.

Exact source URLs and file hashes are recorded in `Documentation/Audio-sources.json`.

Files were renamed for the game; their original audio bytes were retained. These audio licenses do not define the license of the entire project.



=======
In the pause menu, the player can resume, restart, return to the menu and change the volume. Reset Progress has a confirmation panel.

## Open the project

1. Open the project in **Unity 6000.3.0f1** with the packages listed in `Packages/manifest.json`.
2. Open `Assets/Scenes/MainMenu.unity`.
3. Enter Play Mode, press PLAY and choose a level.

The main scenes are MainMenu, Level_1, Level_2 and Level_3. The Game scene is a compatibility entry that redirects to the selected level. Each level is an ordinary scene; its LevelData asset defines its goal, spawn points, waves and player data.

## Progress and best time

The game saves unlocked levels, completed progress, the best time and Master/Music/Sound volume settings to JSON using `Application.persistentDataPath`.

**BEST SCORE is the fastest total time for a complete Level 1 → Level 2 → Level 3 run.** A lower time is better. Starting directly from level two or three is practice and cannot replace the full-run record. The timer stops on pause. Restarting the current level keeps the accumulated run time; PLAY AGAIN after victory starts a new run.

The result screen shows YOUR TIME, BEST SCORE and NEW RECORD! when the full-run time improves. Missing or invalid save data falls back to defaults. Saving happens after levels, when settings change and when the application pauses.

## Course features

| Assignment | Features in this project |
| --- | --- |
| 8–9: Mobile UI | Main menu, HUD, pause, level selection, Canvas Scaler, anchors and SafeArea. |
| 10: Enemy AI | Three different state machines, distance/angle/Raycast vision, attack warnings and recovery. |
| 11: Data and Saves | ScriptableObject balance data, three LevelData assets, JSON saves, level unlocks and reset confirmation. |
| 12: Sound Pass | Licensed effects, two music tracks, crossfade, AudioMixer groups, pause snapshot and saved volume sliders. |
| 13: Juice Pass | Particles, Shader Graph hit flash and boss dissolve, camera shake, hit stop, post-processing and FPS counter. |

Effects are configured on **all three levels**. These include jump/landing dust, pickup sparks, hit and death particles. The final victory has its own burst. The third-level boss dissolves when it dies.

To compare effects in Play Mode, toggle **Effects On** on JuiceEffects. Toggle the **Volume component checkbox** on Post FX (Volume) separately to compare Bloom, Color Adjustments and Vignette. The Volume checkbox changes post-processing only. Play Mode changes are temporary.

## Script structure

| Script | Main job |
| --- | --- |
| Player / PlayerHealth | Input and movement / damage, healing and invulnerability. |
| EnemyBrain | Shared enemy vision, facing and movement. |
| Patroller / Shooter / Charger / Boss | Individual enemy state machines. |
| EnemyProjectile | Projectile movement, collisions and lifetime. |
| LevelLoader | Load scenes, apply level data and spawn waves. |
| RunProgress | Track the complete run and decide whether a record can be saved. |
| GameUI | Coordinate gameplay buttons, pause and level completion. |
| GameHUD / GamePanels | Show indicators / show pause and result panels. |
| GameTimer | Count and format play time. |
| JuiceEffects | Emit particle prefabs and call the visual effect components. |
| HitFlash / CameraShake / HitStop / FpsCounter | One visual or timing task per component. |
| SaveData / SaveSystem / SaveManager | Save fields / JSON file operations / progress and save events. |
| GameAudio / MusicManager / PauseAudio | Sound events / music crossfade / mixer snapshots. |

The project has 38 C# scripts in `Assets/Scripts`. Scene objects use Inspector references to their GameUI. Spawned enemies receive that reference from LevelLoader. There is no GameUI singleton. Persistent sound, music and save services use `DontDestroyOnLoad` and shared instances.

Balance settings are in `Assets/Resources/Data`. Animations are configured in Animation/Animator, interface events in the Inspector, and particles/materials in `Assets/VFX`. These resources are not built by gameplay code at startup.

## Testing

Unity compilation and Play Mode checks cover the three-level route, pickups, health, pause, result panels, effects and record saving. The original player save was restored after automated checks.

Phone testing has been completed by the project author. Device recordings, FPS and Profiler evidence for the assignment are submitted separately; no device model or measured FPS value is claimed in this README.

## Art

The base platformer sprites come from the supplied **Simple 2D Platformer BE2** pack. Background images are in `Assets/Art`, and interface assets are stored with the project resources. The interface uses Unity uGUI.

`Assets/VFX/SlimeBoss.png` was generated with an image tool using the supplied visual reference. The particle texture is a small procedural soft-alpha image. The audio license below applies to the listed audio assets; it is not a license declaration for every visual asset or the entire project.

## Audio sources and licenses

All current music and sound effects listed below use **CC0 1.0 Universal**.

- Kenney: [Digital Audio](https://kenney.nl/assets/digital-audio), [Interface Sounds](https://kenney.nl/assets/interface-sounds), [Music Jingles](https://kenney.nl/assets/music-jingles).
- Louswan: [Overworld Theme](https://opengameart.org/content/overworld-theme-0), original and alternate versions.
- [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/).

Original license notices and the CC0 text are in `Assets/Resources/Audio/Licenses`. Files were renamed for use in the game; the original audio bytes were retained. Exact source URLs and SHA-256 hashes are recorded in `Documentation/Audio-sources.json`.

| Game file | Original source file | Author / pack | License |
| --- | --- | --- | --- |
| jump.ogg | Audio/phaseJump1.ogg | Kenney / Digital Audio | CC0-1.0 |
| land.ogg | Audio/drop_001.ogg | Kenney / Interface Sounds | CC0-1.0 |
| coin.ogg | Audio/highUp.ogg | Kenney / Digital Audio | CC0-1.0 |
| heal.ogg | Audio/powerUp3.ogg | Kenney / Digital Audio | CC0-1.0 |
| hurt.ogg | Audio/zap1.ogg | Kenney / Digital Audio | CC0-1.0 |
| hurt_2.ogg | Audio/zap2.ogg | Kenney / Digital Audio | CC0-1.0 |
| hurt_3.ogg | Audio/spaceTrash1.ogg | Kenney / Digital Audio | CC0-1.0 |
| death.ogg | Audio/phaserDown1.ogg | Kenney / Digital Audio | CC0-1.0 |
| click.ogg | Audio/click_001.ogg | Kenney / Interface Sounds | CC0-1.0 |
| unlock.ogg | Audio/threeTone1.ogg | Kenney / Digital Audio | CC0-1.0 |
| lose.ogg | Audio/error_004.ogg | Kenney / Interface Sounds | CC0-1.0 |
| patrolwarning.ogg | Audio/tone1.ogg | Kenney / Digital Audio | CC0-1.0 |
| shooterwarning.ogg | Audio/twoTone1.ogg | Kenney / Digital Audio | CC0-1.0 |
| chargerwarning.ogg | Audio/lowThreeTone.ogg | Kenney / Digital Audio | CC0-1.0 |
| strike.ogg | Audio/pepSound2.ogg | Kenney / Digital Audio | CC0-1.0 |
| shoot.ogg | Audio/laser1.ogg | Kenney / Digital Audio | CC0-1.0 |
| dash.ogg | Audio/phaserUp1.ogg | Kenney / Digital Audio | CC0-1.0 |
| menu.wav | platformer.wav | Louswan / Overworld Theme | CC0-1.0 |
| level.wav | platformer_alt_0.wav | Louswan / Overworld Theme | CC0-1.0 |
| levelComplete.ogg | Audio/8-Bit jingles/jingles_NES08.ogg | Kenney / Music Jingles | CC0-1.0 |
| win.ogg | Audio/Steel jingles/jingles_STEEL03.ogg | Kenney / Music Jingles | CC0-1.0 |

## Documentation and AI assistance

- `Documentation/Simple-project.txt`: how the scripts work and how they relate to the lectures.
- `Documentation/Inspector-setup.txt`: scene and Inspector setup.
- `Documentation/Assignment-13.txt`: effects and boss overview.
- `Documentation/Assignment-13-video.txt`: video script and Canvas checklist.
- `Documentation/Assignment-13-script-map.svg`: script map for the video.
- `Documentation/Assignments-8-13.txt`: requirements and evidence checklist.
- `output/pdf/SKYBOUND_GDD.pdf`: game design document.
- `DECISIONS.md` and `AI_LOG.txt`: development decisions and AI assistance.

Codex assisted with code, resource setup, refactoring and checks. The scripts adapt lecture examples to this game; the lectures do not provide a complete Skybound source project. This repository does not claim that the work was completed without AI assistance.
>>>>>>> Stashed changes
