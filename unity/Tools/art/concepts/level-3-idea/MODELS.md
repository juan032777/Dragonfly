# Level 3, "Nobody Gets Left Behind": game models (planning chat, Dec 31, 2026)
Made by `Tools/art/rig_heron.py`. Drawn and checked in Blender only, not in Unity. All of them use one picture, `Resources/Realm/HeronPalette.bytes` with `RealmSuit`, one material `HeronPalette`.

| File | What | Triangles |
|---|---|---|
| `Characters/HeronLite.fbx` | the giant heron, 15 m from wingtip to wingtip, middle of the body at 0 | 7,900 |
| `Characters/FrogBabyGreen, Orange, Blue, Pink, Purple.fbx` | the five babies, 0.55 m wide, belly at 0 | 3,600 each |
| `Realm/MosquitoBody`, `MosquitoWing` | 1.1 m long; wing at (0.05, 0.13, 0), mirrored on the other side, beat it in code | 1,200 + 24 |
| `Realm/LogDam`, `DamPeg` | about 29 m wide, 7.6 m high; six pegs in front: x -5.5, 0, 5.5 and y 1.4, 4.2 | 8,200 + 220 |
| `Realm/FrogTongue` | 1 m long along +z, stretch it | 140 |

**Heron clips.** Loop: Fly, Glide, Stuck, Climb, Dive, Chase, Knot, Sad. Once: Stab (40 frames: neck back until 20, out at 24), Hit, Faint. For Stuck (beak in the rock) and Dive tilt the whole bird in code too. Sad = standing on the rock. The baby in his beak hangs on bone `head`.
**Baby clips.** Loop: Sit, Cheer (arms up), Hide (hands over his eyes), Tumble, LeanLeft, LeanRight. Once: Hiccup, Peek, Croak. Only Blue needs Hide and Peek, only Pink Cheer, but all five have everything.
**In `CharacterImport.cs`, `Loops`, add:** Stuck, Climb, Knot, Sad, Cheer, Hide, Tumble, LeanLeft, LeanRight. `isReadable` there also has to be on for Heron and FrogBaby if they get the ink line. The .meta files are copies of the dolphin's with new numbers and no clip list; Unity fills that in.
**On Nyx's back** (metres in her own model size, x = along her body, she faces +x): first baby at x -0.95, then every 0.42 further back, on top of the body (0.36 high there, 0.6 near the end of the tail), size about 0.74, turned a bit to the side so faces show.
Pictures: `nyx-and-the-frogs.jpg` (the look), `babies.jpg`.
