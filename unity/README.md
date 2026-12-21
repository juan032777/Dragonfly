# Flex & Nyx: Wings of the Wild (Unity remake)

Unity 6.7 LTS (6000.7.0f1) project for iPhone and Android. The live HTML game
(`../index8.html`) is the design reference and is never changed from here.

## Layout

| Path | What it holds |
| --- | --- |
| `Assets/FlexNyx/Data/Exported/` | JSON exported from index8.html. Generated: do not hand-edit, re-run the exporter. |
| `Assets/FlexNyx/Data/` (other folders) | Unity data assets (worlds, levels, skins, shop, story) built from the JSON. |
| `Assets/FlexNyx/Scripts/` | Game code: Core, Player, Levels, Flight, Combat, Story, Shop, UI, Services. |
| `Assets/FlexNyx/Editor/` | Editor-only tools. `PackageBootstrap.cs` installs required packages on first open. |
| `Assets/FlexNyx/Art`, `Audio`, `Prefabs`, `Scenes`, `Cutscenes`, `Input`, `Settings` | Content. |
| `Tools/exporter/` | Node + headless Chrome script that exports index8.html's data. Unity ignores this folder. |

## Exported data

| File | Tables from index8.html |
| --- | --- |
| Worlds.json | WORLDS (10 worlds, 90 levels), BIOMES, SECRETS, world map order/info, DIFF_SET |
| OnFootLayouts.json | W1_SEQ to W5_SEQ, FIRE_SEQ, WATER_SEQ (chunk names per on-foot level) |
| Flight3D.json | F3_THEMES and the per-world 3D tables |
| Story.json | STORY, STORY_ORDER, STORY_FOLLOW, STORY_GLOWS, BANTER, TUT_STEPS |
| Skins.json | SKINS (Nyx), FLEX_SKINS, palettes |
| Shop.json | IAP_PRODUCTS, deals, revives, first-buy packs |
| Rewards.json | Daily rewards and challenges, milestones, festival goals |
| MusicReference.json | The code-generated melodies, as reference for a composer |
| _manifest.json | Source file hash, counts, skipped fields, page errors |

Fields that were functions in the HTML game (drawing code, purchase effects) are
written as an `__fn` placeholder with the function name; their behavior gets rebuilt in C#.
Dev cheats and test switches are never exported.

## Unity menu: Flex and Nyx

| Item | What it does |
| --- | --- |
| Install Required Packages | Adds URP, Input System, Cinemachine, Splines, Timeline, Addressables, uGUI, Newtonsoft JSON. Runs by itself on open. |
| Import Exported Data | Builds `Data/GameDatabase.asset`, `Data/Worlds/*.asset` and `Data/Levels/<world>/*.asset` from Worlds.json. Runs by itself when Worlds.json changes. |
| Build Test Scenes | Creates `Scenes/Test_Flying.unity`, `Test_OnFoot.unity` and `Test_Flight3D.unity` (first in the build, portrait). Runs by itself for a missing scene unless you have unsaved changes. |
| Apply App Identity | 4E Labs, "Flex & Nyx", bundle ID com.fourelabs.flexnyx on iPhone and Android. Runs by itself. |
| Set Up Mobile Graphics (URP) | Creates `Settings/URP_Mobile.asset` and makes the project use it. Runs by itself once URP is installed. |

Generated data assets are overwritten on every import: change the source (index8.html, then re-export) or the code, not the assets.

## Flying test level

`Scenes/Test_Flying.unity`: Nyx (placeholder shapes) with the HTML game's side-scroll controls.
Tap to flap (rapid taps climb faster), hold to drop straight down, FIRE bottom right (hold for rapid fire; it overheats).
Controller: A flaps, X or right trigger fires. Editor: Space flaps, F fires, mouse click works like a tap.
All numbers live in `Scripts/Gameplay/Flying/FlyingTuning.cs`. The flight and FIRE logic was checked
frame by frame against index8.html (same results to 0.0001 px over 200 frames), then tuned for the remake: flap 5.6 (HTML 5.2), top climb speed 10.5 (8), flap gap 2 frames (3), dive after 7 frames (18) straight down at 11 px/frame.

## On-foot test level

`Scenes/Test_OnFoot.unity`: Flex (placeholder shapes) on a short course of basic chunks: practice
pyramid, pits, beetles, ledge, floating platform, vine wall, crates, moving leaf, thorns, log, goal.
Left 45% of the screen: floating joystick. Right side: jump (tap = hop, hold = high jump, tap again
in the air = double jump). FIRE: Riptide water jet as a test weapon. Stomped bugs drop snacks that
Nyx swoops down to eat; 8 = 1-UP. 5:00 clock. Falling: Nyx carries Flex back to safe ground.
Controller: left stick, A jump, X or right trigger fire. Editor: arrows/WASD, Space, F.
Numbers in `Scripts/Gameplay/OnFoot/OnFootTuning.cs`; movement checked frame by frame against
index8.html (identical over 700 frames covering every move above).
Each test level has a button (top right) to go to the next one: Fly, Foot, 3D, Fly.

## 3D flight test level

`Scenes/Test_Flight3D.unity`: the Hollow Tree tunnel (a real mesh along the HTML game's exact path),
roots to dodge, rings to fly through, moths. Drag anywhere to steer: Nyx's offset follows your
finger's movement within a circle and stays put when you let go. Controller stick / arrow keys
nudge the offset (new, for a future console port). Camera lens matches the HTML projection
(focal length 1.15 x screen width, horizon at 44%). Base tunnel only; the per-level modes
(fork, rescue, deliver, current, outrun, shoot) come later.
FIRE works here too: same heat and overheat as side-scroll, shots fly down the tunnel at 1,100 units/s
and pop glowing target bugs (+2 moths). Controller X / right trigger, keys F or X.
Steering, camera and speed ramp match index8.html exactly over 480 frames.

## Save system

`Scripts/Core/Save`: one versioned save file (`save.json` in the app's private folder) holding
everything the HTML game kept in `dragonflySave` and its `df_*` / `fn_*` keys: level bests,
defeated bosses, secret-world keys, story scenes seen, moths, gems, feathers, Moth Bank, boosts,
skins, daily rewards, milestones, festival, settings (now including sound, music, haptics),
stats, achievements, top-10 scores, and lives that refill one every 20 minutes up to 3.
Writes go to a temp file and keep `save.bak`, so a crash never loses the save. It saves when the
app goes to the background or quits, and at the end of every level. Storage sits behind
`ISaveStorage` so iCloud / Google Play Games (and console saves) can plug in later. Purchases in
the save are only a cache; store receipts are the truth. HTML dev cheats are not carried over.
The test levels bank their moths and show "Saved moths" in the HUD.

## Re-running the exporter

Needs Node 18 or newer.

    cd unity/Tools/exporter
    npm install
    npx playwright install chromium
    npm run export

The export is repeatable: same index8.html in, same files out.

## Git

`unity/.gitignore` keeps Unity's generated folders (Library, Temp, Logs,
UserSettings, builds) out of Git. Always commit `.meta` files.

## Characters

`Assets/FlexNyx/Art/Characters` holds the Blender-made Flex and Nyx (see `Tools/art/README.md`).
On import, `Editor/Characters/CharacterImport.cs` sets legacy animation, names the clips, builds URP Lit
materials from `CharacterMaterials.json`, and links both models in `Resources/CharacterModels.asset`.
The three test levels use them through `CharacterRig` (Flex rides Nyx in the flying levels) and fall back
to simple shapes if the models are missing.
