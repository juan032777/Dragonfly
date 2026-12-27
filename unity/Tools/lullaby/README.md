# Hum your own lullaby
- `lullaby.js`: the whole thing without a screen. Microphone, humming to notes, tidying into a key and a steady pulse, tapped tunes, music box. Pure JavaScript, nothing is sent or kept: the recording is in memory only.
- `index.html`: the screen (start, hum, result, tap). Online for testing at flexnyx-test1/hum/.
- `Lullaby.jslib`: shows that screen over the Unity web game and returns the tune. NOT tried in Unity yet.
- Checked: `humtest` with 14 made-up hummed tunes (off key, wobbly, noisy, joined up): every note right. The page was run in Chrome with a pretend microphone. NOT checked on an iPhone by Claude; P tests that.
- Dec 27: on P's iPhone the original was silent and humming never opened, although the mic was on. The page waited for Web Audio, which never started there (the exact reason isn't proven). Now the tune plays as a sound file, and a second recorder (MediaRecorder) catches the hum if Web Audio doesn't start. Checked in Chrome with Web Audio blocked on purpose: both work. When these two files change, copy them to `hum/` on the test site too; no Unity build is needed.

## The tune, as saved
`{"v":1,"own":true,"split":7,"notes":[[midi,start,length],...]}` seconds, home note D (same key as the game's music), 3 to 24 notes. `split`: Nyx's half is notes 0 to split-1, the player's half is the rest. The original is `Lullaby.ORIGINAL`.

## In the game
- Right after New Game and the difficulty: `Lullaby_Open`. Save the JSON in the save slot. Change it later in Settings.
- Play it with one music box sample (`musicbox` in Tools/audio/music.py) pitched per note; for the siren and the mother, `line` in Tools/audio/siren_song.py shows the voice.
- Use it wherever the Lullaby plays alone: the mother, the siren, Nyx at the window, the shell. The big music tracks keep the original.
- An app (not web) later needs the same steps in C# with Unity's Microphone; `lullaby.js` is short enough to copy line by line.
