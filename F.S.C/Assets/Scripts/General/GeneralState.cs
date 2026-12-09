using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class IState
{
    protected GameObject Player;
    protected StateMachine stateMachine;
    protected EnemyUnitMoveManagementScript EUMMS;
    public IState(GameObject inputPlayer, EnemyUnitMoveManagementScript inputEumms)
    {
        Player = inputPlayer;
        EUMMS = inputEumms;
    }
    public void SetStateMachine(StateMachine sm) => stateMachine = sm;
    public abstract void Enter();  // 状態に入るときの処理
    // 毎フレームの処理
    public virtual void Update()
    {
    }
    protected bool TryAvoidOutOfBattleArea()
    {
        if (!EUMMS.DiscoverOutOfBattleArea()) return false;
        stateMachine.ChangeState(new AvoidOutOfBattleAreaState(Player, EUMMS, this,stateMachine));
        return true;
    }
    public abstract void Exit();   // 状態から出るときの処理
}
public class GeneralState : MonoBehaviour
{}
//基本ステート
public class IdleState : IState
{
    protected float attackSpan = 10;
    protected float nowTime = 0;
    protected float idleTime = 4f;
    protected float rotateTime = 0.5f;
    protected float randomTime = 0;
    protected readonly float timeLimitOfNotDiscoveredPlayer = 20;
    protected float timeOfNotDiscoveredPlayer = 0;
    public IdleState(GameObject inputPlayer, EnemyUnitMoveManagementScript inputEumms)
        : base(inputPlayer, inputEumms)
    { 
    }
    public override void Enter() => Debug.Log("Idle: Enter");
    public override void Update()
    {
        base.Update();
        if (TryAvoidOutOfBattleArea()) return;
        timeOfNotDiscoveredPlayer += Time.deltaTime;
        if (timeOfNotDiscoveredPlayer >= timeLimitOfNotDiscoveredPlayer)
        {
            stateMachine.ChangeState(stateMachine.forcedMove2PlayerState);
        }
        if (EUMMS.DiscoverPlayer())
        {
            stateMachine.ChangeState(stateMachine.chasePlayerState);
        }
    }
    public override void Exit() => Debug.Log("Idle: Exit");
}
public class MoveState : IState
{
    //速度の速い機体だと、これがデカいほどかなり遠くまで離れる可能性があり、その場合に追いかけるのが面倒くさいので20-15-7と変更
    protected readonly float timeLimitOfNotDiscoveredPlayer = 7;
    protected float timeOfNotDiscoveredPlayer = 0;
    public MoveState(GameObject inputPlayer, EnemyUnitMoveManagementScript inputEumms)
        :base(inputPlayer,inputEumms){}
    public override void Enter() => Debug.Log("Move: Enter");
    public override void Update()
    {
        base.Update();
        if (TryAvoidOutOfBattleArea()) return;
        timeOfNotDiscoveredPlayer += Time.deltaTime;
        if (timeOfNotDiscoveredPlayer >= timeLimitOfNotDiscoveredPlayer)
        {
            stateMachine.ChangeState(stateMachine.forcedMove2PlayerState);
        }
        if (EUMMS.DiscoverPlayer())
        {
            stateMachine.ChangeState(stateMachine.chasePlayerState);
        }
    }
    public override void Exit() => Debug.Log("Move: Exit");
}
public class DiscoverState : IState
{
    public DiscoverState(GameObject inputPlayer,  EnemyUnitMoveManagementScript inputEumms)
        :base(inputPlayer,inputEumms){}
    public override void Enter() => Debug.Log("Discover: Enter");
    public override void Update() {base.Update();if (TryAvoidOutOfBattleArea()) return;}
    public override void Exit() => Debug.Log("Discover: Exit");
}
public class AttackState : IState
{
    public AttackState(GameObject inputPlayer,  EnemyUnitMoveManagementScript inputEumms)
        :base(inputPlayer,inputEumms){}
    public override void Enter() => Debug.Log("Attack: Enter");
    public override void Update(){base.Update();if (TryAvoidOutOfBattleArea()) return;}// => Debug.Log("Attack: Update");
    public override void Exit() => Debug.Log("Attack: Exit");
}
public class DefenceState : IState
{
    public DefenceState(GameObject inputPlayer, EnemyUnitMoveManagementScript inputEumms)
        : base(inputPlayer, inputEumms) { }
    public override void Enter() => Debug.Log("Defence: Enter");
    public override void Update() {base.Update();if (TryAvoidOutOfBattleArea()) return;}
    public override void Exit() => Debug.Log("Defence: Exit");
}
/// <summary>
/// プレイヤーと長時間接敵していなかった場合に呼び出される。プレイヤーと接敵するまで、真っ直ぐプレイヤーに向かってくる
/// </summary>
public class ForcedMove2PlayerState : IState
{
    protected Vector3 offsetVec = Vector3.zero;
    public ForcedMove2PlayerState(GameObject inputPlayer,  EnemyUnitMoveManagementScript inputEumms)
        : base(inputPlayer, inputEumms) { }
    public override void Enter()
    {
        Debug.Log("ForcedMove2Player: Enter");
        offsetVec = new Vector3(Random.Range(-10, 10), Random.Range(-10, 10),0);
    }
    public override void Update()
    {
        base.Update();
        if (TryAvoidOutOfBattleArea()) return;
        Vector2 enemy2PlayerVec = Player.transform.position - EUMMS.transform.position + offsetVec;
        EUMMS.LookAt(enemy2PlayerVec);
        EUMMS.AccelerateEnemy();
        if (EUMMS.DiscoverPlayer())
        {
            stateMachine.ChangeState(stateMachine.chasePlayerState);
        }
    }
    public override void Exit() => Debug.Log("ForcedMove2Player: Exit");
}
public class ChasePlayerState : IState
{
    protected float idleTime = 1f;
    protected float chaseTime = 3f;
    protected float nowTime = 0;
    protected float randomTime = 0;
    protected Vector3 offsetVec = Vector3.zero;
    public ChasePlayerState(GameObject inputPlayer,  EnemyUnitMoveManagementScript inputEumms)
        : base(inputPlayer, inputEumms) { }
    public override void Enter()
    {
        
        Debug.Log("ChasePlayer: Enter");
        offsetVec = new Vector3(Random.Range(-5, 5), Random.Range(-5, 5), 0);
        randomTime = Random.Range(0, 1.5f);
    }
    public override void Update()
    {
        base.Update();
        if (TryAvoidOutOfBattleArea()) return;
        nowTime += Time.deltaTime;
        nowTime %= (chaseTime + idleTime + randomTime+1);
        //一定時間は完全追尾
        Vector2 enemy2PlayerVec = Player.transform.position - EUMMS.transform.position + offsetVec;
        if (nowTime < chaseTime + randomTime)
        {
            EUMMS.LookAt(enemy2PlayerVec);
            EUMMS.AccelerateEnemy();
        }
        else if (nowTime < chaseTime + idleTime + randomTime)//以降は移動方向は固定（慣性）
        {
            EUMMS.LookAt(enemy2PlayerVec);
        }
        else
        {
            stateMachine.ChangeState(stateMachine.attackState);
        }
        //このタイミングでプレイヤーに振り切れられれば移動ステートに切り替え
        if (!EUMMS.DiscoverPlayer())
        {
            stateMachine.ChangeState(stateMachine.moveState);
        }
    }
    public override void Exit() => Debug.Log("ChasePlayer: Exit");
}
public class AvoidOutOfBattleAreaState : IState
{
    IState preState;
    GameObject player;
    public AvoidOutOfBattleAreaState(GameObject inputPlayer, EnemyUnitMoveManagementScript inputEumms, IState inputState, StateMachine inputStateMachine)
        : base(inputPlayer, inputEumms)
    {
        preState = inputState;
        player = inputPlayer;
        stateMachine = inputStateMachine;
    }
    public override void Enter() => Debug.Log("AvoidOutOfBattleArea: Enter");
    public override void Update()
    {
        if (EUMMS.DiscoverOutOfBattleArea())
        {
            EUMMS.AvoidOutOfBattleArea();
            Debug.Log(": Enter_A"+player.name);
        }
        else
        {
            Debug.Log(": Enter_B"+player.name);
            stateMachine.ChangeState(preState);
        }
    }
    public override void Exit() => Debug.Log("AvoidOutOfBattleArea: Exit");
}
//継承ステートは各機体の制御スクリプト内でしか使用しないので、そこに記入する