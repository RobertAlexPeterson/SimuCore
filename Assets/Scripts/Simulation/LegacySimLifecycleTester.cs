#if ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine;
using SimCore.Core;

namespace SimCore.Simulation
{
    public class LegacySimLifecycleTester : MonoBehaviour
    {
        [SerializeField] private SimManager simManager;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
                simManager.StartSim();

            if (Input.GetKeyDown(KeyCode.Alpha2))
                simManager.PauseSim();

            if (Input.GetKeyDown(KeyCode.Alpha3))
                simManager.ResumeSim();

            if (Input.GetKeyDown(KeyCode.Alpha4))
                simManager.CompleteSim();

            if (Input.GetKeyDown(KeyCode.Alpha5))
                simManager.ResetSim();
        }

    }

}
#endif
