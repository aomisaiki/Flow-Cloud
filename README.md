# Flow Cloud — VR Game for Stress Relief

A virtual-reality game that helps reduce stress through three calm "stations": physical activity, meditation and positive affirmations.

Bachelor's thesis project — *"Development of a virtual reality game for stress relief on the Unity platform"*,
North-Eastern Federal University, B.Sc. in Fundamental Informatics and Information Technologies, 2023.

**Solo project:** research, game design, UI design, C# development, 3D modelling and user testing — all done by me.

![Station 3 — collected affirmations](screenshots/station3_affirmations.jpg)

## How it works

The player starts at the first station and can go through the stations in order or freely. A real-time clock on the
player's left wrist lets them track time without pausing, and each station starts with a short in-game guide.

### Station 1 — Physical activity (emotional release)

| | |
|---|---|
| ![Music selection](screenshots/station1_music_select.jpg) | ![Gameplay](screenshots/station1_gameplay.jpg) |

- The player picks a music track (preview plays quietly) and sets a timer from 15 seconds to 3 minutes.
- Stars fall to the **beat of the music**: the game analyses the audio spectrum in real time (FFT) to detect beats,
  so the pace changes with the tempo of the song.
- Two glowing wands: yellow (left hand) and blue (right hand). The player hits stars of the matching colour in the
  direction shown by the red corner — 2 colours, 5 spawn positions, 4 directions.
- Each hit gives **10 points**, sparks, a sound and controller vibration. Missed stars have no penalty.
- Points are saved and used to unlock content at the next two stations.

### Station 2 — Meditation (relaxation)

| | |
|---|---|
| ![Sound sources](screenshots/station2_sound_sources.jpg) | ![Meditation room](screenshots/station2_meditation_room.jpg) |

- The player moves by **swimming**: real arm strokes with both controllers are converted into movement (physics-based,
  with drag).
- Floating 3D sound sources — birdsong, forest, lullaby, rain, white noise, meditation music. Most are locked
  and cost 100 points.
- "Diving into" a source opens a dark **meditation room** with spatial sound circling around the player, with volume control.

### Station 3 — Affirmations (focus)

| | |
|---|---|
| ![Puzzle](screenshots/station3_puzzle.jpg) | ![Affirmations](screenshots/station3_affirmations.jpg) |

- The player swims to floating 3D letters, grabs them and places them into transparent spheres to build
  affirmations (e.g. *I AM BRAVE*, *JUST DO IT*).
- A correct phrase triggers sound, fireworks and a colour change. Hints can be bought with points.
- Progress (points, unlocked sounds, phrases and hints) is kept between stations.

## Testing

- **Performance testing:** over an hour of active play with no motion sickness symptoms or errors.
- **User testing:** 12 participants played on a **Meta Quest 2** without prior instructions. Everyone found the game
  intuitive; based on feedback, visual effects were added (explosions, rain, fireworks).
- **Expert review:** a psychologist reviewed the game and noted that it takes a comprehensive approach to stress
  relief, covering physical, emotional and psychological aspects.

## Tech stack

| Area | Tools |
|---|---|
| Engine | Unity 2021.3 LTS |
| Language | C# — 27 custom scripts |
| VR | XR Interaction Toolkit 2.3, OpenXR, Oculus XR Plugin (Meta Quest 2) |
| Input / UI | Unity Input System, world-space Canvas, TextMeshPro; UI designed in Figma |
| Audio / FX | Spatial audio, Audio Mixer, Particle System, Post-processing |
| 3D modelling | Blender |

### Key scripts

- `Spawner.cs` — beat detection from the audio spectrum and star spawning
- `Saber.cs` — hit detection by direction, points, haptics and effects
- `Swimmer.cs` — swimming locomotion from controller velocity
- `PhraseHolder.cs`, `LetterChecker.cs` — letter sockets, phrase checking, hints
- `MainManager.cs` — global game state kept across scenes (singleton)
- `SceneTransitionManager.cs`, `FaderScreen.cs` — async scene loading with smooth fades

## 3D models

![Blender models](screenshots/blender_models.jpg)

Custom models made in Blender: game platform, wands, stars, clouds, 3D letters for Station 3 and more.

## Project structure

```
Assets/
  Scenes/    First station, Second station (+ Dive in), Third station
  Scripts/   gameplay, VR interaction, audio and scene management (C#)
  Models/    custom Blender models and prefabs
  Sounds/    music, meditation tracks, UI sounds
```

## How to run

1. Open the project in Unity 2021.3 LTS.
2. Connect a Meta Quest headset (Oculus Link) or build for Android.
3. Open `Assets/Scenes/First station.unity` and press Play.

Third-party assets (skybox, nature pack, hand models, sound packs) are used under their free licences.
