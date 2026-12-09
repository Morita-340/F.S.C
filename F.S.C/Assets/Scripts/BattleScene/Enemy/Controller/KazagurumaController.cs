using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FSCGeneral;

public class KazagurumaController : EnemyUnitMoveManagementScript
{
    [SerializeField,ReadOnly] private SoundController SCer;
    protected override void Start()
    {
        SCer = GetComponent<SoundController>();
        base.Start();
        stateMachine = new StateMachine(
            new IdleState(Player,this),
            new RollingAttackState(Player,this,SCer,ReEUAMS),
            new MoveState(Player,this),
            new DiscoverState(Player,this),
            new ForcedMove2PlayerState(Player,this),
            new ChasePlayerState(Player,this)
        );
        stateMachine.ChangeState(stateMachine.attackState);
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        stateMachine.Update();
    }
}
/// <summary>
/// プレイヤーを発見したらプレイヤーに向けて突進しながら回転してくる
/// </summary>
public class RollingAttackState : AttackState
{
    SoundController SCer;
    RefineEnemyUnitAttackManagementScript ReEUAMS;
    float force = 10;
    float torque = 20;
    //以下時間管理用変数
    float lookTime = 1;
    float accelateTime = 1.5f;
    float addTorqueTime = 0.3f;
    float raidTime = 3f;
    float decelateTime = 1.5f;
    float subtractTorqueTime = 0.3f;
    float idleTime = 5f;
    protected float nowTime = 0;
    public RollingAttackState(GameObject inputPlayer, EnemyUnitMoveManagementScript inputEumms, SoundController inputSCer, RefineEnemyUnitAttackManagementScript inputReEUAMS)
        : base(inputPlayer, inputEumms)
    {
        SCer = inputSCer;
        ReEUAMS = inputReEUAMS;
    }
    public override void Enter()
    {
        base.Enter();
    }
    public override void Update()
    {
        nowTime += Time.deltaTime;
        nowTime %= (lookTime + accelateTime + addTorqueTime + raidTime + decelateTime + subtractTorqueTime + idleTime);
        //ReEUAMS.SetDefaultTargetPosition();
        //慣性に従って突進しつつ攻撃
        ReEUAMS.NormalAttack(nowTime);
        Vector2 toPlayerVec = Player.transform.position - EUMMS.transform.position;
        if (nowTime < lookTime)
        {
            EUMMS.LookAt(toPlayerVec);
        }
        else if (nowTime < lookTime + accelateTime)
        {
            //加速
            EUMMS.LookAt(toPlayerVec);
            EUMMS.AccelerateEnemy();
        }
        else if (nowTime < lookTime + accelateTime + addTorqueTime)
        {
            //回転する
            EUMMS.LeftTurnEnemy();
            SCer.PlaySE(1);
            //慣性に従って突進しつつ攻撃
            //ReEUAMS.NormalAttack(nowTime);
        }
        else if (nowTime < lookTime + accelateTime + addTorqueTime + raidTime)
        {
            EUMMS.LookAt(-toPlayerVec);
        }
        else if (nowTime < lookTime + accelateTime + addTorqueTime + raidTime + decelateTime)
        {
            //減速する
            EUMMS.DeccelerateEnemy();
            EUMMS.RightTurnEnemy();
            //慣性に従って突進しつつ攻撃
            //ReEUAMS.NormalAttack(nowTime);
        }
        else if (nowTime < lookTime + accelateTime + addTorqueTime + raidTime + decelateTime + subtractTorqueTime)
        {
            SCer.FadeSE();
            EUMMS.RightTurnEnemy();
            //一定時間経つと回転がじわじわと遅くなり静止する
        }
        else if (nowTime < lookTime + accelateTime + addTorqueTime + raidTime + decelateTime + subtractTorqueTime + idleTime)
        {
            //一定時間完全静止する
            EUMMS.EnemyVelocityZero();
        }
        stateMachine.ChangeState(stateMachine.moveState);
        base.Update();
    }
    public override void Exit()
    {
        base.Exit();
    }
}
