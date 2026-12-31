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
