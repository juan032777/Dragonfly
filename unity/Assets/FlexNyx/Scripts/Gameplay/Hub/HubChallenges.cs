using System;
using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Hub
{
    /// <summary>
    /// Short timed goals started from the challenge board by the start pad. Each pays moths the first time.
    /// Moth Dash: collect 10 moths in 90 s. Landmark Tour: fly past 5 different level landmarks in 90 s.
    /// </summary>
    public class HubChallenges
    {
        public class Challenge { public string key, name, goal; public int target, reward; public float seconds; }

        readonly string hubId;
        public readonly List<Challenge> All = new List<Challenge>
        {
            new Challenge { key = "mothdash", name = "Moth Dash", goal = "Collect 10 moths", target = 10, reward = 40, seconds = 90f },
            new Challenge { key = "tour", name = "Landmark Tour", goal = "Fly past 5 different level landmarks", target = 5, reward = 40, seconds = 90f },
        };

        public Challenge Active { get; private set; }
        public int Progress { get; private set; }
        public float TimeLeft { get; private set; }
        public event Action<string> Message;
        readonly HashSet<int> visited = new HashSet<int>();

        public HubChallenges(string hubId) { this.hubId = hubId; }

        public bool Done(Challenge c) => GameState.Data.hub.challengesDone.Contains(hubId + ":" + c.key);

        public void Start(Challenge c)
        {
            Active = c; Progress = 0; TimeLeft = c.seconds; visited.Clear();
            Message?.Invoke($"{c.name}: {c.goal} in {c.seconds:0} s. GO!");
        }

        public void Step(float dt)
        {
            if (Active == null) return;
            TimeLeft -= dt;
            if (TimeLeft <= 0f) { Message?.Invoke($"{Active.name} · out of time ({Progress}/{Active.target})"); Active = null; }
        }

        public void MothCollected() { if (Active != null && Active.key == "mothdash") Add(); }

        public void LandmarkVisited(int index)
        {
            if (Active == null || Active.key != "tour" || !visited.Add(index)) return;
            Add();
        }

        void Add()
        {
            Progress++;
            if (Progress < Active.target) return;
            var c = Active;
            Active = null;
            string key = hubId + ":" + c.key;
            if (!GameState.Data.hub.challengesDone.Contains(key))
            {
                GameState.Data.hub.challengesDone.Add(key);
                GameState.AddMoths(c.reward);
                Message?.Invoke($"{c.name} complete! +{c.reward} moths");
            }
            else Message?.Invoke($"{c.name} complete again!");
            GameState.MarkDirty();
        }
    }
}
