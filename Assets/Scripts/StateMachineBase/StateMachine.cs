using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPGCore
{
    public class StateMachine<TStateType> where TStateType : struct
    {
        private Dictionary<TStateType, IState<TStateType>> states = new();
        private IState<TStateType> currentState;
        private IState<TStateType> previousState; // Thêm thuộc tính PreviousState
        private TStateType currentStateType;

        public TStateType CurrentStateType => currentStateType;
        public IState<TStateType> CurrentState => currentState;
        public IState<TStateType> PreviousState => previousState; // Getter cho PreviousState

        public void RegisterState(TStateType stateType, IState<TStateType> state)
        {
            states[stateType] = state;
        }

        public void Initialize(TStateType startingState)
        {
            if (states.TryGetValue(startingState, out var state))
            {
                currentState = state;
                currentStateType = startingState;
                currentState.Enter();
            }
            else
            {
                Debug.LogError($"State {startingState} not found.");
            }
        }

        public bool TryChangeState(TStateType newStateType)
        {
            if (!states.ContainsKey(newStateType))
            {
                Debug.LogWarning($"State {newStateType} not found in states dictionary.");
                return false;
            }

            if (currentState != null && !currentState.CanTransitionTo(newStateType))
            {
                Debug.Log($"Cannot transition to {newStateType}: CurrentState={currentState?.StateType}, CanTransitionTo={currentState?.CanTransitionTo(newStateType)}");
                return false;
            }

            Debug.Log($"Transitioning from {currentState?.StateType} to {newStateType}");
            currentState?.Exit();
            previousState = currentState; // Lưu trạng thái hiện tại vào PreviousState
            currentState = states[newStateType];
            currentStateType = newStateType;
            currentState.Enter();
            return true;
        }

        public void Update()
        {
            var targetState = currentState?.CheckTransitions();
            if (targetState.HasValue && !targetState.Value.Equals(currentStateType))
            {
                TryChangeState(targetState.Value);
            }

            currentState?.Update();
        }

        public void FixedUpdate()
        {
            currentState?.FixedUpdate();
        }

        public bool IsInState(TStateType stateType)
        {
            return EqualityComparer<TStateType>.Default.Equals(currentStateType, stateType);
        }

        public T GetState<T>() where T : class, IState<TStateType>
        {
            return currentState as T;
        }
    }
}