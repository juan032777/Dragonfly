# Level 5 and La Misteriosa: models (P's yes to the pictures: Dec 31, 2026, 10:03 pm)
Plan: project page `claude/level-5-plan.md`; the fight in detail: `claude/great-owl-plan.md`. Look: level-5-1/2.jpg, boss-1 to boss-4.jpg. Real models: level-5-models-1/2.jpg. **Seen in Blender only, not in Unity.** Shader RealmSuit for all.

**Two pictures of colours for the same meshes.** Sick: `CeibahPalette`, healed: `CeibahPaletteBloom`. The owl: `OwlPalette` (red), free: `OwlPaletteFree` (gold). Fade from one to the other when she is free: that is the whole blooming.

## Characters/ (scale has to stay in the clips; face Unity +Z)
| Name | Size, triangles | Loop | Once (frame that matters) |
|---|---|---|---|
| GreatOwlLite (`owl_lite.py`) | 11 m high, 24,000 | Idle (80), Cloak (80, wings round herself in the dark), Gust (32, the wind leaves at 12 and 28), Stunned (64), Fly (32), Glide, Dive (24), Fall (48), Calm (120), Watch (120, free, looks down at him) | Screech (50), Shoot (40, feathers leave at 18), Stomp (44, lands at 25), CloakBlink (30, shut 5 to 9), Almost (100, her wing comes toward him, stops at 34 to 58, goes back) |
| HeartglowLite | 1.5 m, 1,200 | Still | bones clamp1, clamp2, clamp3: set one to size 0 when it breaks and throw a Realm/ClampPiece |
| OwlEyes (`rig_ceibah.py`) | 3.2 m wide, 2,200, no lines, no shadow | Stare (90) | Open (26), Blink (24), Shut (7), Strike (20, 16 frames of warning). Lids are #0c1024: the dark has to be that colour. **Only the real pair plays Blink** |
| CeibahHand | 9.4 m branch from 0 to one side, 3,800 | Still (96), Hold (96) | Catch (32, he lands at 5), LetGo (40). Flex sits on the bone `seat`. In Hold he sits in the cup, see the picture |
| CeibahDoor | 4 m wide, 5.4 m high, on the trunk, 1,800 | Shut, Wide | Open (48), Close (24). White light inside, then cut to HeartRoom |
GreatOwlLite replaces GreatOwl for the game. In `rig_owl.py` a blink opens her eyes wider (wrong turn of the lids); `owl_lite.py` puts it right.

## Realm/
CeibahTrunk (10 m thick, 10 m high, pieces fit on each other) on CeibahFoot (its top is at 7 m); CeibahRed (veins, same place as a trunk piece); CeibahBranch (stand on it at 0 from 1 to 6 m; the middle of the trunk is 4.4 m behind its 0); CeibahCrown, CeibahCrownB (use about 1.7); AncientTree, AncientTreeB (hide behind them in the wind); CeibahWall (12 x 10 m) with Bark2, Bark3, Bark5, Bark8, BarkDrawing laid on it (their 0 on the front of the bark); CeibahGold (grow it from 0 where his hand is, no lines); LeafBed with OwlFeatherOld stuck in it; NestFloor (30 m), NestRim, NestRoot (hide from the gust); OwlFeather (2.2 m, point down at 0), ClampPiece.
From level 4: HeartRoom, HeartRoots, WoodOwlet, RotArch, RotHand.
For the phone: NestFloor 7,800 and CeibahFoot 7,700 triangles, one each. Trunk pieces 3,200.
`Loops` in CharacterImport.cs: add Cloak, Gust, Stunned, Glide, Dive, Fall, Calm, Watch, Stare, Hold, Wide, Still if they aren't there.

## Music and his heartbeat (made by `Tools/audio/ceibah.py`; measured, not heard by Claude)
- `Resources/Music/CeibahClimb.ogg` (112 s, loops): the climb. Harp and a woman's humming: it is her. Begin with the warm bark; the Ancient Forest before it only has wind. 60 beats a minute, no heartbeat in it.
- `Resources/Sfx/FlexHeart.wav`: ONE beat (lub-dub, exactly 1 s). **It is Flex's own heart (P, 10:14 pm).** Calm: once a second, started with the song, so it is in time. Danger: every 0.5 to 0.6 s. In the branch and in the little bed: every 1.3 s, and soft. The gold light in the bark (CeibahGold) gets brighter with each beat.
- `Resources/Music/Misteriosa.ogg` (88.4 s, loops): the fight. Her humming tune from the climb comes in at 12.6 s and again at 50.5 s, each time 12.6 s long (P: that is the best part, it came too late before).
- Her voice ("???"): lines are in the plan; gold letters, only Flex hears her.
