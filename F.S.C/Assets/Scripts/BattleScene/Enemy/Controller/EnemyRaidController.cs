using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FSCGeneral;

public class EnemyRaidController : EnemyUnitMoveManagementScript
{
    [SerializeField,Range(1,5)]int lookTime = 3;
    [SerializeField,Range(1,20)]int raidVelocityEfficiency = 1;
    [SerializeField]LineRenderer lineRenderer;
    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        AEC = GetComponent<AugmentorEffectController>();
        stateMachine = new StateMachine(
            new RaidIdle(Player,this,lineRenderer,1,1),
            new RaidState(Player,lineRenderer,lookTime,raidVelocityEfficiency,this),
            new SampleMoveState(Player,this),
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
/// プレイヤーの方向を向き続ける,一定時間たったら少し硬直してから突進する
/// </summary>
public class RaidState : AttackState
{
    LineRenderer lineRenderer;
    int raidVelocityEfficiency = 1;
    int lookTime = 1;
    float raidTime = 0.3f;
    float raidWaitTime = 1.5f;
    float lookWaitTime = 1;
    float randWaitTime = 0;
    float afterRaidWaitTime = 3f;
    public RaidState(GameObject inputPlayer, LineRenderer inputLineRenderer, int inputLookTime, int inputRaidVelocityEfficiency,EnemyUnitMoveManagementScript inputEumms)
    :base(inputPlayer,inputEumms)
    {
        lineRenderer = inputLineRenderer;
        lookTime = inputLookTime;
        raidVelocityEfficiency = inputRaidVelocityEfficiency;
        lineRenderer.numCapVertices = 10;
    }
    public override void Enter()
    {
        base.Enter();
        randWaitTime = Random.Range(5, 9) * 0.1f;
    }
    public override void Update()
    {
        float nowTime = Time.time % (lookWaitTime + lookTime + raidWaitTime + randWaitTime + raidTime + afterRaidWaitTime+1);
        if (nowTime < lookWaitTime)
        {
            EUMMS.EnemyVelocityZero();
        }
        if (lookWaitTime < nowTime &&
                    nowTime < lookWaitTime + lookTime)
        {
            Look();
            LineDraw(new Color(1, 0.5f, 0, 0.7f));
        }
        if (lookWaitTime + lookTime < nowTime &&
                    nowTime < lookWaitTime + lookTime + raidWaitTime + randWaitTime)
        {
            LineDraw(new Color(1, 0, 0, 0.7f));
        }
        if (lookWaitTime + lookTime + raidWaitTime + randWaitTime < nowTime &&
                    nowTime < lookWaitTime + lookTime + raidWaitTime + randWaitTime + raidTime)
        {
            RaidAttack();
        }
        if (lookWaitTime + lookTime + raidWaitTime + randWaitTime + raidTime < nowTime &&
                    nowTime < lookWaitTime + lookTime + raidWaitTime + randWaitTime + raidTime + afterRaidWaitTime)
        {
            EUMMS.AccelerateEnemy();
        }
        if (nowTime > lookWaitTime + lookTime + raidWaitTime + randWaitTime + raidTime + afterRaidWaitTime)
        {
            stateMachine.ChangeState(stateMachine.idleState);
        }
        base.Update();
    }
    public override void Exit()
    {
        lineRenderer.enabled = false;
        base.Exit();
    }
    private void Look()
    {
        Vector2 direction = Player.transform.position - EUMMS.transform.position;
        float realAngle = Vector2.SignedAngle(Vector2.up, direction);
        //float angle = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;
        EUMMS.transform.up = Vector2.Lerp(EUMMS.transform.up, direction, Time.deltaTime);
        if (realAngle <= 0)
        {
            EUMMS.RightTurnEnemy();
        }
        else
        {
            EUMMS.LeftTurnEnemy();
        }
    }
    private void LineDraw(Color color)
    {
        Vector2 direction = EUMMS.transform.up;
        lineRenderer.enabled = true;
        lineRenderer.SetPosition(0, EUMMS.transform.position);
        lineRenderer.SetPosition(1, (Vector3)direction * 50 + EUMMS.transform.position);
        lineRenderer.startColor = new Color(0, 0, 0, 0);lineRenderer.endColor = color;
    }
    private void RaidAttack()
    {
        EUMMS.RaidEnemy();
        lineRenderer.enabled = false;
    }
}
public class RaidIdle : IdleState
{
    Rigidbody2D rb2D;
    LineRenderer lineRenderer;
    int raidVelocityEfficiency = 1;
    int lookTime = 1;
    float stateChangeTime ;
    public RaidIdle(GameObject inputPlayer, EnemyUnitMoveManagementScript inputEumms,LineRenderer inputLineRenderer, int inputLookTime, int inputRaidVelocityEfficiency)
        :base(inputPlayer,inputEumms)
    {
        lineRenderer = inputLineRenderer;
        lookTime = inputLookTime;
        raidVelocityEfficiency = inputRaidVelocityEfficiency;
        stateChangeTime = idleTime + rotateTime + randomTime -1;
    }
    public override void Update()
    {
        base.Update();
        if (nowTime > stateChangeTime)
        {
            stateMachine.ChangeState(stateMachine.attackState);
        }
    }
}