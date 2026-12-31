# Flex J on Nyx: three fixes P asked for (Dec 31)
`rig_flex_j_ride_fix.py` is a copy of the building chat's `rig_flex_j.py` with only these changes. Take them over, then delete the copy.
1. **Hands:** the `ride` pose, `al` and `ar` only. Both fists close round Nyx's feelers where they bend.
2. **Wing dots:** in `nyx()`. The ink layer lay exactly on top of the see-through wing parts. Those parts are now their own object without an ink layer. They are also a little more see-through (.46). In the game: no ink outline on the materials Nyx_wing0-5.
3. **Thinner orange bars:** in `rig_nyx_d.py` (`leadedge` and `stigma`). Nyx's model in the game is not exported again yet.
Picture: `NYX=<folder>/NyxD.fbx python3 rig_flex_j_ride_fix.py out.png ride 1400 1000 64`, after `python3 rig_nyx_d.py <folder>`.
