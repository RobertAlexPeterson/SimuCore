using UnityEngine;
using SimCore.Core;


namespace SimCore.Simulation
{
    public class SimClockDebugger : MonoBehaviour
    {
        [SerializeField] private SimClock simClock;

        [SerializeField] private bool logDecisions = true;

        [SerializeField] private bool logPhysicsSteps = false;

        [SerializeField]
        [Min(1)]
        private int logEveryNSteps = 50;

        private void OnEnable()
        {
            if (simClock == null)
            {
                Debug.LogError("SimClock reference is missing.", this);

                return;
            }

            simClock.OnPhysicsStep += HandlePhysicsStep;

            simClock.OnDecisionRequired += HandleDecisionRequired;
        }

        private void OnDisable()
        {
            if (simClock == null)
                return;

            simClock.OnPhysicsStep -= HandlePhysicsStep;

            simClock.OnDecisionRequired -= HandleDecisionRequired;
        }

        private void HandlePhysicsStep(int step)
        {
            if (!logPhysicsSteps)
                return;

            if (step % Mathf.Max(1, logEveryNSteps) != 0)
                return;

            Debug.Log(
                $"Physics step: {step}, " +
                $"Elapsed simulation time: " +
                $"{simClock.ElapsedSimTime:F3}s",
                this
            );
        }

        private void HandleDecisionRequired(int step)
        {
            if (!logDecisions)
                return;

            Debug.Log($"Agent decision required at step {step}.", this);
        }
    }
}
