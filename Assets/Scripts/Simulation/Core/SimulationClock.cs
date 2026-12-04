using System;

namespace CoreSiege.Simulation.Core
{
    public class SimulationClock
    {
        public const float FixedStepSeconds = 1f / 30f;
        private const int MaxStepsPerAdvance = 20; // spiral-of-death cap

        private static readonly float[] AllowedSpeeds = { 1f, 2f, 4f };

        private float accumulator;

        public float Speed { get; private set; } = 1f;
        public bool IsPaused { get; private set; } = true;
        public int StepCount { get; private set; }
        public float ElapsedSimulatedTime => StepCount * FixedStepSeconds;

        public event Action<float> OnStep;      // fixed dt, drive combat/movement from here
        public event Action<float> OnSpeedChanged;

        public void SetSpeed(float speed)
        {
            if (Array.IndexOf(AllowedSpeeds, speed) < 0) return;
            Speed = speed;
            OnSpeedChanged?.Invoke(speed);
        }

        public void Start()
        {
            IsPaused = false;
            accumulator = 0f;
            StepCount = 0;
        }

        public void Pause() => IsPaused = true;
        public void Resume() => IsPaused = false;

        // Call once per frame with Time.unscaledDeltaTime
        public void Advance(float realDeltaSeconds)
        {
            if (IsPaused || realDeltaSeconds <= 0f) return;

            accumulator += realDeltaSeconds * Speed;

            int steps = 0;
            while (accumulator >= FixedStepSeconds && steps < MaxStepsPerAdvance)
            {
                accumulator -= FixedStepSeconds;
                StepCount++;
                steps++;
                OnStep?.Invoke(FixedStepSeconds);
                if (IsPaused) break; // a step may end the wave
            }

            if (steps == MaxStepsPerAdvance) accumulator = 0f; // drop backlog after a hitch
        }

        public void Reset()
        {
            accumulator = 0f;
            StepCount = 0;
            IsPaused = true;
            Speed = 1f;
        }
    }
}