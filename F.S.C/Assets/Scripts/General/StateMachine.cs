using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class StateMachine
{
    private IState currentState;
    private bool SM_isActive = false;
    public IdleState idleState { get; private set; }
    public AttackState attackState { get; private set; }
    public MoveState moveState { get; private set; }
    public DiscoverState discoverState { get; private set; }
    public ForcedMove2PlayerState forcedMove2PlayerState { get; private set; }
    public ChasePlayerState chasePlayerState { get; private set; }
    //AvoidOutOfBattleAreaStateは適宜呼び出す必要がある（ステート終了時に呼び出し前のステートからやり直す必要があるため）
    //public AvoidOutOfBattleAreaState avoidOutOfBattleAreaState
    //{
    //    get { return avoidOutOfBattleAreaState; }
    //    private set{ avoidOutOfBattleAreaState = value; }
    //}
    public StateMachine(
     IdleState inputIdleState,
     AttackState inputAttackState,
     MoveState inputMoveState,
     DiscoverState inputDiscoverState,
     ForcedMove2PlayerState inputForcedMove2PlayerState,
     ChasePlayerState inputChasePlayerState
    )
    {
        idleState = inputIdleState;
        attackState = inputAttackState;
        moveState = inputMoveState;
        discoverState = inputDiscoverState;
        forcedMove2PlayerState = inputForcedMove2PlayerState;
        chasePlayerState = inputChasePlayerState;
        idleState.SetStateMachine(this);
        attackState.SetStateMachine(this);
        moveState.SetStateMachine(this);
        discoverState.SetStateMachine(this);
        forcedMove2PlayerState.SetStateMachine(this);
        chasePlayerState.SetStateMachine(this);
    }
    public void ChangeState(IState newState) {
        if (currentState?.GetType() == newState.GetType()) return;
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();

    }
    public void Update() {
        if (SM_isActive) {
            currentState?.Update();
        }
    }
    public void StateMachineInActive() {
        SM_isActive = false;
    }
    public void StateMachineActive()
    {
        SM_isActive = true;
        Debug.LogAssertion("LLLL"+currentState.GetType().ToString());
    }
}
