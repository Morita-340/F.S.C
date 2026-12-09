using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;

public class BoneController : EnemyUnitMoveManagementScript
{
    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        AEC = GetComponent<AugmentorEffectController>();
        stateMachine = new StateMachine(
            new BoneIdle(Player,this),
            new BoneAttack(Player,this,ReEUAMS),
            new SampleMoveState(Player,this),
            new DiscoverState(Player,this),
            new ForcedMove2PlayerState(Player,this),
            new ChasePlayerState(Player,this)
        );
        stateMachine.ChangeState(stateMachine.idleState);
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        stateMachine.Update();
    }
}
/// <summary>
/// プレイヤー方向に近づく
/// </summary>
public class BoneIdle : IdleState
{
    protected RefineEnemyUnitAttackManagementScript ReEUAMS;
    /// <summary>
    /// 法線方向に加速するスパン
    /// </summary>
    public BoneIdle(GameObject inputPlayer, EnemyUnitMoveManagementScript inputEumms)
    : base(inputPlayer, inputEumms)
    {
        randomTime = Random.Range(5, 10);
    }
    public override void Update()
    {
        base.Update();
        nowTime += Time.deltaTime;
        nowTime %= (idleTime + rotateTime + randomTime);
        if (nowTime < idleTime)
        {
            EUMMS.RandomMove();
            EUMMS.RandomTurn();
        }
        else if (nowTime < idleTime + 0.5f)
        {
            EUMMS.AccelerateEnemy();
        }
        else if (nowTime < idleTime + rotateTime )
        {
            EUMMS.LookAt(Player.transform.position - EUMMS.transform.position);
        }
        if (EUMMS.DiscoverPlayer())
            {   
            stateMachine.ChangeState(stateMachine.attackState);
            }
        
    }
}
/// <summary>
/// 兵装でPlayerに対して一斉射撃
/// </summary>
public class BoneAttack : SampleAttackState
{
    AugmentorEffectController AEC;
    public BoneAttack(GameObject inputPlayer, EnemyUnitMoveManagementScript inputEumms, RefineEnemyUnitAttackManagementScript inputReEUAMS)
    : base(inputPlayer, inputEumms,inputReEUAMS){}
    public override void Update()
    {
        base.Update();
        if (nowTime > attackSpan - 0.01f)
        {
            stateMachine.ChangeState(stateMachine.idleState);
        }
    }
}

