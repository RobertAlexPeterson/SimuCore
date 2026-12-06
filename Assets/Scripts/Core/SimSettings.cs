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
        public int physicsStepsPerSecond = 50;

        [Min(1)]
        public int decisionIntervalSteps = 5;

        [Header("Episode Settings")]
        [Min(1)]
        public int maxEpisodeSteps = 1000;

        [Header("Environment")]
        public int randomSeed = 12345;
    }
}

