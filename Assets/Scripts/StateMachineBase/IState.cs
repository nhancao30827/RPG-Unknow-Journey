public interface IState<TStateType> where TStateType : struct
{
    TStateType StateType { get; }
    void Enter();
    void Update();
    void FixedUpdate();
    void Exit();
    bool CanTransitionTo(TStateType targetState);
    TStateType? CheckTransitions();
}
