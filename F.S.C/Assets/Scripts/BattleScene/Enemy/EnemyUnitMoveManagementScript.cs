using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FSCGeneral;
/// <summary>
/// EnemyUnitの移動と攻撃の制御を行う
/// </summary>
public class EnemyUnitMoveManagementScript : AbstractUnitMoveManagementScript
{
    [SerializeField] bool Setting = false;
    /// <summary>
    /// デバッグ用
    /// </summary>
    [SerializeField] bool smIsActive = false;
    bool Inst = true;
    private MainCameraController MainCamera;
    /// <summary>
    /// 自身からプレイヤーに対する相対ベクトル
    /// </summary>
    private Vector2 PlayerVector;
    protected List<GameObject> DiscoveredObjectList = new List<GameObject>();
    protected bool playerFlag = false;
    [SerializeField, ReadOnly] protected GameObject Player;
    protected StateMachine stateMachine;
    protected RefineEnemyUnitAttackManagementScript ReEUAMS;
    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        MainCamera = Camera.main.GetComponent<MainCameraController>();
        Player = MainCamera.GetPlayer();
        ReEUAMS = GetComponent<RefineEnemyUnitAttackManagementScript>();
        StartCoroutine(InstDelay());
    }
    private IEnumerator InstDelay()
    {
        yield return new WaitForSeconds(0.2f);
        Inst = false;
    }
    public void SMInActivate()
    {
        stateMachine.StateMachineInActive();
    }
    public void SMActivate()
    {
        stateMachine.StateMachineActive();
    }
    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        if(smIsActive){ SMActivate(); }
        //else{ SMInActivate(); }
        if (!Setting && !Inst)
        {
            PlayerVector = transform.position - MainCamera.GetPlayer().transform.position;
            //if (PlayerVector.x > 95 || PlayerVector.x < -95) { MoveAroundPlayer(0); }
            //if (PlayerVector.y > 70 || PlayerVector.y < -70) { MoveAroundPlayer(1); }
        }
    }
    /// <summary>
    /// カメラは常にプレイヤーを追うので、敵が画面外の離れた場所に行ってしまった際の詰み防止。生成直後にこれを呼び出してしまうとリンクを正しく取得できなくなるバグがあったため廃止。移動可能エリアを限定することで敵が遠く離れてしまう詰み状態を回避
    /// </summary>
    private void MoveAroundPlayer(int moveMode)
    {
        if (MainCamera != null)
        {
            Vector2 PlayerVector = this.transform.position - MainCamera.GetPlayer().transform.position;
            if (moveMode == 0)
            {//x方向の移動
                this.transform.position = MainCamera.GetPlayer().transform.position + new Vector3(-PlayerVector.x, PlayerVector.y, 0) * 0.95f;
            }
            else if (moveMode == 1)
            {//y方向の移動
                this.transform.position = MainCamera.GetPlayer().transform.position + new Vector3(PlayerVector.x, -PlayerVector.y, 0) * 0.95f;
            }
            else { Debug.LogWarning("Invalid moveMode"); }
        }
    }
    /// <summary>
    /// プレイヤーの認識はここ
    /// 2025/12/22いらない
    /// </summary>
    /*
    private void PlayerRecognize(){
        if(DiscoveredObjectList.Count != 0){
            foreach(GameObject gameObject in DiscoveredObjectList){
                if(gameObject.tag == GSetting.ObjTagName.PlayerUnit.ToString()){
                    Player = gameObject;
                    EUAMS.SetTargetPosition(Player.transform.position);
                    break;
                }
            }
        }else{Player = null;}
    }
    */
    /// <summary>
    /// 正面右方向に旋回する
    /// </summary>
    protected override void LeftTurn()
    {
        transform.Rotate(0, 0, 1 * turn_factor * turn_factor * Time.deltaTime);
    }
    /// <summary>
    /// 正面左方向に旋回する
    /// </summary>
    protected override void RightTurn()
    {
        transform.Rotate(0, 0, -1 * turn_factor * turn_factor * Time.deltaTime);
    }
    public void SetInputObjList(List<GameObject> ObjectList)
    {
        DiscoveredObjectList = ObjectList;
        //Debug.LogWarning("DiscoveredObjectList Count"+DiscoveredObjectList.Count);
    }
    public List<GameObject> GetDiscoveredObjectList()
    {
        return DiscoveredObjectList;
    }
    public void EnemyVelocityZero()
    {
        SpeedConvergence(Vector2.zero, 0.9f);
        AEC.PositionFix();
    }
    public void AccelerateEnemy()
    {
        AEC.MoveForward();
        Accelerate(transform.up, Vector2.zero);
    }
    public void RaidEnemy()
    {
        AEC.MoveForward(10f);
        AccelerateBoost(transform.up);
    }
    public void DeccelerateEnemy()
    {
        AEC.MoveBack();
        Decelerate(transform.up, Vector2.zero);
    }
    public void LeftTurnEnemy()
    {
        AEC.LeftTurn();
        LeftTurn();
    }
    public void RightTurnEnemy()
    {
        AEC.RightTurn();
        RightTurn();
    }
    public void RandomTurn()
    {
        if (Random.Range(0, 2) < 1)
        {
            RightTurn();
        }
        else
        {
            LeftTurn();
        }
    }
    public void RandomMove()
    {
        if (Random.Range(0, 2) < 1)
        {
            AccelerateEnemy();
        }
        else
        {
            DeccelerateEnemy();
        }
    }
    public void LookAt(Vector2 direction)
    {
        float angle =  Vector2.SignedAngle(transform.up, direction);
        if (angle < -25)
        {
            AEC.RightTurn();
            RightTurnEnemy();
        }
        else if(angle > 25)
        {
            AEC.LeftTurn();
            LeftTurnEnemy();
        }
        //rb2d.MoveRotation(Quaternion.Euler(new Vector3(0, 0, angle)));
    }
    public bool DiscoverPlayer()
    {
        if (DiscoveredObjectList.Count == 0)
        {
            return false;
        }
        else
        {
            foreach (GameObject gameObject in DiscoveredObjectList)
            {
                if (gameObject.tag == GSetting.ObjTagName.PlayerUnit.ToString())
                {
                    return true;
                }
            }
            return false;
        }
    }
    public bool DiscoverOutOfBattleArea()
    {
        if (DiscoveredObjectList.Count == 0)
        {
            return false;
        }
        else
        {
            foreach (GameObject gameObject in DiscoveredObjectList)
            {
                if (gameObject.tag == GSetting.ObjTagName.GravityWall.ToString()
                 || gameObject.tag == GSetting.ObjTagName.OutOfBattleArea.ToString())
                {
                    return true;
                }
            }
            return false;
        }
    }
    public void AvoidOutOfBattleArea()
    {
        //右または左に旋回し、判定を踏まなくなるまで旋回移動を続ける
        LookAt(-transform.up);
        Accelerate(transform.up, Vector2.zero);
    }
}
