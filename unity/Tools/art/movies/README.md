# The movies: every camera and character move
One JSON for each film in `Tools/art/concepts/story-movies/`. **Copy these numbers; don't restage by eye.** All in Unity metres: x right, y up, z forward, all sizes as in the films. 24 rows a second.

- `camera[frame]` = [px,py,pz, fx,fy,fz, ux,uy,uz, vertical field of view]. `f` = where it looks, `u` = its up. A jump of over about 1 m between two rows is a cut: don't blend across it. `null` = no camera (the drawn last shot of "Goodbye, Bolt"). The films are 4:5. On an upright phone keep the view as wide as in the film; sideways, keep it as tall.
- `focus[frame]` = distance that is sharp.
- `actors.<name>` = rows of [frame, px,py,pz, nose x,y,z, back x,y,z, size, clip, seconds into the clip]. `nose` = where it faces. Missing rows = not on screen. `kid0-2` are Nyx's brothers and sisters, `mom` her mother: the same dragonfly in other colours (`story_kit.py`).
- `heartglows`, `light` (sun, rim, fill: direction it comes from, colour), `lamps` (place, colour, reach; every 12 frames), `subtitles` (seconds).
- Between rows, blend position and turning in a straight line; never step at 24 a second.

## Models
- `FlexMovie.fbx`: Bed, Stir, SitUp, Stand, Hum, Shrug, Grab, Table, RideW. `FlexGoodbye.fbx`: A (climbing in and getting hit), C (in the cockpit). `NyxMovie.fbx`: Hover, Look, Talk, Sing, Sad, Shock, Doze, Fly, Dive. Same rigs as the game's Flex and Nyx, so the player's skin still fits. Every clip name in the JSON that isn't here is already in the game's own models.
- Bolt: `Tools/art/rig_bolt.py`. The egg: `story_kit.py`.
- `sets/`: forest (nest clearing), lab + bars (the energy bars, hidden once they break), hall, goodbye (hangar, hull, hood, cockpit, throttle, doors), falls, room (Flex's window, the year), window (his room at night), nest_shut and nest_open (the Great Owl). Colours are plain materials; put them on the game's palette. They sit where the JSON expects them, at 0,0,0. Where the game already has the same place (the Great Owl's nest, the waterfall), use the game's.
- Made in Blender and by script. NOT opened in Unity yet.

## Effects, sound, timing
Read the film's own script in `Tools/art/preview/movies/` (f1, f2, f3, goodbye = gm, f6, f8, f9, f10, owl before = fa, owl after = fb); `mv.py` is the drawing engine, `sounds.py` says which game sound plays at which second.

## Two things the set files don't show
- `Set_window` (his room at night) also needs the round window from the year scene above the bed, a back wall and a shelf: `ROUND` and `BACK` in `preview/movies/f10.py`.
- The siren in film 07 is only a dark shape with glowing eyes: her colours at 20%, eyes at 50% with a soft glow. Her full colours stay hidden until later in the story.
