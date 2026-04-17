Game Design: Kids Road Safety Runner

Target audience

- Ages 8–12; non-violent, friendly visual style.

Core loop

- Player runs forward automatically through city lanes.
- Navigate lanes, avoid moving vehicles, obey traffic lights and signs.
- Collect coins/stars for points; earn badges for consistent safe behaviour.

Educational goals

- Teach stopping at red lights and proceeding at green lights.
- Encourage crossing at zebra crossings and obeying stop/school zone signs.
- Reinforce correct actions with voice feedback and positive rewards.

Mechanics

- Lane-based movement: three lanes (left, center, right).
- Speed: baseSpeed variable with gentle acceleration up to a slow cap.
- Obstacles: cars, buses, bicycles; they spawn and move along lanes.
- Traffic lights control vehicle flow and pedestrian crossing availability.

Controls

- Swipe left/right: change lane
- Swipe up: jump
- Swipe down: slide

Reward system

- Coins for distance and pickups.
- Extra points for obeying signals, crossing at zebra crossings.
- Badges for milestones (e.g., 10 safe crossings).

Systems (modular)

- PlayerController: input & movement
- TrafficManager: spawn/vehicle behaviour
- TrafficLight: state machine for lights
- ScoreManager: coins, stars, badges
- VoiceFeedback: phrase mapping and playback

Assets needed (suggested)

- Character sprite/3D model with run/jump/slide animations
- Vehicle sprites/models (car, bus, bicycle)
- Road tiles, sidewalks, street props
- UI icons for coins, badges, traffic signs
- Pre-recorded voice lines (short, friendly, child voice)
