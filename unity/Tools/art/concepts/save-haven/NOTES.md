# Save Haven: game models (planning chat, Dec 31, 2026). P named it; he said "if that's a 10-10 for you then it's yes for me"
Picture: `save-haven.jpg`. Made by `Tools/art/props_house.py` (origins in its head), copies by `beach_lite.py`. Colours: `Resources/Realm/HousePalette.bytes` with RealmSuit, like BeachPalette. Not tried in Unity.
- HouseOut (8,400 triangles: draw the round part only near, or make a far copy), HouseDoor (curtain of light, own soft glow), HouseIn (the room, open to the front and top: camera in front and above, like a doll's house).
- Door 1.5 m wide, 2.2 m high, looks to -z; path stones at z -3.7 to -5.7. The wall is 3 m from the middle: solid ring with a gap at the door.
- In the room (metres, room middle = 0): bed (-1.6, .55), window at the back, shelf (0, 2.6), rug (0, -.55), Nyx's cushion (1.0, -1.55, top .39 high). Gun rack: pegs on the wall left at the back, hang the game's own guns on it (the ones he owns). Mirror: the game's `Mirror` at (2.1, -.55), size .62.
- What it does: step 2 in `claude/safe-houses-and-scope.md`.
