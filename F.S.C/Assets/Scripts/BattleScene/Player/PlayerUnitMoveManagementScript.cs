using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
/// <summary>
/// PlayerUnitの一番根のオブジェクトにアタッチされ、子オブジェクトの移動周りの挙動＝シーン上の物理的挙動をまとめて制御
/// </summary>
public class PlayerUnitMoveManagementScript : AbstractUnitMoveManagementScript
{
    [SerializeField] bool Setting = false;
    [SerializeField] protected SoundController Scer;
    [SerializeField, ReadOnly] protected bool isAuto = false;
    [SerializeField, ReadOnly] protected bool isIgnited = false;
    [SerializeField, ReadOnly] protected bool notDrive = false;
    Vector2 ScrollVec = Vector2.zero;
    /// <summary>
    /// 子オブジェクト。めちゃデカい
    /// </summary>
    [SerializeField] Animator SpeedEffectAnimator;
    [SerializeField] SpriteRenderer SpeedEffectSprite;
    /// <summary>
    /// 出撃演出時にはプレイヤーの操作を受け付けてほしくないので
    /// </summary>
    public void SetNotDrive()
    {
        notDrive = true;
    }
    // Start is called before the first frame update
    void Awake()
    {
        Scer = GetComponent<SoundController>();
        AEC = GetComponent<AugmentorEffectController>();
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        if (!notDrive && !isAuto) { Manipulate(); }
        else if (isIgnited)
        {
            AEC.IgniteBoost();
            BoosterIgniteBoost();
        }
        else if (isAuto)
        {
            AEC.MoveForward();
            BoosterActivateToForward();
        }
        SpeedEffect();
    }
    /// <summary>
    /// スピードの可視化
    /// 機体速度と再生速度を比例
    /// 機体の向きに関わらず、機体速度方向に合わせる
    /// 閾値以下の速度なら透明化
    /// </summary>
    private void SpeedEffect()
    {
        float velocityMag = rb2d.velocity.magnitude;
        SpeedEffectAnimator.speed = velocityMag/drive_maximum_speed_factor;
        SpeedEffectAnimator.transform.rotation = Quaternion.Euler(new Vector3(0, 0, Vector2.SignedAngle(new Vector2(0,1),rb2d.velocity)));
        SpeedEffectSprite.color = (velocityMag < drive_maximum_speed_factor*0.3f)?
            new Color(SpeedEffectSprite.color.r, SpeedEffectSprite.color.g, SpeedEffectSprite.color.b, 0)
            :new Color(SpeedEffectSprite.color.r, SpeedEffectSprite.color.g, SpeedEffectSprite.color.b,velocityMag/drive_maximum_speed_factor);
    }
    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (!Setting && !isAuto && !notDrive && !knockBackInterval) Drive();
    }
    /// <summary>
    /// このオブジェクトを前後に動かす命令
    /// 加速時はハンドルが利くが、無操作の時は慣性に従う
    /// 加速減速同時押しで停止する
    /// </summary>
    void Drive()
    {
        Vector2 forward = this.transform.up;
        if (Input.GetKey(KeyCode.S) && Input.GetKey(KeyCode.W))
        {
            SpeedConvergence(Vector2.zero, 0.7f);
            AEC.PositionFix();
        }
        else if (Input.GetKey(KeyCode.S))
        {
            Decelerate(-forward,Vector2.zero);
            if (Input.GetKeyDown(KeyCode.S))
            {
                //ブースト音
                Scer.PlaySE(1);
            }
            if (Input.GetKey(KeyCode.A))
            {
                AEC.MoveBackRight();
            }
            else if (Input.GetKey(KeyCode.D))
            {
                AEC.MoveBackLeft();
            }
            else
            {
                AEC.MoveBack();
            }
        }
        else if (Input.GetKey(KeyCode.W))
        {
            Accelerate(forward,Vector2.zero);
            if (Input.GetKeyDown(KeyCode.W))
                Scer.PlaySE(1);
            {
                //ブースト音
            }
            if (Input.GetKey(KeyCode.A))
            {
                AEC.MoveForwardLeft();
            }
            else if (Input.GetKey(KeyCode.D))
            {
                AEC.MoveForwardRight();
            }
            else
            {
                AEC.MoveForward();BoosterActivateToForward();
            }
        }
        else
        {
            Scer.StopSE();
            if (Input.GetKey(KeyCode.A))
            {
                AEC.LeftTurn();
            }
            else if (Input.GetKey(KeyCode.D))
            {
                AEC.RightTurn();
            }
            else
            {
                AEC.Idle();
                BoosterIdle();
            }
        }
    }
    /// <summary>
    /// このオブジェクトの加速減速旋回の入力を受け付けて処理する。InputSystemに対応させる
    /// </summary>
    void Manipulate()
    {
        thisRotationZ = rb2d.rotation - rotationOffset;
        if (thisRotationZ < -180)
        {
            thisRotationZ += 360;
        }
        else if (thisRotationZ > 180)
        {
            thisRotationZ -= 360;
        }
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D))
        {
            rotationOffset = rb2d.rotation;
            angularVelocity = 1;
            maximum_rotation = 181;
            minimum_rotation = -181;
        }
        if (Input.GetKey(KeyCode.A))
        {
            LeftTurn();
        }
        if (Input.GetKey(KeyCode.D))
        {
            RightTurn();
        }
    }
    /// <summary>
    /// ステージ入場時の演出用・強制スクロール時の画面外出た時
    /// </summary>
    public void AutoPilot(int PilotMode)
    {
        switch (PilotMode)
        {
            //前方に加速
            case 0:
                {
                    isAuto = true;
                    Scer.PlaySE(1, true);
                    float igniteVelocity = 0;
                    takeOff = true;
                    while (rb2d.velocity.y < drive_maximum_speed_factor)
                    {
                        igniteVelocity += 0.3f;
                        rb2d.velocity = new Vector2(0, igniteVelocity);
                        AEC.MoveForward();
                        BoosterActivateToForward();
                    }
                    internalVelocity =  new Vector2(0, drive_maximum_speed_factor);
                    takeOff = false;
                    break;
                }
            //逆噴射によるブレーキ
            case 1:
                {
                    isAuto = false;
                    Scer.PlaySE(1, true);
                    Decelerate(-transform.up,Vector2.zero);
                    AEC.MoveBack();
                    break;
                }
            //単純なオートモード解除
            case 2:
                {
                    isAuto = false;
                    break;
                }
            //強制スクロールウェーブ時のコアが画面外に出た時の復帰処理
            case 3:
                {
                    //コアが画面外に出た時にカメラ座標-コア座標ベクトルがスクロール座標と比較して90°以上あるなら、
                        //rotation=スクロール方向、一定時間（1s-1.5s程度）の加速処理
                    //コアが画面外に出た時にカメラ座標-コア座標ベクトルがスクロール座標と比較して90°未満なら
                        //加速しても画面外に出ない
                    break;
                }
            //機体の進行方向に進む
            case 4:
                {
                    isAuto = true;
                    Scer.PlaySE(1, true);
                    float currentTime = 0;
                    while (currentTime < 8)
                    {
                        currentTime += Time.deltaTime;
                        Accelerate(transform.up,Vector2.zero);
                        AEC.MoveForward();
                        BoosterActivateToForward();
                    }
                    break;
                }
            //機体自体は止まるが、操作は利かないし走査線は表示し続けて移動していると誤魔化す（開始演出のテキスト再生中）
            case 5:
                {
                    isAuto = true;
                    internalVelocity = Vector2.zero;
                    //走査線は表示し続ける

                    
                    break;
            }
            default: { break; }
        }
    }
    public IEnumerator Ignition()
    {
        float time = 0;
        Scer.PlaySE(2);
        while (time > 5)
        {
            //アフターバーナーちょび点火
            AEC.MoveForward(0.4f);
            BoosterActivateToForward(0.4f);
            time += Time.deltaTime;
        }
        yield return null;
    }
    public IEnumerator TakeOFF()
    {
        takeOff = true;
        float Yvelocity = 0.001f;
        //一瞬だけアフターバーナーを細長く伸ばして最大サイズに戻す
        //指数関数的に加速。演出優先なので最高速上限は無視
        while (rb2d.velocity.y < 100)
        {
            Yvelocity += Yvelocity;
            if (Yvelocity * Yvelocity < 0.1)
            {
                isIgnited = true;
                isAuto = true;
                Scer.PlaySE(3, true);
            }
            else
            {
                isIgnited = false;
                Scer.ChangeSEPitch(1.3f);
            }
            rb2d.velocity = new Vector2(rb2d.velocity.x, Yvelocity * Yvelocity);
            yield return new WaitForSeconds(0.2f);
        }
        //}
        rb2d.velocity = new Vector2(rb2d.velocity.x, 0);
        //1秒経ったら終了
        yield return new WaitForSeconds(1f);
        Scer.FadeSE();
    }
    public IEnumerator SetAutoPilotVector(Vector3 goalPos)
    {
        Vector3 goalVec = goalPos - transform.position;
        float rotate = Vector3.SignedAngle(transform.up, goalVec, Vector3.back);
        Debug.LogAssertion(rotate + " " + transform.rotation.z + "VVVV5" + goalVec + " " + transform.up);
        transform.DOLocalRotate(new Vector3(0, 0, transform.rotation.eulerAngles.z - rotate), 0.2f);
        yield return new WaitForSeconds(0.2f);
        //transform.rotation = Quaternion.Euler(0,0,transform.rotation.eulerAngles.z-rotate);
    }
    public float GetMaximumSpeed()
    {
        return drive_maximum_speed_factor;
    }
}
