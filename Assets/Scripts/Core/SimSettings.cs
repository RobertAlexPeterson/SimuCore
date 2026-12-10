using UnityEngine;

namespace SimCore.Core
{
    [CreateAssetMenu(
        fileName = "SimSettings",
        menuName = "SimCore/Sim Settings"
    )]
    public class SimSettings: ScriptableObject
    {
        [Header("Simulation Timing")]

        [Min(1)]
        public int PhysicsStepsPerSecond = 50;

        [Min(1)]
        public int DecisionIntervalSteps = 5;

        [Range(0.1f, 10f)]
        public float SimSpeed = 1f; // Configurable simulation speed

        [Header("Episode Settings")]

        [Min(1)]
        public int MaxEpisodeSteps = 1000;

        [Header("Environment")]
        public int RandomSeed = 12345;

        public float PhysicsTimeStep => 1f / Mathf.Max(1, PhysicsStepsPerSecond);

        public float DecisionFrequency => (float)PhysicsStepsPerSecond / Mathf.Max(1, DecisionIntervalSteps);

        public double MaxEpisodeDuration => (double)MaxEpisodeSteps / Mathf.Max(1, PhysicsStepsPerSecond);


        // Provides additional protection against invalid serialized values
        private void OnValidate()
        {
            PhysicsStepsPerSecond = Mathf.Max(1, PhysicsStepsPerSecond);

            DecisionIntervalSteps = Mathf.Max(1, DecisionIntervalSteps);

            MaxEpisodeSteps = Mathf.Max(1, MaxEpisodeSteps);

            SimSpeed = Mathf.Clamp(SimSpeed, 0.1f, 10f);
        }
    }
}

