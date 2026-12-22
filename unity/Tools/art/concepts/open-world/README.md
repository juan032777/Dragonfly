# The Earth realm (first called The Great Bog): concept pictures and layout

Goes with the project doc `claude/open-world-plan.md`. Concepts, not final art.

- `earth_realm_map.jpg`: the whole realm from above. The areas are named after the finished Earth levels.
- `old_mossback_wakes.jpg`: the finale (approved by P, Dec 22).
- `phone_screen.jpg`: suggested buttons, hearts, lights and map button.
- `bog.py`: the 3D layout those pictures were made from. Useful parts:
  - `P` = centre of each place. **1 unit = 50 m**, x = east, y = north (Unity: x, z).
  - `ht(x, y)` = ground height (same 50 m unit), water at 0. Heights are a sketch; the cliffs are exaggerated.
  - `onpath` = the paths between places.
- Render: `python3 bog.py map out.png 1800 1620 40` (modes `map`, `wake`, `hud`; needs `pip install bpy`), then `post.py`, `label.py` or `hud.py` for the finishing.

## Guns
- `gun_spark_pistol.jpg`, `gun_comet_rifle.jpg`: looks and starting numbers.
- Game models: `Assets/FlexNyx/Art/Environments/Guns` (made by `Tools/art/props_guns.py`; scale, grip and muzzle positions are in its header). Not opened in Unity yet.
- `gun_pose.py`: the arm poses used in the pictures (`aim(bone, point)` turns a Flex_HD bone toward a point).
