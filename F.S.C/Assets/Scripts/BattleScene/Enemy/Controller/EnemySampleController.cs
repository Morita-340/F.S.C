using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FSCGeneral;
using UnityEngine;

/// <summary>
/// ステートマシンを用いた挙動制御の原理検証用のサンプルスクリプト
/// </summary>
public class EnemySampleController : EnemyUnitMoveManagementScript
{
    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        stateMachine = new StateMachine(
            new IdleState(Player, this),
            new SampleAttackState(Player, this, ReEUAMS),
            new SampleMoveState(Player, this),
            new DiscoverState(Player, this),
            new ForcedMove2PlayerState(Player, this),
            new ChasePlayerState(Player, this)
        );
        stateMachine.ChangeState(stateMachine.moveState);
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
    }
    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        stateMachine.Update();
    }
}
/// <summary>
/// 適当にさまよう。プレイヤー側がロックオンしやすいように直線的に動く
/// </summary>
public class SampleMoveState : MoveState
{
    float[] rotateTimeList = new float[3] { 2, 1, 0.5f};
    protected float idleTime = 4f;
    protected float rotateTime = 1f;
    protected float nowTime;
    protected float randomTime = 0;
    protected bool turn2Left = true;
    public SampleMoveState(GameObject inputPlayer, EnemyUnitMoveManagementScript inputEumms)
    : base(inputPlayer, inputEumms)
    {
        randomTime = Random.Range(10, 30);
    }
    public override void Enter()
    {
        base.Enter();
        //移動方向を決める
        rotateTime = rotateTimeList[Random.Range(0, rotateTimeList.Count())];
    }
    public override void Update()
    {
        base.Update();
        nowTime += Time.deltaTime;
        nowTime %= (idleTime + rotateTime + randomTime);
        //どっちに回転するか決める
        if (nowTime < idleTime)
        {
            turn2Left = Random.Range(0, 10) < 5;
        }
        else if (nowTime < idleTime + rotateTime)//回転
        {
            RandomRotate();
        }
        else if (nowTime < idleTime + rotateTime + randomTime)//移動
        {
            EUMMS.AccelerateEnemy();
        }
    }
    private void RandomRotate()
    {
        if (turn2Left)
        {
            EUMMS.LeftTurnEnemy();
        }
        else
        {
            EUMMS.RightTurnEnemy();
        }
    }
}
/// <summary>
/// プレイヤーがいるなら正面方向に向いて攻撃をする
/// 時々正面に対して法線方向に加速する
/// </summary>
public class SampleAttackState : AttackState
{
    protected RefineEnemyUnitAttackManagementScript ReEUAMS;
    /// <summary>
    /// 法線方向に加速するスパン
    /// </summary>
    protected float attackSpan = 10;
    protected float nowTime;
    protected float attackTime = -0.5f;
    bool playerDetected = false;
    public SampleAttackState(GameObject inputPlayer, EnemyUnitMoveManagementScript inputEumms, RefineEnemyUnitAttackManagementScript inputReEUAMS)
    : base(inputPlayer, inputEumms)
    {
        ReEUAMS = inputReEUAMS;
    }
    public override void Enter()
    {
        Debug.Log("HyperAttack: Enter");
    }
    public override void Update()
    {
        base.Update();
        RaycastHit2D[] raycastHit2Ds = Physics2D.RaycastAll(EUMMS.transform.position, (Player.transform.position - EUMMS.transform.position).normalized * 30);
        Debug.DrawLine(EUMMS.transform.position, (Player.transform.position - EUMMS.transform.position).normalized * 30, Color.cyan);
        for (int i = 0; i < raycastHit2Ds.Count(); i++)
        {
            RaycastHit2D hit2D = raycastHit2Ds[i];
            if (hit2D.transform.root.tag == GSetting.ObjTagName.PlayerUnit.ToString())
            {
                ReEUAMS.SetTargetPosition(Player.transform.position, hit2D);
                attackTime += Time.deltaTime;
                playerDetected = true;
                break;
            }
            else
            {
                ReEUAMS.SetDefaultTargetPosition();
            }
        }
        if (!raycastHit2Ds.Any(hit2D => hit2D.transform.root.tag == GSetting.ObjTagName.PlayerUnit.ToString()))
        {
            attackTime = -0.1f;
        }
        Debug.Log("GGGGGGGGG" + attackTime);
        nowTime += Time.deltaTime;
        ReEUAMS.NormalAttack(attackTime);
        Debug.Log("HyperAttack: Update");
        if (!EUMMS.DiscoverPlayer() || nowTime > attackSpan)
        {
            stateMachine.ChangeState(stateMachine.moveState);
        }
    }
}