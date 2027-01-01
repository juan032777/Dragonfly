using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Text bubbles, and the plants that talk. About one in every area glows softly and rustles. Only Nyx can hear them; Flex doesn't believe a word.
    /// What they say goes into the Clues tab: always a place described, never the exact spot. Stuck for four minutes, and Nyx gives a clearer hint.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- bubbles

        struct Bubble { public string who, text; }
        readonly Queue<Bubble> talk = new Queue<Bubble>(); Bubble saying; float sayT, sayLong; bool Talking => sayT > 0f || talk.Count > 0;
        void Say(string who, string text) { if (!quick) talk.Enqueue(new Bubble { who = who, text = text }); }
        void Hush() { talk.Clear(); sayT = 0f; }
        void StepTalk(float dt)
        {
            if (sayT > 0f) { sayT -= dt; if (input.TalkPressed && glance <= 0f && scene <= 0f && sayLong - sayT > 0.25f) sayT = 0f; } if (sayT > 0f || talk.Count == 0) return;
            saying = talk.Dequeue(); sayT = sayLong = Mathf.Max(2.2f, 1.3f + saying.text.Length * 0.052f); fx.Play(saying.who == "Nyx" ? "Moth" : saying.who == "Heru" || saying.who == "???" ? "Hum" : "Pop", 0.35f, 0.15f); if (saying.who == "Nyx") nyxRig?.Face("Happy", 1.2f);
        }
        Rect TalkBox { get { float w = Mathf.Min(W - 28f, 440f); note.fontSize = 16; float h = note.CalcHeight(new GUIContent(saying.text ?? ""), w - 32f) + 36f; return new Rect((W - w) * 0.5f, Wide ? Top + 62f : H * 0.215f, w, h); } }
        /// <summary>Heru speaks in Flex's head: gold letters, no bubble.</summary>
        void HeruWords()
        {
            var r = TalkBox; float a = Mathf.Clamp01(Mathf.Min(sayT, sayLong - sayT) * 4f); Box(new Rect(r.x - 4f, r.y - 2f, r.width + 8f, r.height + 10f), new Color(0.05f, 0.04f, 0.14f, 0.62f * a), 18f); words.fontSize = 13; words.alignment = TextAnchor.MiddleCenter; words.wordWrap = false; Plain(new Rect(r.x, r.y + 2f, r.width, 20f), saying.who == "???" ? "???" : "HERU", words, new Color(1f, 0.78f, 0.36f, 0.85f * a)); int was = big.fontSize; bool wrap = big.wordWrap; big.fontSize = 18; big.wordWrap = true; Label(new Rect(r.x + 10f, r.y + 20f, r.width - 20f, r.height - 14f), saying.text, big, new Color(1f, 0.86f, 0.45f), a); big.fontSize = was; big.wordWrap = wrap;
        }
        void TalkHud()
        {
            if (sayT <= 0f) return; if (saying.who == "Heru" || saying.who == "???") { HeruWords(); return; } var r = TalkBox; float a = Mathf.Clamp01(Mathf.Min(sayT, sayLong - sayT) * 6f); Color c = saying.who == "Nyx" ? new Color(0.62f, 0.42f, 0.95f) : saying.who == "Flex" ? new Color(0.2f, 0.62f, 0.36f) : new Color(0.72f, 0.48f, 0.2f);
            Box(new Rect(r.x - 2f, r.y - 2f, r.width + 4f, r.height + 4f), new Color(c.r, c.g, c.b, 0.95f * a), 16f); Box(r, new Color(0.97f, 0.97f, 0.92f, 0.97f * a), 14f); words.fontSize = 14; words.alignment = TextAnchor.MiddleCenter; words.wordWrap = false; float tw = words.CalcSize(new GUIContent(saying.who)).x + 24f; Box(new Rect(r.x + 14f, r.y - 13f, tw, 25f), new Color(c.r, c.g, c.b, a)); Plain(new Rect(r.x + 14f, r.y - 13f, tw, 25f), saying.who, words, new Color(1f, 1f, 1f, a)); words.wordWrap = true;
            note.fontSize = 16; Plain(new Rect(r.x + 16f, r.y + 18f, r.width - 32f, r.height - 22f), saying.text, note, new Color(0.08f, 0.12f, 0.16f, a));
        }

        // ---------------------------------------------------------------- clues

        class Clue { public string who, where, text; public int goal, good; public bool nyx; public string[] lines; }
        /// <summary>0-10 = the talking plants in the order of map.talkers; 11-15 = Nyx's own hints for each objective (saved as bits 16-20). lines: "who|words".</summary>
        static readonly Clue[] Clues =
        {
            new Clue { who = "Grumpy stump", where = "Mossy Trail", goal = 1, good = 1, text = "Something heavy fell out of the sky and rolled into the cave northwest of the frog village, past the giant purple mushrooms.", lines = new[] { "Nyx|Shh. That stump is talking.", "Grumpy stump|Hmph. Something heavy fell out of the sky, right in my nap. Rolled into the cave northwest of the village, past the giant purple mushrooms.", "Grumpy stump|Did it say sorry? It did not.", "Flex|You're talking to a stump, Nyx." } },
            new Clue { who = "Gossiping bush", where = "Frog Bog", goal = 2, good = 1, text = "One frog went to Crab Cove, east of the bog, to sing for the crabs. He's locked up by the blue pool, where red lamps burn.", lines = new[] { "Gossiping bush|Ooh, did you hear? One of the frogs went to Crab Cove to sing for the crabs. The crabs did NOT clap.", "Gossiping bush|And now he's locked up by the blue pool, where the red lamps burn. You didn't hear it from me!", "Nyx|She says a frog is in trouble in Crab Cove, east of here.", "Flex|She's a bush." } },
            new Clue { who = "Three mushrooms", where = "Glowshroom Caves", goal = 1, good = 2, text = "It's dark in the cave, but the mushrooms light up when you shoot them. Three lights at the same time open the round door.", lines = new[] { "Three mushrooms|It's dark in the cave...", "Three mushrooms|...so shoot our cousins...", "Three mushrooms|...and they light up! Three lights at the same time...", "Three mushrooms|...open the round door!", "Flex|You want me to shoot mushrooms because mushrooms said so?", "Nyx|Yes." } },
            new Clue { who = "Sleepy flower", where = "Enchanted Forest", goal = 0, good = 1, text = "Four camps with green lights feed the bubble around the ship. The nearest one is just northeast of the frog village.", lines = new[] { "Sleepy flower|Mmh... the ship up there wears a bubble. Four green lights feed it, one in each camp...", "Sleepy flower|...put them out... and it pops... zzz.", "Nyx|Four camps feed the shield. Did you get that?", "Flex|I got that you're nodding at a flower." } },
            new Clue { who = "Nosy bush", where = "Jungle Canopy", goal = 0, good = 2, text = "The biggest camp is inside the castle in the vines. One of them carries a wall. Go around him, or let Nyx pull it away.", lines = new[] { "Nosy bush|Psst! I see EVERYTHING from here. The biggest camp is inside the castle. One of them carries a whole wall!", "Nosy bush|Can't walk through him. You have to go around.", "Nyx|Or I just pull his wall away.", "Flex|Now that is a good plan. Whose was it?" } },
            new Clue { who = "Windy old tree", where = "Giant Tree Climb", goal = 3, good = 1, text = "The sky race starts in the air above the tallest orange and gold trees, east of here. The winner gets a feather from the wind.", lines = new[] { "Windy old tree|Up in the wind there is a race. It starts in the air, above the tallest orange and gold trees, east of here.", "Windy old tree|Fly through every ring. The wind gives the winner one of its feathers. I'd enter, but... roots.", "Flex|Did that tree just wave?", "Nyx|It was the wind. Mostly." } },
            new Clue { who = "Very slow tree", where = "Ancient Forest", goal = 2, good = 1, text = "A small frog is caught in the alien camp in the Ancient Forest, under the green light northwest of the slow tree.", lines = new[] { "Very slow tree|A... small... frog...", "Very slow tree|...is in... the tin men's... camp...", "Flex|Is it done yet?", "Very slow tree|...north... west... of... me.", "Nyx|There. That wasn't so long." } },
            new Clue { who = "Shy bush", where = "Tropical Beach", goal = 2, good = 1, text = "A frog is buried in the sand near the red umbrella. Listen for the heap that croaks. The others pinch.", lines = new[] { "Shy bush|Um. Sorry. There's a frog buried in the sand. Near the red umbrella.", "Shy bush|One of the heaps croaks. The other ones... pinch. Sorry.", "Flex|What did it say?", "Nyx|Listen to the sand.", "Flex|Of course it did." } },
            new Clue { who = "Proud flower", where = "Crab Cove", goal = 2, good = 2, text = "Three red lamps stand around the pool in Crab Cove. Put all three out before the first one wakes again. From the air it's easy.", lines = new[] { "Proud flower|Those three ugly red lamps around my pool? They hold the cage shut.", "Proud flower|Put out all three before the first one wakes up again. On foot you'll never make it. From the air, darling, it's easy.", "Flex|I'm not taking orders from a daisy.", "Nyx|She heard that." } },
            new Clue { who = "The Old Tree", where = "the hill in the lake", goal = 4, good = 1, text = "The ship hangs over the meadow east of the frog village. When its shield is gone, a strong beam can pull it down there.", lines = new[] { "The Old Tree|The ship hangs over the meadow east of the frog village. It took every moth we had.", "The Old Tree|When the bubble is gone, pull it down. And do not let go.", "The Old Tree|Also, this hill snores. Nobody ever believes me.", "Flex|Hills don't snore.", "Nyx|And trees don't talk?" } },
            new Clue { who = "Cloud flower", where = "Treetop Sky Race", goal = -1, good = 0, text = "\"Why did the frog fall off the island? It was a long hop.\" (Not a clue. Nyx is still laughing.)", lines = new[] { "Cloud flower|Why did the frog fall off the island?", "Cloud flower|It was a long hop!", "Nyx|Ha! ... You had to be there.", "Flex|I AM here. I heard wind." } },
            new Clue { who = "Nyx", where = "", goal = 0, good = 3, nyx = true, text = "I can see the green lights. One is just northeast of the frog village, one on the beach in the west, one in the castle in the northeast, and one in the orange forest in the north." },
            new Clue { who = "Nyx", where = "", goal = 1, good = 3, nyx = true, text = "The cave mouth is at the foot of the big green hill in the west, at the end of the path from the village. Follow the compass and land in front of it." },
            new Clue { who = "Nyx", where = "", goal = 2, good = 3, nyx = true, text = "I hear croaking in three places: the camp in the orange forest, the sand by the red umbrella on the beach, and the pool in Crab Cove." },
            new Clue { who = "Nyx", where = "", goal = 3, good = 3, nyx = true, text = "Call me, fly up high over the orange forest, and go through the ring that says GO. Hold BOOST the whole way." },
            new Clue { who = "Nyx", where = "", goal = 4, good = 3, nyx = true, text = "Fly right up to the ship, hold the BEAM button and stay close until it's on the ground. Then walk up the ramp." },
        };
        const int Plants = 11; static int Bit(int i) => 1 << (i < Plants ? i : i - Plants + 16);
        bool Knows(int i) => (save.clues & Bit(i)) != 0;
        string BestClue(int g) { string s = FirstClue[g]; int best = 0; for (int i = 0; i < Clues.Length; i++) if (Clues[i].goal == g && Knows(i) && Clues[i].good > best && !(g == Frogs && FrogClueDone(i))) { best = Clues[i].good; s = Clues[i].text; } return s; }
        /// <summary>A clue about a frog who is already home is no use any more.</summary>
        bool FrogClueDone(int i) => i == 6 && (save.frogs & 1) != 0 || i == 7 && (save.frogs & 2) != 0 || (i == 1 || i == 8) && (save.frogs & 4) != 0;
        void NyxHint(int g) { var c = Clues[Plants + g]; Say("Nyx", c.text); save.clues |= Bit(Plants + g); lastClues = save.clues; GameState.MarkDirty(); Toast("New clue"); }

        // ---------------------------------------------------------------- the plants

        class Talker { public int i; public Vector3 pos; public Transform view; public Renderer glow; public float t, yaw, near, hide, duck; public bool told, busy; }
        readonly List<Talker> talkers = new List<Talker>(); int talkTour;
        void SetUpTalkers()
        {
            if (map.talkers == null) return; for (int i = 0; i < map.talkers.Length; i++)
            {
                var p = map.talkers[i]; var at = new Vector3(p.x, 0f, p.z); at.y = p.y > 0f ? solids.Floor(p.x, p.z, p.y) : land.Height(p.x, p.z); var v = new GameObject("Talking " + p.name).transform; v.SetParent(transform, false); v.position = at; Part(i == 7 ? "TalkShy" : i == 4 ? "TalkNosy" : i == 3 ? "TalkSleepy" : "Talk" + p.name, v, Vector3.zero);
                var t = new Talker { i = i, pos = at, view = v, t = i * 1.7f, glow = fx.Glow(v, new Color(0.6f, 1f, 0.5f) * 0.4f, 5f) }; t.glow.transform.localPosition = Vector3.up * (p.name == "Tree" ? 3f : 1.2f); talkers.Add(t);
            }
        }

        void StepTalkers(float dt)
        {
            Vector3 me = Me; bool foot = mode == Mode.Walk;
            foreach (var t in talkers)
            {
                float d = Vector3.Distance(t.pos, me); bool on = d < 130f; if (t.view.gameObject.activeSelf != on) t.view.gameObject.SetActive(on); if (!on) { if (t.busy) Hush(); t.busy = false; continue; } t.t += dt; bool dozes = t.i == OldTree && !Night, fresh = !Knows(t.i) && !dozes, speaking = t.busy && Talking && saying.who == Clues[t.i].who;
                // It turns to look at you, sways, and shivers its leaves; while it speaks it bounces.
                float want = d < 26f ? Bearing(t.pos, me) + 180f : 0f; t.yaw = Mathf.MoveTowardsAngle(t.yaw, want, 90f * dt); float shiver = fresh && Mathf.Repeat(t.t, 3.6f) < 0.7f ? Mathf.Sin(t.t * 46f) * 2.6f : 0f, bob = speaking ? 0.05f * Mathf.Abs(Mathf.Sin(t.t * 9f)) : 0.012f * Mathf.Sin(t.t * 1.6f); t.view.rotation = Quaternion.Euler(shiver * 0.5f, t.yaw, shiver + Mathf.Sin(t.t * 1.1f) * 1.4f); t.view.localScale = new Vector3(1f - bob, 1f + bob * 1.6f, 1f - bob);
                if (t.i == 7)
                {
                    // The shy one ducks when somebody comes close, waits a moment and peeks out again.
                    if (d < 8f && foot) t.hide += dt; else if (d > 11f) t.hide = 0f; float low = speaking ? 0.12f : t.hide <= 0f ? 0f : t.hide < 1.3f ? 1f : 0.38f + 0.14f * Mathf.Sin(t.t * 1.3f); if (t.hide > 0f && t.hide <= dt) fx.Play("Wind", 0.4f, 0.4f); t.duck = Mathf.MoveTowards(t.duck, low, dt * (low > t.duck ? 5f : 1.4f)); t.view.localScale = Vector3.Scale(t.view.localScale, new Vector3(1f + 0.10f * t.duck, 1f - 0.42f * t.duck, 1f + 0.10f * t.duck)); t.view.position = t.pos + Vector3.down * 0.42f * t.duck;
                }
                t.glow.enabled = fresh; if (fresh) { t.glow.transform.rotation = cam.transform.rotation; LevelFx.SetGlow(t.glow, new Color(0.6f, 1f, 0.5f) * (0.42f + 0.2f * Mathf.Sin(t.t * 2f))); if ((int)(t.t * 1.4f) != (int)((t.t - dt) * 1.4f)) fx.Mote(t.pos + new Vector3(Random.Range(-1.3f, 1.3f), Random.Range(0.4f, 2f), Random.Range(-1.3f, 1.3f)), Vector3.up * 0.7f, new Color(0.7f, 1f, 0.5f), 0.32f, 1.6f); if (d < 22f && Mathf.Repeat(t.t, 3.6f) < dt) fx.Play("Wind", 0.22f, 0.3f); }
                if (d > 14f) { if (t.busy && Talking && !Racing) Hush(); t.busy = false; } if (!foot) { if (fresh && mode == Mode.Fly && d < 24f && !t.told && !Racing && toastT <= 0f) { t.told = true; Toast("Nyx hears something whispering. Land to listen"); } continue; }
                // The first time it starts by itself; after that there's the TALK button (RealmTalkTo.cs).
                if (d > NearOf(t) || t.busy || Talking || fightT > 0f || drop == DropState.Warn || drop == DropState.Fight || !fresh && !dozes && save.plantMet) continue; PlantTalks(t);
            }
            StepThing(me);
        }
        int PlantClues { get { int n = 0; for (int i = 0; i < Plants; i++) if (Clues[i].goal >= 0 && Knows(i)) n++; return n; } }
        void TalkSigns(Vector3 me, float w, float h) { foreach (var t in talkers) { float d = Vector3.Distance(t.pos, me); if (TalkBubble(t, d, w, h) || Knows(t.i) || t.i == OldTree && !Night) continue; if (d < 55f && d > 7f) TouchSign(t.pos + Vector3.up * 2.4f, me, new Color(0.45f, 0.75f, 0.35f, 0.95f), 5, w, h); } }
    }
}
