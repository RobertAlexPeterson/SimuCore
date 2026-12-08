#if ENABLE_INPUT_SYSTEM
using UnityEngine;
using UnityEngine.InputSystem;
using SimCore.Core;

namespace SimCore.Simulation
{
    public class SimLifecycleTester : MonoBehaviour
    {
        [SerializeField] private SimManager simManager;

        private void Update()
        {
            if (simManager == null || Keyboard.current == null)
                return;

            if (Keyboard.current.digit1Key.wasPressedThisFrame)
                simManager.StartSim();

            if (Keyboard.current.digit2Key.wasPressedThisFrame)
                simManager.PauseSim();

            if (Keyboard.current.digit3Key.wasPressedThisFrame)
                simManager.ResumeSim();

            if (Keyboard.current.digit4Key.wasPressedThisFrame)
                simManager.CompleteSim();

            if (Keyboard.current.digit5Key.wasPressedThisFrame)
                simManager.ResetSim();
        }

    }

    
}
#endif