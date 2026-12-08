using UnityEngine;
using SimCore.Core;

namespace SimCore.Simulation
{
    public class SimEventDebugger : MonoBehaviour
    {
        [SerializeField] private SimManager simManager;

        private void OnEnable()
        {
            if (simManager == null)
            {
                Debug.LogError(
                    "SimManager reference is missing.",
                    this
                );
                return;
            }

            simManager.OnStateChanged += HandleStateChanged;
        }

        private void OnDisable()
        {
            if (simManager != null)
                simManager.OnStateChanged -= HandleStateChanged;
        }

        private void HandleStateChanged(SimState prevState, SimState nextState)
        {
            Debug.Log($"Event received: {prevState} -> {nextState}",
                this
            );
        }
    }
}

