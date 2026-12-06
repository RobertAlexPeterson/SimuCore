using UnityEngine;

namespace SimCore.Core
{
    public class SimManager : MonoBehaviour
    {
        [SerializeField]
        private SimSettings settings;

        public SimState CurrentState { get; private set; } 
            = SimState.Initializing;

        public SimSettings Settings => settings;

        private void Awake()
        {
            if (settings == null)
            {
                Debug.LogError(
                    "SimSettings has not been assigned.",
                    this
                    );

                enabled = false;
                return;
            }

            InitializeSimulation();
        }

        private void InitializeSimulation()
        {
            CurrentState = SimState.Ready;

            Debug.Log("SimCore Initialized successfully.");
        }
    }

}