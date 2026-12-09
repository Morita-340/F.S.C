using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class AbstractUnitMoveManagementScript : MonoBehaviour
{
    [SerializeField, Range(0, 10)]
    protected float turn_factor = 2;
    [SerializeField, Range(1, 180)]
    protected int maximum_turn_factor = 1;
    protected float angularVelocity = 1;
    protected float maximum_rotation = 0;
    protected float minimum_rotation = 0;
    protected float rotationOffset = 0;

    [SerializeField, Range(0, 100)]
    int drive_speed = 1;
    protected float thisRotationZ;
    [SerializeField]
    protected Rigidbody2D rb2d;
    protected bool knockBackInterval = false;
    Coroutine KnockBackCoroutine;
    [SerializeField, ReadOnly] protected AugmentorEffectController AEC;
    [SerializeField, ReadOnly]
    protected RefineAbstractUnitDestroyManagementScript ReAUDMS;
    [SerializeField, ReadOnly]
    protected List<BoosterParts> boosterPartsList = new List<BoosterParts>();
    /// <summary>
    /// 機体の移動（前進、後退など）による速度変化
    /// </summary>
    [SerializeField,ReadOnly]protected Vector2 internalVelocity = Vector2.zero;
    /// <summary>
    /// 外力（壁や機体への衝突）による速度変化
    /// </summary>
    [SerializeField,ReadOnly]protected Vector2 externalVelocity = Vector2.zero;
    /// <summary>
    /// プレイヤーが減速するときの速度下限値
    /// </summary>
    [SerializeField, Range(0f, 11.4f)]
    protected float drive_minimum_speed_factor = 1.5f;
    /// <summary>
    /// プレイヤーが加速するときの速度上限値
    /// </summary>
    [SerializeField, Range(0f, 20f)]
    protected float drive_maximum_speed_factor = 1.5f;
    protected bool takeOff = false;
    protected virtual void Start()
    {
        AEC = GetComponent<AugmentorEffectController>();
        ReAUDMS = GetComponent<RefineAbstractUnitDestroyManagementScript>();
    }
    protected virtual void Update()
    {
    }
    protected virtual void FixedUpdate()
    {
        if (!takeOff)
        {
            rb2d.velocity = internalVelocity + externalVelocity;
            SpeedConvergenceInBounds(0.1f);
        }
    }
    /// <summary>
    /// 機体の速度設定。外力と内力の加算によって想定を超えた超加速してしまうことの回避
    /// </summary>
    /// <param name="UpperterminalVelocity">xyの上限</param>
    /// <param name="LowerterminalVelocity">xyの下限</param>
    /// <param name="inputAcceleration">加速度</param>
    void SpeedConvergenceInBounds(float inputAcceleration)
    {
        Vector2 UpperTerminalVelocityLimit = new Vector2(drive_maximum_speed_factor, drive_maximum_speed_factor);
        Vector2 LowerTerminalVelocityLimit = new Vector2(-drive_minimum_speed_factor, -drive_minimum_speed_factor);
        //加速度。これはデフォルト値
        float acceleration = 0.1f;
        acceleration = inputAcceleration;
        if (UpperTerminalVelocityLimit.x < rb2d.velocity.x)
        {
            rb2d.velocity = new Vector2(UpperTerminalVelocityLimit.x - acceleration, rb2d.velocity.y);
        }
        if (UpperTerminalVelocityLimit.y < rb2d.velocity.y)
        {
            rb2d.velocity = new Vector2(rb2d.velocity.x, UpperTerminalVelocityLimit.y - acceleration);
        }
        if (LowerTerminalVelocityLimit.x > rb2d.velocity.x)
        {
            rb2d.velocity = new Vector2(LowerTerminalVelocityLimit.x + acceleration, rb2d.velocity.y);
        }
        if (LowerTerminalVelocityLimit.y > rb2d.velocity.y)
        {
            rb2d.velocity = new Vector2(rb2d.velocity.x, LowerTerminalVelocityLimit.y + acceleration);
        }
    }
    /// <summary>
    /// 速度が引数の値に少しずつ収束していく
    /// </summary>
    /// <param name="terminalVelocity">終端速度</param>
    /// <param name="inputAcceleration">加速度。振り向き時の減速度合いが上がり、スクロール時のかくつきが高くなる。場面に応じて調整必須</param>
    protected void SpeedConvergence(Vector2 terminalVelocity,float inputAcceleration)
    {
        //加速度。これはデフォルト値
        float acceleration = 0.1f;
        acceleration = inputAcceleration;
        if (terminalVelocity.x > rb2d.velocity.x)
        {
            internalVelocity += new Vector2(acceleration, 0);
        }
        else
        {
            internalVelocity -= new Vector2(acceleration, 0);
        }
        if (terminalVelocity.y > rb2d.velocity.y)
        {
            internalVelocity += new Vector2(0,acceleration);
        }
        else
        {
            internalVelocity -= new Vector2(0,acceleration);
        }
    }
    /// <summary>
    /// ノックバック
    /// </summary>
    /// <param name="hitPos"></param>
    public void KnockBack(Vector2 hitPos, float interval)
    {
        if (knockBackInterval)
        {

        }
        else
        {
            KnockBackCoroutine = StartCoroutine(Temporary_knockBackInterval(interval, hitPos));
            Vector2 postExternalVelocity = new Vector2(externalVelocity.x, externalVelocity.y);
            internalVelocity = Vector2.zero;
            externalVelocity += ((Vector2)transform.position - hitPos).normalized * 20;
            //DOVirtual.Vector2(externalVelocity,Vector2.zero,0.5f,value => externalVelocity = value);
            //めり込んで連続ヒットしたときに呼ばれないように（超加速しないように）するために僅かにインターバルを設定
        }
    }
    /// <summary>
    /// 一定時間ノックバックを止める
    /// </summary>
    /// <param name="time"></param>
    /// <returns></returns>
    private IEnumerator Temporary_knockBackInterval(float time,Vector2 hitPos)
    {
        //knockBackInterval = true;
        yield return new WaitForSeconds(time);
        knockBackInterval = false;
    }
    /// <summary>
    /// 正面方向へ加速する
    /// </summary>
    protected void Accelerate(Vector2 forward,Vector2 terminalVelocity)
    {
        float xMaxVec = drive_maximum_speed_factor + terminalVelocity.x;
        float yMaxVec = drive_maximum_speed_factor + terminalVelocity.y;
        float xMinVec = -drive_minimum_speed_factor - terminalVelocity.x;
        float yMinVec = -drive_minimum_speed_factor - terminalVelocity.y;
        externalVelocity = Vector2.Lerp(externalVelocity, Vector2.zero, 0.1f);
        internalVelocity += forward * 0.7f;
        //閾値の範囲を超えれば
        if (internalVelocity.x > xMaxVec  || internalVelocity.x < xMinVec || internalVelocity.y > yMaxVec || internalVelocity.y < yMinVec)
        {
            internalVelocity = new Vector2(
                forward.x * drive_maximum_speed_factor + terminalVelocity.x - 0.3f,
                forward.y * drive_maximum_speed_factor + terminalVelocity.y - 0.3f);
        }

    }
    protected void AccelerateBoost(Vector2 forward)
    {
        internalVelocity = forward * 100;
    }
    /// <summary>
    /// 正面方向への速度を減速する
    /// </summary>
    protected void Decelerate(Vector2 behind, Vector2 terminalVelocity)
    {
        float xMaxVec = drive_maximum_speed_factor + terminalVelocity.x;
        float yMaxVec = drive_maximum_speed_factor + terminalVelocity.y;
        float xMinVec = -drive_minimum_speed_factor - terminalVelocity.x;
        float yMinVec = -drive_minimum_speed_factor - terminalVelocity.y;
        externalVelocity = Vector2.Lerp(externalVelocity, Vector2.zero, 0.1f);
        internalVelocity += behind * 0.7f;
        //閾値の範囲を超えれば
        if (internalVelocity.x > xMaxVec  || internalVelocity.x < xMinVec || internalVelocity.y > yMaxVec || internalVelocity.y < yMinVec)
        {
            internalVelocity = new Vector2(
                behind.x * drive_minimum_speed_factor - terminalVelocity.x + 0.3f,
                behind.y * drive_minimum_speed_factor - terminalVelocity.y + 0.3f);
        }
    }
    /// <summary>
    /// 正面右方向に旋回する
    /// </summary>
    protected virtual void LeftTurn()
    {
        float left_minimum_rotation = maximum_rotation - 182;
        if (left_minimum_rotation <= thisRotationZ && thisRotationZ <= maximum_rotation)
        {
            angularVelocity += turn_factor * turn_factor;
            transform.Rotate(0, 0, 1 * angularVelocity * Time.deltaTime);
        }
    }
    /// <summary>
    /// 正面左方向に旋回する
    /// </summary>
    protected virtual void RightTurn()
    {
        float right_maximum_rotation = minimum_rotation + 182;
        if (minimum_rotation <= thisRotationZ && thisRotationZ <= right_maximum_rotation)
        {
            angularVelocity += turn_factor * turn_factor;
            transform.Rotate(0, 0, -1 * angularVelocity * Time.deltaTime);
        }
    }
    public void SetBoosterPartsList(List<BoosterParts> boosterPartsList)
    {
        this.boosterPartsList = boosterPartsList;
    }
    protected void BoosterIgniteBoost()
    {
        foreach (BoosterParts boosterParts in boosterPartsList)
        {
            boosterParts.IgniteBoost();
        }
    }
    protected void BoosterIdle()
    {
        foreach (BoosterParts boosterParts in boosterPartsList)
        {
            boosterParts.Idle();
        }
    }
    protected void BoosterActivateToForward()
    {
        foreach (BoosterParts boosterParts in boosterPartsList)
        {
            boosterParts.MoveForward();
        }
    }
    protected void BoosterActivateToForward(float inputBoostEfficiency)
    {
        foreach (BoosterParts boosterParts in boosterPartsList)
        {
            boosterParts.MoveForward(inputBoostEfficiency);
        }
    }
    /// <summary>
    /// 重力壁に当たると押し返される。押し返される場合、勢いが反対方向に倍加され強い力で跳ね飛ばされる
    /// </summary>
    /// <param name="PullDir">中身はそれぞれ-1または1。壁は座標軸に対して平行に縦または横向きに配置。横の壁に当たれば(-1,1)が割り当てられ、縦の壁なら(1,-1)となる</param>
    public void GravityPullBack(Vector2 PullDir)
    {
        if (rb2d.velocity.magnitude < 10)
        {
            externalVelocity *= new Vector2(
                PullDir.x < 0?PullDir.x*10:PullDir.x,
                PullDir.y < 0?PullDir.y*10:PullDir.y);
        }
        else
        {
            externalVelocity *= new Vector2(
                PullDir.x < 0?PullDir.x*10:PullDir.x,
                PullDir.y < 0?PullDir.y*10:PullDir.y);
        }
    }
}
