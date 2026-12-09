using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class IWaveRuntime : MonoBehaviour
{
    protected RefineSpawnSystem ReSpS;
    protected bool successFlag = false;
    protected bool failureFlag = false;
    protected bool initialSettingFlag = false;
    [SerializeField,ReadOnly]protected List<RefineEnemyUnitDestroyManagementScript> SpawnedEnemyList = new List<RefineEnemyUnitDestroyManagementScript>();
    protected RefinePlayerUnitDestroyManagementScript RePUDMS;
    protected BoolEdgeTrigger sucessTrigger;
    protected PlayerMovableAreaInWave PMAIW;
    /// <summary>
    /// 一次的にプレイヤーの追従を切って特定の座標へカメラを移動させるフラグ
    /// </summary>
    [SerializeField, ReadOnly] protected bool CameraFocus = false;
    protected MainCameraController MCC;
    private void Start()
    {
        sucessTrigger = new BoolEdgeTrigger(() => successFlag);
    }
    protected void Init(List<RefineEnemyUnitDestroyManagementScript> EUDMSList,
                        PlayerMovableAreaInWave inputPMAIW,
                        Bounds PostCombatFaseAreaBounds,
                        Bounds CurrentCombatFaseAreaBounds)
    {
        //位置調整が必要
        PMAIW = inputPMAIW;
        PMAIW.PMAIW_Init(PostCombatFaseAreaBounds,CurrentCombatFaseAreaBounds);
        SpawnedEnemyList = ReSpS.Spawn(RePUDMS.GetCombatPower(), EUDMSList, PMAIW.GetWTA().GetWTABounds(),PMAIW.GetCFD8D());
        PMAIW.GetWTA().SetInstEnemy(ReSpS.GetReEUDMS(), ReSpS.GetEUMMS(), ReSpS.GetReEUAMS());
    }
    public void CameraFocusObject(bool CameraFocus, MainCameraController MCC)
    {
        this.CameraFocus = CameraFocus;
        this.MCC = MCC;
        if (CameraFocus)
        {
            StartCoroutine(MCC.CameraFocusObject(SpawnedEnemyList[0].transform.position));
        }
    }
    protected virtual void DetermineSuccessORFailure()
    {
        if (RePUDMS != null)
        {
            if (RePUDMS.GetIsDead())
            {
                failureFlag = true;
            }
        }
    }
    public bool GetSuccessFlag() { return successFlag; }
    public bool GetFailureFlag() { return failureFlag; }
    public virtual void DestroyProcess() { if (GetComponent<RefineSpawnSystem>()) Destroy(ReSpS); }
    protected virtual void Update()
    {
        sucessTrigger.Update();
        if (initialSettingFlag) DetermineSuccessORFailure();
        //クリア時に敵が残っている可能性があるため、クリア時に敵を消す処理が必要
        if (sucessTrigger.Rising())
        {
            //foreach (RefineEnemyUnitDestroyManagementScript ReEUDMS in SpawnedEnemyList)
            //{
            //    if(ReEUDMS !=)
            //    Debug.Log(ReEUDMS?.transform.name);
            //    Destroy(ReEUDMS?.gameObject);
            //}
        }
    }
}
