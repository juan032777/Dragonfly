# The glass tunnel: game models (planning chat, Dec 31, 2026)
Picture: `models-in-clean-colours.jpg` (Blender with the game's cartoon light, not the game). Made by `Tools/art/props_tunnel.py`; the head of that file says what each piece is, where its origin is and how to put it together. Copies for the game: `beach_lite.py`.
- FBX in `Art/Environments/Realm`: TunnelBay, TunnelGlass, TunnelLampsOn / Off / Red, TunnelSideBay, TunnelSideGlass, TunnelDome, DomeGlass, SwitchPost, SwitchLever, SwitchBulbOn / Off, GlassCrack, SeaFloor, SeaStorm, SeaKelp, SeaCoral, SeaCoral2, SeaStone, LeviathanShape, LeviathanEyes, SirenShadow. They still have to go on the prop list (HubProps_realm).
- Colours: `Resources/Realm/TunnelPalette.bytes` with RealmSuit, like BeachPalette. Glass pieces need a see-through material (very pale, about 6 % white).
- Way to +z, 5 m a bay, a bend of up to 5 degrees a bay. Never tried in Unity.
- One bay is about 750 triangles with glass and lamps, the dome 4,500, the Leviathan 3,400.
- LeviathanShape and LeviathanEyes have the same origin: put both about 18 m behind the middle of the dome, y 0; they look to -z. Only the shape and the eyes, as P decided. Eyes first, the shape a moment later, looks best in the picture.
- SirenShadow swims to -x or +x (turn it); about 5 m long; fast, high up, y 8 to 9.

## The shark for the flight at the end, and the dolphins in one tone
Picture: `shark-and-dolphin.jpg`. SharkBody, SharkTail, SharkJaw (`props_tunnel.py` says where the hinges are), same TunnelPalette. About as long as the dolphins, looks to -z. Tail swings sideways (a dolphin's goes up and down): that and the tall fin tell the two apart from far away.
WaveDolphinLite, WaveDolphinBabyLite and PodPalette are made again without the light and dark patches; same bones and clips. GloomBatLite belongs to that palette too, take them together.
