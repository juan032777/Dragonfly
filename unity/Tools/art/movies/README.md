# The movies: every camera and character move
One JSON for each film in `Tools/art/concepts/story-movies/`. **Copy these numbers; don't restage by eye.** All in Unity metres: x right, y up, z forward, all sizes as in the films. 24 rows a second.

- `camera[frame]` = [px,py,pz, fx,fy,fz, ux,uy,uz, vertical field of view]. `f` = where it looks, `u` = its up. A jump of over about 1 m between two rows is a cut: don't blend across it. The films are 4:5. On an upright phone keep the view as wide as in the film; sideways, keep it as tall.
- `focus[frame]` = distance that is sharp.
- `actors.<name>` = rows of [frame, px,py,pz, nose x,y,z, back x,y,z, size, clip, seconds into the clip]. `nose` = where it faces. Missing rows = not on screen. `kid0-2` are Nyx's brothers and sisters, `mom` her mother: the same dragonfly in other colours (`story_kit.py`). The newborns (the kids, and `nyx` in films 02, 06, 07 and 08) also have bigger heads and eyes and smaller wings and tails: `Baby` in `preview/movies/mv2.py` has the amounts.
- `heartglows` = rows of [frame, x,y,z, size, which (0 Earth green, 1 Fire orange, 2 Water blue, 3 Wind white, 4 Space violet), alive 0-1]: every loose light. Look: `concepts/heartglows/` and the project doc `heartglow-look.md`.
- `sockets` = [frame, five numbers 0-1]: how brightly `Flex_gem0` to `Flex_gem4` in his chest shine, same order. A row counts until the next one. `null` = Flex not on screen.
- `egg` = [frame, [place, size, shell step 0-3, inner glow, tilt], [Nyx's clip, seconds, how far she's out] or null, eyes shut 0-1]. Shell step 0 whole, 1 a small hole and one eye, 2 more gone, 3 open. Hide everything of Nyx that would stick through the shell.
- `light` (sun, rim, fill: direction it comes from, colour), `lamps` (place, colour, reach; every 12 frames), `subtitles` (seconds).
- Between rows, blend position and turning in a straight line; never step at 24 a second.

## Models
- `FlexMovie.fbx`: Bed, Stir, SitUp, Stand, Hum, Shrug, Grab, Table, RideW. `FlexMovie2.fbx`: Walk (loops), Guard (both arms over the lights), Promise (hand on his heart), Touch (feels the empty sockets). `FlexGoodbye.fbx`: A (climbing in and getting hit), C (in the cockpit). `NyxMovie.fbx`: Hover, Look, Talk, Sing, Sad, Shock, Doze, Fly, Dive. Same rigs as the game's Flex and Nyx, so the player's skin still fits. Every clip name in the JSON that isn't here is already in the game's own models.
- Bolt: `Tools/art/rig_bolt.py`. The egg: `story_kit.py`.
- `sets/`: forest (nest clearing), lab + bars (the energy bars, hidden once they break), hall, goodbye (hangar, hull, hood, cockpit, throttle, doors), falls, room (Flex's window, the year), window (his room at night), nest_shut and nest_open (the Great Owl). Colours are plain materials; put them on the game's palette. They sit where the JSON expects them, at 0,0,0. The forest stream (the ambush, and where Flex's light is taken) has no set file: use the game's own stream; its shape is in `preview/movies/stream.py`. Where the game already has the same place (the Great Owl's nest, the waterfall), use the game's.
- Made in Blender and by script. NOT opened in Unity yet.

## Effects, sound, timing
Read the film's own script in `Tools/art/preview/movies/`: p1 to p9 are films 01 to 09, fa2 and fb2 the Great Owl before and after. `mv2.py` (on top of `mv.py`) is the drawing engine, `hgl.py` the Heartglows, `ck.py` the cockpit and escape ship, `stream.py` the stream. `sounds2.py` says which game sound plays at which second. The other scripts are older parts these still use. All sound stops at about 36 s of film 06, until 42 s, on purpose.

## Two things the set files don't show
- `Set_window` (his room at night) also needs the round window from the year scene above the bed, a back wall and a shelf: `ROUND` and `BACK` in `preview/movies/f10.py`.
- The siren in film 08 is only a dark shape with glowing eyes: her colours at 20%, eyes at 50% with a soft glow. Her full colours stay hidden until later in the story.
