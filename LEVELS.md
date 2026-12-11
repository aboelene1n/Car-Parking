# Levels, timer, feedback and sound

Open `Assets/Scenes/midterm.unity` and press Play. When you park, the next level loads by itself.
After level 4 you get a "YOU WIN" screen, and R starts over from level 1.

![levels](levels_preview.png)

## How the levels work
It is still **one scene**. `LevelManager` (on the new `LevelSystem` object) reads the current level number,
and when the scene loads it builds that level in code. Level 1 is your original lot, untouched.
For levels 2-4 it hides the old parked cars and planter, then builds the new layout from `Assets/scripts/LevelData.cs`
(parked cars, barriers, cones, pedestrians) and moves the parking spot, its curb and its lines, and your car.
The level number is stored in a static variable, so it survives the scene reload.

| Level | Name | What is hard | Time | Crashes |
| --- | --- | --- | --- | --- |
| 1 | Warm-Up | your original lot | 60 s | 3 |
| 2 | The Alley | spot at the top right, at the end of a very narrow lane of parked cars (about 0.45 m spare each side) | 75 s | 3 |
| 3 | The Bend | one long C-shaped barrier lane with tight curves, spot on the left; pedestrians cross at the start | 80 s | 3 |
| 4 | Rush Hour | parking-lot maze: zig-zag between rows of cars, cones, 3 pedestrians, spot tucked in the top-left corner | 100 s | 3 |

Every layout was tested with a path-finding solver (with extra safety margin on the car size) to make sure it can really be finished.

## Rules added
- **Timer:** starts when you first press a driving key. Time up = fail. Turns red under 10 s.
- **Pedestrians:** touching one fails the level instantly.
- **Crash cooldown:** several contacts within 0.35 s count as one crash (one bump used to sometimes count twice).
- **R:** retry the current level (or restart the game after winning).
- **Keys 1-4:** jump to a level (for testing). Untick *Allow Level Skip Keys* on `LevelSystem` for the final game.

## Crash feedback
`CrashFeedback`: the car body flashes red and the camera shakes. Strength and length are tweakable in the Inspector.

## Sound (you add the files)
Drop your sound files into `Assets/Audio/`, then select `LevelSystem` in the scene and drag them onto the
**Game Audio** slots: Engine Loop, Crash Sound, Win Sound, Lose Sound. Empty slots are skipped, so nothing breaks without them.
The engine pitch follows your speed. The win sound should be under about 2.5 s because the next level loads after that
(you can change *Next Level Delay* on `LevelManager`).

## Changing a level
Everything lives in `Assets/scripts/LevelData.cs`: time limit, crash limit, start position, spot position,
and lists of parked cars, barriers, cones and pedestrians. Yaw 0 = facing north (+Z), 90 = facing east (+X).
The spot must stay axis-aligned (not rotated) because `ParkingSpot.cs` checks the car's bounding box.

## Files
New: `LevelManager.cs`, `LevelData.cs`, `Pedestrian.cs`, `CrashFeedback.cs`, `GameAudio.cs`, `Assets/Audio/`.
Edited: `GameManager.cs` (level HUD, timer, win/lose flow), `CrashCounter.cs` (pedestrians, crash event),
`midterm.unity` (added the `LevelSystem` object), `EditorBuildSettings.asset` (added the scene so reloading works).
Untouched: `CarMovement.cs`, `ParkingSpot.cs`.
