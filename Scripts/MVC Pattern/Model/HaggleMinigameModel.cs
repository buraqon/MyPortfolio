using System;
using UnityEngine;

namespace HippoLib.MVC
{
    public class HaggleMinigameModel
    {
        public float Position { get; private set; }
        public float PerfectHalfWidth { get; private set; }
        public float FairHalfWidth { get; private set; }
        public float Speed { get; private set; }
        public bool IsRunning { get; private set; }

        private float _timeAccumulator;

        public void Configure(CustomerMood mood, int attemptIndex = 0)
        {
            switch (mood)
            {
                case CustomerMood.Friendly:
                    PerfectHalfWidth = 0.16f;
                    FairHalfWidth = 0.35f;
                    Speed = 1.1f;
                    break;
                case CustomerMood.Neutral:
                    PerfectHalfWidth = 0.10f;
                    FairHalfWidth = 0.26f;
                    Speed = 1.6f;
                    break;
                case CustomerMood.Impatient:
                    PerfectHalfWidth = 0.05f;
                    FairHalfWidth = 0.16f;
                    Speed = 2.3f;
                    break;
                default:
                    PerfectHalfWidth = 0.10f;
                    FairHalfWidth = 0.26f;
                    Speed = 1.6f;
                    break;
            }

            // Each subsequent haggle on the same customer increases speed and shrinks sweet spots
            float speedMultiplier = 1f + (attemptIndex * 0.4f);
            float zoneShrinkMultiplier = Mathf.Max(0.4f, 1f - (attemptIndex * 0.25f));

            Speed *= speedMultiplier;
            PerfectHalfWidth = Mathf.Max(0.025f, PerfectHalfWidth * zoneShrinkMultiplier);
            FairHalfWidth = Mathf.Max(0.08f, FairHalfWidth * zoneShrinkMultiplier);

            Position = 0f;
            _timeAccumulator = 0f;
            IsRunning = true;
        }

        public void Tick(float deltaTime)
        {
            if (!IsRunning) return;

            _timeAccumulator += deltaTime * Speed;
            Position = Mathf.PingPong(_timeAccumulator, 1.0f);
        }

        public HaggleMinigameResult LockIn()
        {
            IsRunning = false;
            float distanceFromCenter = Math.Abs(Position - 0.5f);

            if (distanceFromCenter <= PerfectHalfWidth)
            {
                return HaggleMinigameResult.Perfect;
            }

            if (distanceFromCenter <= FairHalfWidth)
            {
                return HaggleMinigameResult.Fair;
            }

            return HaggleMinigameResult.Fail;
        }
    }
}
