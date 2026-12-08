using UnityEngine;
using SimCore.Core;
using SimCore.Interfaces;

namespace SimCore.Simulation
{
    public class ResettableTestObject : MonoBehaviour, ISimResettable
    {
        [SerializeField] private SimManager simManager;

        private Vector3 startingPos;

        private void Awake()
        {
            startingPos = transform.position;
        }

        private void OnEnable()
        {
            if (simManager != null)
                simManager.RegisterResettable(this);
        }

        private void OnDisable()
        {
            if (simManager != null)
                simManager.UnregisterResettable(this);
        }

        public void ResetSim()
        {
            transform.position = startingPos;
            Debug.Log($"{name} reset to starting position.");
        }
    }
}


