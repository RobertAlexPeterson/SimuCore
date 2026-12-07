using SimCore.Interfaces;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace SimCore.Core
{
    public class SimManager : MonoBehaviour
    {
        [SerializeField] private SimSettings settings;

        
        private readonly HashSet<ISimResettable> resettableObjects // Store resettable objects in a HashSet to avoid duplicates
            = new HashSet<ISimResettable>();
        
        public SimState CurrentState { get; private set; }
            = SimState.Initializing;

        public SimSettings Settings => settings;

        public int CurrentEpisode { get; private set; }

        public event Action<SimState, SimState>
            OnStateChanged;

        
       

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
            CurrentEpisode = 0;

            TransitionTo(SimState.Ready);

            Debug.Log("SimCore initialized successfully.");
        }

        public void StartSim()
        {
            if (CurrentState != SimState.Ready)
            {
                Debug.LogWarning(
                    "Simulation can only start from Ready state.",
                    this
                );
                return;
            }

            CurrentEpisode++;

            Time.timeScale = 1f;
            TransitionTo(SimState.Running);

            Debug.Log($"Episode {CurrentEpisode} started.");
        }

        public void PauseSim()
        {
            if (CurrentState != SimState.Running)
            {
                Debug.LogWarning(
                    "Only a running simulation can be paused.",
                    this
                );
                return;
            }

            Time.timeScale = 0f;

            TransitionTo(SimState.Paused);

        }

        public void ResumeSim()
        {
            if (CurrentState != SimState.Paused)
            {
                Debug.LogWarning(
                    "Only a paused simulation can be resumed",
                    this
                );
                return;
            }

            Time.timeScale = 1f;

            TransitionTo(SimState.Running);
        }

        public void CompleteSim()
        {
            if (CurrentState != SimState.Running)
            {
                Debug.LogWarning(
                    "Only a running sim can be completed.",
                    this
                );
                return;
            }

            Time.timeScale = 1f;

            TransitionTo(SimState.Completed);

            Debug.Log($"Episode {CurrentEpisode} completed.");
        }

        public void ResetSim()
        {
            if (CurrentState == SimState.Initializing ||
                CurrentState == SimState.Resetting)
            {
                Debug.LogWarning(
                    "Simulation cannot be reset while in its current state.",
                    this
                );
                return;
            }

            Time.timeScale = 0f;

            TransitionTo(SimState.Resetting);

            foreach (ISimResettable resettable in new List<ISimResettable>(resettableObjects))
            {
                if (resettable != null)
                {
                    resettable.ResetSim();
                }
            }

            Time.timeScale = 1f;

            TransitionTo(SimState.Ready);

            Debug.Log("Simulation reset successfully.");
        }

        public void RegisterResettable(ISimResettable resettable)
        {
            if (resettable == null)
                return;

            resettableObjects.Add(resettable);
        }

        public void UnregisterResettable(ISimResettable resettable)
        {
            if (resettable == null)
                return;

            resettableObjects.Remove(resettable);
        }

        private void TransitionTo(SimState newState)
        {
            SimState prevState = CurrentState;

            if (!IsTransitionAllowed(prevState, newState))
            {
                Debug.LogWarning(
                    $"Invalid simulation transition: " +
                    $"{prevState}->{newState}",
                    this
                );
                return;
            }

            CurrentState = newState;

            OnStateChanged?.Invoke(prevState, newState);

            Debug.Log($"Simulation state: {prevState} -> {newState}");
        }

        private bool IsTransitionAllowed(SimState current, SimState next)
        {
            switch (current)
            {
                case SimState.Initializing:
                    return next == SimState.Ready;

                case SimState.Ready:
                    return next == SimState.Running ||
                        next == SimState.Resetting;

                case SimState.Running:
                    return next == SimState.Paused ||
                        next == SimState.Completed ||
                        next == SimState.Resetting;

                case SimState.Paused:
                    return next == SimState.Running ||
                        next == SimState.Resetting;

                case SimState.Completed:
                    return next == SimState.Resetting;

                case SimState.Resetting:
                    return next == SimState.Ready;

                default:
                    return false;
            }
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
            OnStateChanged = null;
            resettableObjects.Clear();
        }
    }

}