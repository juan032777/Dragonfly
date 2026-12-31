# The tropical beach of level 2: look and game models (planning chat, Dec 31, 2026)
**P's yes: 2:02 pm.** What to do with them: project page `claude/level-2-remake.md`, first part. Made by `Tools/art/rig_duck.py`. Checked in Blender only, not in Unity. One picture for all: `Resources/Realm/DuckPalette.bytes`, shader `RealmSuit`.
Pictures: `tropical-beach.jpg` (the look), `duck-troopers.jpg`, `duck-moves.jpg` and `beach-things.jpg` (the real game models).

| File | What | Triangles |
|---|---|---|
| `Characters/DuckTrooper.fbx`, `DuckCaptain.fbx` | 1.45 m tall, feet at 0; the captain has a red feather, same bones and clips | 5,900 / 6,100 |
| `Realm/DuckChuteRed`, `Yellow`, `Teal` | parachute, 0 = the duck's feet; put it at the same place as the duck while he plays Float | 1,300 |
| `Realm/BeachCoconut` | 0.4 m, middle at 0 | 510 |
| `Realm/CoconutPalm` | 7.2 m, leans a little; top at 1.5 / 7.2 m | 2,650 |
| `Realm/CoconutPalmLean` | leans over the path, top 4.2 m to the side and 6.4 m up | 2,860 |
| `Realm/PineapplePlant`, `PineappleOpen`, `PineappleTop` | 1.7 m; when it pops: swap Plant for Open and let Top fly from 1.26 m up | 2,830 / 2,450 / 910 |

The palms have no coconuts on them: hang `BeachCoconut` about 0.35 m under the top, so that the same ones can fall.

**Clips.** Loop: Idle, March (24 frames), Float, Dizzy (sits, X eyes). Once: Land (20), Shoot (44; the coconut leaves at **30**), PickUp (34; he has it from **18**), Throw (28; leaves at **14**; starts where PickUp ends), Bump (20; somebody ran into him), Bonk (26; hit on the head, ends where Dizzy starts).
**The coconut in his hands:** a `BeachCoconut` on the bone `coco` (it has no picture of its own): size 0.75 in Idle, March and Shoot, 1.0 in PickUp and Throw. Take it off at the frame above and let it fly. The slingshot is part of the duck; its bones `sling` and `pouch` move by themselves and it goes to his belt when he needs both hands.
**In `CharacterImport.cs`:** `Loops` needs March, Float, Dizzy; `isReadable` for Duck if they get the ink line. Bones `look` and `xeyes` change their size to swap the eyes, so scale must stay in the clips.
