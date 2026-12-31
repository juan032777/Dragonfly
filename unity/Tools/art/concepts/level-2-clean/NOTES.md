# Level 2 in clean colours (planning chat, Dec 31, 2026)
61 models of level 2 are made again: same shapes, sizes, names and palettes; one tone for each surface; rounded normals with sharp edges only where a thing has one.
Nothing in the code has to change for them. Pictures beside this page (drawn in Blender with the game's cartoon light, not in the game).
- **Ink line:** the normals are joined now, so the line along the normal doesn't tear apart any more. That was the reason for the black claws and most likely for the black spike. Look again with these models before changing the shader more.
- **The big shell:** its flame marks are clean stripes now (the points came out as stairs). For P to check.
- **Inside-out faces** are turned (claw tips, thumbs, arms, bucket straps, driftwood arch of the door).
- **Crabs:** cream and red meet in a clean line.

## Please do in RealmBeachLook.cs (the sand is made in code, so it is yours). Not tried by me.
In `BeachGround()`, `One(...)`: no chance (`R()`) in colour and shade, or the sand stays a patchwork.
- cliff: always `cRock`, shade `1.7f`; grass on top: always `cGrass`, shade `2f`
- `m.y < 0.28f`: `cSandWet`; `m.y < 0.60f`: `cSand2`; everything else `cSand`, shade `2f` (no `cWhite` patches)
- The borders wet / dry then follow the triangles. Cleaner: make those rows of `ShoreAcross` follow the height line.
- Other places made in code with `R()` in the colour (castle hill, cave, shaft): the same rule.

## Not changed
WaveTube, WaveMouth, WaveFront, WaveSpray, WaveWeed (moved by code). The open world's trees and houses: later, when P likes the beach.
Off again: `CLEAN = False` in props_wave.py, empty `FLAT` in props_realm.py, then run beach_lite.py.
