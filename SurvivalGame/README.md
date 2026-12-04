# The Big Storm

A single-player first-person forest survival demo built around the supplied **Mineshaft Survival Complete Project** player and usable prefabs. Designed for a 5–10 minute first playthrough; that duration still needs confirmation with human playtests.

## Open the project

1. Open the `Survival` folder in Unity Hub using **Unity 6000.6.10f1**. The project folder contains `Assets`, `Packages`, and `ProjectSettings`.
2. Open `Assets/StormSurvival/Scenes/TheBigStorm.unity`. The forest appears automatically in Scene view. `StormWorld.cs` defines the generated layout and is where to make lasting layout changes.
3. Enter Play mode, then press Enter to start. Use the checks in `Documentation/PLAYTEST.md` to test the game.

The supplied project had old built-in rendering settings alongside newer URP assets. This version assigns the included PC URP pipeline in Graphics and all quality levels, and updates the gameplay materials. The project uses **Active Input Handling = Both** so the template's legacy controls and the Unity Input System are available.

## Goal

Read the background story, then choose **Continue** to see the illustrated field guide. Continue again to reach **Begin Survival**.

Gather wood and mine stone. Prepare a campfire and torch, clear the river crossing, and choose a route over the ridge. Start the lookout generator and aim the spotlight at the clearing marked by three white panels. Once the clearing signals back, light the beacon with **6 wood, a burning torch, and generator power**.

| Control | Action |
|---|---|
| WASD / mouse | Move / look |
| Shift | Sprint; consumes stamina |
| Space | Jump; costs stamina |
| C or Ctrl | Crouch; also reduces gust push |
| 1 / 2 / 3 | Pickaxe / fuel cup / torch |
| Left click | Swing the held tool; pickaxe mines rocks and timber |
| Hold E | Campfire, supply crate, beacon |
| E | Eat, drink, collect supplies or fuel, use trail equipment, turn the rescue spotlight |
| R with fuel cup | Refill generator or lantern |
| Right mouse | Hold a movable prop |
| Tab | Craft or rewrap torch; pauses play |
| Esc | Pause / resume |

## Survival and progression

- Campfire: **3 wood + 2 stone**. Hold **E** to light the fire and save an in-session checkpoint. The fire burns for 150 seconds. Add 1 wood for 90 more seconds when fuel is low. A burning fire warms you quickly and can restore health if you are warm, fed, and hydrated.
- Torch: **2 wood + 1 cloth**. You start with one cloth. Craft with Tab, then hold E at a burning fire to light it. Rewrapping costs 1 wood. A held burning torch slows heat loss; stowing it conserves fuel.
- Glowing amber marks timber and mineable rocks. Timber takes three pickaxe swings, gives four wood, and renews after 65 seconds. Marked rocks give four stone. Mining the marked river rubble releases the bridge. Painted signs mark the trail.
- Eat rations and drink from small ponds with **E**. Each pond has three drinks. Extra supplies sit by the logging camp, on the exposed ridge, and in the relay woods. Use the fuel cup to take oil from barrels and refill the generator.
- Sprinting spends stamina and uses food and water faster. Rain drains warmth. Warmth, hunger, or thirst below 20% begins to drain health, and the HUD identifies the cause. Shelter helps you warm up. Falling into a river costs health and warmth and returns you to shore.
- The ridge splits into an exposed shortcut and a longer covered path with a food and water stop. Each adventure has different gust timing and strength. Rising wind and swaying trees warn of gusts, and crouching reduces their sideways push.
- An optional food and water stash and a spare fuel barrel move between marked sites when you start a new adventure.
- Five wolves patrol separate territories along the route. Two hunt beyond the counterweight gate on the ranger trail and in the relay woods. Each can chase an exposed player, and a landed bite ends the run. Watch for the growl and lunge warning. Keep your distance while crouched, face it with an equipped lit torch, or fend it off with the pickaxe.
- The lookout gate opens when you deposit six stones at its counterweight scale. Press E at the tray with stone in your inventory. Marked rocks on both sides of the approach supply stone, and a checkpoint retry keeps your deposits.
- Beyond the gate, find the handle at the ranger shed and use the service winch to lower the washout bridge. Reset both trail breakers in either order, then restore the rescue relay before heading up to the summit beacon.
- The stocked Ranger, Relay, and Summit campfires light with Hold E and set checkpoints. Bridge and relay progress persists on checkpoint retry.
- Failure returns you to your last campfire with recovery supplies. A checkpoint retry keeps the same supply locations and weather pattern. Starting a new adventure rolls a fresh setup.

## What's reused

The actual template Player prefab supplies the controller, camera, animated torch, pickaxe, fuel cup, and footstep/jump audio. The world uses its food, water, rocks, fuel barrels, generator, spotlight, lantern, and mine shelter. Forest trees/textures come from the earlier user-supplied Polyeler Essential Nature Pack. New systems add storm exposure, route progression, camps, bridge, UI, procedural ambience, and rescue.

The forest is the only build scene. The local template archive at `Reference/OriginalTemplateCodeAndScenes.zip` preserves the original code, scenes, prefabs, and materials for comparison.

## Validation status

See `Verification/VALIDATION.md` for the original project validation and `Documentation/PLAYTEST.md` for the runtime checks.

## Build and submit

In Unity Build Profiles, select the required Windows x86-64 target and build to a separate folder. Install the matching Mac and Linux modules and build those as well for the assignment. Do not place builds inside `Assets`.

The assignment also requires actual playtesting revisions, GitHub history, a High Concept and Game Script, Box releases, and instructor repository access. Draft design notes and a playtest/revision form are included. Record real feedback and measured completion times before treating the demo as submission-ready.
