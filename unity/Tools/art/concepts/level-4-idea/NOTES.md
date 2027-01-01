# Level 4: pictures and Heru's riding model (planning chat, Dec 31, 2026)
Plan: project page `claude/level-4-plan.md`. **Don't build the level before it stands on the list in `overnight-dec-31.md`.** Drawn and checked in Blender only, not in Unity.
Pictures: `flex-meets-heru.jpg`, `forest-comes-down.jpg` (the look), `heru-moves.jpg` (the real model).

**`Characters/HeruLite.fbx`**, made by `Tools/art/rig_heru.py`: same look as MysticFoxLite, 15,000 triangles, stands evenly on four paws, colours from the same `NightPalette.bytes`. The open world keeps MysticFoxLite.
- **Size:** 2.65 times when Flex rides him. **Flex sits on the bone `seat`:** clip Ride, his own size 1.12 in the world (0.4226 in Heru's own measure).
- **Loop:** Idle, Walk, Gallop (16 frames), Dash (12), Duck (16), Scared (14), Air (24), Trapped (48), BowStay (64). **Once:** Jump (14, leaves the ground at 5, goes on into Air), Land (12), Skid (22), Hit (24, rears up, Flex falls off at 7), SideStep (20, move him 0.8 m sideways in code), Sniff (60, holds still from 32: the look into his eye), Bow (40, then BowStay), Rise (24), LookBack (60).
- For the memory in the opening: **LieDown** (40, once), then **Curl** (96, loop): he lies curled round something small on his right side, tails in front.
- One stride of Gallop is about 3.3 m on the ground at that size; play it faster when he runs faster. For Duck and Dash lean Flex forward 25 to 35 degrees in code.
- `CharacterImport.cs`, `Loops`: add Gallop, Dash, Duck, Scared, Air, Trapped, BowStay, Curl; `isReadable` for Heru.

**The opening, shot by shot:** `opening-1.jpg` to `opening-3.jpg`; single pictures and their scripts in `opening/`. The baby, the roots and the room in the tree are only in these pictures, no game models yet.

## The other models (Dec 31, 9 pm; made by `Tools/art/rig_baby.py`, one picture of colours: `Resources/Realm/WoodPalette.bytes`, shader RealmSuit). Seen in Blender only
Pictures: `baby-and-room.jpg`, `trees-and-roots.jpg`.
- **`Characters/LeafBaby.fbx`**, 8,700 triangles, use him 1.35 times as big. He lies with his head to one side; 0 is on the ground under him. Loop: Cry (40), Hold (48, his hand on the fox), Laugh (32), Sleep (80). Once: Notice (24, stops crying, looks), Reach (26), FallAsleep (40). The bones `cry`, `open`, `sleep` swap his face by size, so scale has to stay in the clips. `Loops` in CharacterImport.cs: add Cry, Hold, Laugh, Sleep.
- **`Realm/HeartRoom`** (18,700) and **`HeartRoots`** (3,900, same place): the glowing room, 23 m wide, open toward the camera; camera about 10 m from the middle, 2.6 m up, 37 degrees. No lines on HeartRoom, no shadow.
- **`RotArch`**, **`RotArchBroken`** (same place, swap when shot), **`RotHook`** (3.9 m): they grow out of the ground by size in code.
- **`WoodTree`, `WoodTreeB`**: healthy trees, 4,100 each: only near the path, far ones need a light copy.
- **`GrayTree`, `GrayTreeB`** stand on **`GrayStump`** at the same spot. To make one fall: put the tree 0.45 m up and turn it about its own 0; the stump stays. **`GrayLog`** (poisoned) and **`MossLog`**: lie across the path, 4.6 m long, 1.2 m high.
- Where they stand for the two shots in the room: numbers in `opening/models_picture.py`.

## Creatures and puzzle pieces (P's yes, Dec 31, 9:20 pm; made by `Tools/art/rig_woods.py`, colours `Resources/Realm/WoodsPalette.bytes`, shader RealmSuit). Seen in Blender only
Look: enemies-1.jpg, enemies-2.jpg, the-old-painting.jpg. Real models in their moves: level-4-creatures.jpg. All of them swap faces by the size of bones, so **scale has to stay in the clips**. Feet or middle at 0, they face Unity +Z like the others.
| Characters/ | Size, triangles | Loop | Once (frame that matters) |
|---|---|---|---|
| ShadowMoth | 2.8 m wide, use 0.4 to 0.6; 5,600 | Fly (14), Cling (40, sits on Heru) | Burn (18, blown off) |
| RolyBeetle | 1.9 m long, use 0.7; 3,000 | Walk (16), Dizzy (40, on his back) | CurlUp (12, then show Realm/BeetleBall, 1 m, and roll it) |
| WoodOwlet | 1 m; 4,000 | Idle, Hop (18), GeraldHop, Flail (10, upside down in the air), Dizzy | Push (22, the acorn goes at 13), Fall (24, Gerald loses his balance), Hit (20) |
| JungleMonkey | 1.4 m, sits, 0 = the branch; 6,400 | Idle, OopsStay, Hang (on his tail, head down) | Throw (28, leaves the bone `hand` at 15), Oops (40), Hit (24, then Hang) |
| RotHand | 3 m out of the ground; 4,000 | Wave | Rise (16), Grab (32, closes at 11), Sink (16), Hit (18). Show the red glow on the ground 1.5 s before Rise |
| SneezeShroom | 2.7 m; 5,000 | Sleep, Tickle (40), Ahh (48, play once) | Sneeze (34, the blast goes at 9 toward +Z) |
Realm/: BeetleBall, WoodAcorn (1 m), JungleFruit, JungleBanana, SleepFlower (shut) and WakeFlower (open, 2 m wide, stand on it at 1.2 m), MoonGate (way through 2.6 m wide), MoonGateLeaf (hinge at 0; second one turned by 180), OldPainting (8.4 x 6.8 m, flat, no lines).
`Loops` in CharacterImport.cs: add Cling, Hop, GeraldHop, Flail, OopsStay, Hang, Wave, Sleep, Tickle (Fly, Walk, Idle, Dizzy are there).

## Music (P: "Song is perfect", 9:20 pm)
`Resources/Music/HeruStarlight.ogg` (93.7 s, loops): the whole level until the owl comes. `HeruRun.ogg` (51.9 s, loops): the falling forest, same tune, fast, big drums. Both from `Tools/audio/heru.py`.

## Heru's story (P's idea, 9:24 pm; pictures herus-story-1/2.jpg)
The figures of light are the normal models in one gold colour. The Great Owl: `Tools/art/rig_owl.py`.
