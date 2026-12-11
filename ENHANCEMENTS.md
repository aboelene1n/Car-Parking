# Car Parking Simulator: enhanced version

Same project, same four C# scripts, same rules. The scene (`Assets/Scenes/midterm.unity`) and the art were rebuilt so it plays like a real parking lot.

Open with Unity **6000.2.2f1** (see `ProjectSettings/ProjectVersion.txt`), open `Assets/Scenes/midterm.unity`, press Play.

## What is new

| Area | Before | After |
| --- | --- | --- |
| Your car | One blue box | A modeled car: body, hood, trunk, glass cabin, roof, pillars, bumpers, grille, headlights and taillights that glow, mirrors, license plates, four tires with hubs |
| Other cars | None | 19 parked cars in 8 paint colors: a full row of bays with the target space left empty, three cars along each side wall, four nose-in at the south wall |
| Setting | Empty gray box | Asphalt lot with painted bay lines, a concrete planter behind the main row with bushes and trees, a "P" sign, hazard-striped curb at the target |
| Guidance | None | Start box under your car, three chevrons pointing at the target space |
| Walls | Metallic gray | Concrete barrier with a red and white painted band |
| Outside | Sky and void | Sidewalk, grass, 8 light poles, 20 trees, 7 buildings |

## Gameplay effect (no code changed)

- Parked cars and the planter have colliders. `CrashCounter` counts any collision that is not the ground, so touching a parked car adds a crash automatically.
- The target space keeps its original size and position. The two neighbors leave about 0.35 m on each side of a straight, centered car.
- To make it easier: delete the two parked cars next to the target in the Hierarchy (`Parked_Cars`), or raise `Max Crashes` on the GameManager object.

## What was not touched

- `Assets/scripts/*.cs` and their `.meta` files: byte-identical to the original.
- `ProjectSettings/`, `Packages/`: identical.
- Player car: same BoxCollider, Rigidbody, CarMovement and CrashCounter. Only its plain cube mesh is switched off, and the new model is a child.
- Camera and GameManager wiring: unchanged.
- Original materials in `Assets/colors/`: kept.

## New files

`Assets/Environment/Textures/` (7 generated PNGs), `Assets/Environment/Materials/` (URP/Lit materials).
