# Car Parking · Final project discussion

## Four-minute demonstration

1. Start at the main menu. Open **Warm-Up**, show that the timer waits for driving input, then pause and resume.
2. Tap a parked car to show the sound, sparks, camera shake, body flash, and impact indicator. Retry with **R** so the next attempt starts clean.
3. Enter the marked bay. Leave part of the car outside first, then straighten and let go of the controls. Show the hold meter, confirmation effect, and **Next level**.
4. Open **The Bend** or **Rush Hour** after unlocking it. Watch a pedestrian stop and turn. In the Inspector, show a pedestrian prefab, its Animator, and the route positions in `LevelData.cs`.

## Where to look in Unity

| Course concept | Where to show it | What happens |
| --- | --- | --- |
| Scene management | Build Profiles, `Main Menu.unity`, `midterm.unity`, `LevelManager.cs` | The menu loads the gameplay scene. The four layouts share that scene. The level number survives a reload, and the chosen layout is built from level data. |
| Prefabs | `Assets/Prefabs` and the scene's **LevelSystem** | Layout data supplies positions and angles. `LevelManager` instantiates the parked cars, barriers, cones, and pedestrians from reusable assets. |
| Game states | Scene's **GameManager**, `GameManager.cs` | The manager moves through Ready, Driving, Paused, and the three result states. A result disables driving. Pausing sets the time scale to zero and resuming restores it. |
| UI | `ParkingMainMenu.cs`, `ParkingHUD.cs`, `ParkingUi.cs` | Unity Canvas displays the menu, timer, remaining impacts, bay locator, parking meter, and result buttons. The HUD reads state from the game manager and the parking spot. |
| Physics and collisions | The **Car** Rigidbody and Box Collider, `CarMovement.cs`, `CrashCounter.cs` | The car moves in `FixedUpdate`. Solid contacts call `OnCollisionEnter`. A cooldown stops one bump from consuming several impacts. Pedestrians end the attempt immediately. |
| Triggers | **ParkingSpot**, `ParkingSpot.cs` | Trigger callbacks track overlap. A footprint check requires the whole car to fit. The car then has to stay below the speed threshold for 1.5 seconds. |
| Animation | **Pedestrian** prefab, `Pedestrian.controller`, `Pedestrian.cs` | A kinematic Rigidbody follows a two-point route. Its movement controls the Animator's **Moving** parameter, which switches between Idle and Walking. |
| Particles | `Impact Sparks.prefab`, `Parking Confetti.prefab` | An impact burst appears at the hit point. A parking burst appears when the hold timer completes. Each effect destroys its instance after finishing. |
| Audio | **GameAudio** on **LevelSystem**, `GameAudio.cs` | The music source survives scene changes. Per-level sources handle engine pitch and one-shot sounds. Music can be toggled from the main menu. |
| Progression | `LevelData.cs`, `LevelManager.cs` | Each layout has a time limit, crash budget, and authored challenge. Clearing a bay unlocks the next one with PlayerPrefs. Clearing Rush Hour ends the run. |

## Questions to rehearse

- **Why use a collision for an obstacle and a trigger for the bay?** The obstacle needs a physical contact and reports an impact. The trigger lets the car pass into a detection volume, where the script can check its position and speed.
- **Why does the trigger alone not award a win?** An overlap can mean only the front bumper entered. Both ends of the car's footprint need to fit, and the car needs to stop for 1.5 seconds.
- **Why use a shared gameplay scene?** The levels have the same car, camera, and common environment. Reloading the scene resets the attempt. Level data changes the spawn points and hazards.
- **How do retry and restart differ?** Retry reloads the current layout with fresh time and impacts. Starting a new run after Rush Hour loads Warm-Up. Unlocked levels remain available in the menu.
- **Why does the music keep playing between scenes?** Its AudioSource lives on a persistent object. Engine and effect sources are tied to the current gameplay scene.
- **What changed from the midterm?** The same lot, driving controls, and four layouts now have a title menu, saved progression, explicit results, a parking meter, reusable obstacle assets, animated pedestrians, and a complete audio and effects pass.
