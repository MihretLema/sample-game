Kids Road Safety Runner — Unity scaffold

Overview

- Mobile endless runner for ages 8–12 teaching road safety via gameplay.
- Controls: swipe left/right to change lanes, swipe up to jump, swipe down to slide.
- Slower, beginner-friendly pacing; rewards for correct road behaviour.

Recommended

- Unity 2021.3 LTS or later (stable Android tooling)
- Target: Android API 21+ (optimize for mid-range devices)

What’s included

- Core C# scripts: player, traffic manager, traffic light, scoring, voice feedback
- Docs: design notes, asset list, Android build tips

How to open

1. Open Unity Hub -> Add -> select this folder.
2. Create a new Unity project with 3D template or import these scripts into an existing mobile runner template.

Android build notes

- Enable "Split APKs by target architecture" for smaller builds.
- Use compressed sprite atlases and combine meshes to reduce draw calls.
- Test on a low-end Android device; set Quality to "Mobile".

Voice feedback (offline)

- Two options: pre-recorded audio clips (recommended for consistent child-friendly voice) or Android TTS (requires runtime permission and platform code).

Next steps

- Import or create simple cartoon assets for characters, vehicles, signs, and UI.
- Hook up prefabs in the editor to `TrafficManager`, `PlayerController`, and `VoiceFeedback`.
