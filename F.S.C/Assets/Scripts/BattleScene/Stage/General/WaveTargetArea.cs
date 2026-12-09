using System.Collections;
using System.Collections.Generic;
using FSCGeneral;
using UnityEngine;

public class WaveTargetArea : MonoBehaviour
{
    [SerializeField, ReadOnly] private Vector3 setPosition = Vector3.zero;
    [SerializeField, ReadOnly] private SpriteRenderer SR;
    [SerializeField, ReadOnly] private PlayerMovableAreaInWave PMAIW;
    [SerializeField, Range(0, 100)] float AreaBufferLength = 10;
    [SerializeField, ReadOnly] Vector2 DisplaySizeInWorldPosition = Vector2.one;
    List<RefineEnemyUnitDestroyManagementScript> InstReEUDMSList;
    List<EnemyUnitMoveManagementScript> InstEUMMSList;
    List<RefineEnemyUnitAttackManagementScript> InstReEUAMSList;
    [SerializeField, ReadOnly] private bool visibleFlag = false;
    private BoolEdgeTrigger visibleTrigger;
    private Bounds CurrentCombatArea;
    private Bounds WTABounds;
    private void Awake()
    {
        SR = GetComponent<SpriteRenderer>();
        visibleTrigger = new BoolEdgeTrigger(() => visibleFlag);
        DisplaySizeInWorldPosition = Camera.main.ViewportToWorldPoint(Vector2.one) - Camera.main.ViewportToWorldPoint(Vector2.zero);
    }
    public void Init(PlayerMovableAreaInWave inputPMAIW, Bounds currentCombatArea, GSetting.CombatFaseDiff_8Directions CFD8D)
    {
        PMAIW = inputPMAIW;
        CurrentCombatArea = currentCombatArea;
        Debug.LogAssertion("Test:WTA" + CFD8D);
        switch (CFD8D)
        {
            case GSetting.CombatFaseDiff_8Directions.Up:
                {
                    SetWTABounds(false, false, false, true);
                    break;
                }
            case GSetting.CombatFaseDiff_8Directions.Low:
                {
                    SetWTABounds(false, false, true, false);
                    break;
                }
            case GSetting.CombatFaseDiff_8Directions.Right:
                {
                    SetWTABounds(false, true, false, false);
                    break;
                }
            case GSetting.CombatFaseDiff_8Directions.Left:
                {
                    SetWTABounds(true, false, false, false);
                    break;
                }
            case GSetting.CombatFaseDiff_8Directions.UpperRight:
                {
                    SetWTABounds(false, true, false, true);
                    break;
                }
            case GSetting.CombatFaseDiff_8Directions.UpperLeft:
                {
                    SetWTABounds(true, false, false, true);
                    break;
                }
            case GSetting.CombatFaseDiff_8Directions.LowerRight:
                {
                    SetWTABounds(false, true, true, false);
                    break;
                }
            case GSetting.CombatFaseDiff_8Directions.LowerLeft:
                {
                    SetWTABounds(true, false, true, false);
                    break;
                }
            case GSetting.CombatFaseDiff_8Directions.None:
                {
                    Debug.LogAssertion("戦闘エリアの8方向決定アルゴリズムが正しく呼ばれていないorアルゴリズムがおかしい");
                    break;
                }
            default: Debug.LogAssertion("変数の参照がおかしい"); break;
        }
    }
    private void SetWTABounds(bool x_max_ScreenSize_Dependent, bool x_min_ScreenSize_Dependent, bool y_max_ScreenSize_Dependent, bool y_min_ScreenSize_Dependent)
    {
        //MoveFaseは前後のCombatFaseを完全に含むサイズである必要があるため
        float Upper_X = x_max_ScreenSize_Dependent ?
                        CurrentCombatArea.max.x - AreaBufferLength - DisplaySizeInWorldPosition.x :
                        CurrentCombatArea.max.x - AreaBufferLength;
        float Lower_X = x_min_ScreenSize_Dependent ?
                        CurrentCombatArea.min.x + AreaBufferLength + DisplaySizeInWorldPosition.x :
                        CurrentCombatArea.min.x + AreaBufferLength;
        float Upper_Y = y_max_ScreenSize_Dependent ?
                        CurrentCombatArea.max.y - AreaBufferLength - DisplaySizeInWorldPosition.y :
                        CurrentCombatArea.max.y - AreaBufferLength;
        float Lower_Y = y_min_ScreenSize_Dependent ?
                        CurrentCombatArea.min.y + AreaBufferLength + DisplaySizeInWorldPosition.y :
                        CurrentCombatArea.min.y + AreaBufferLength;
        WTABounds = new Bounds(
            new Vector3((Upper_X + Lower_X) / 2,
                        (Upper_Y + Lower_Y) / 2,
                        0),
            new Vector3(Upper_X - Lower_X,
                        Upper_Y - Lower_Y,
                        0));
        transform.localScale = new Vector3(Upper_X - Lower_X, Upper_Y - Lower_Y, 1);
        transform.position = WTABounds.center;
        Debug.LogAssertion("Test:WTA" + CurrentCombatArea.center + " " + CurrentCombatArea.size);
        Debug.LogAssertion("Test:WTA" + DisplaySizeInWorldPosition);
        Debug.LogAssertion("Test:WTA" + Upper_X + " " + Lower_X + " " + Upper_Y + " " + Lower_Y);
    }
    public Bounds GetWTABounds()
    {
        return WTABounds;
    }
    private void Update()
    {
        visibleTrigger.Update();
        if (visibleTrigger.Rising())
        {
            NotifyPlayerArrivedAtTargetArea();
        }
    }
    /// <summary>
    /// エリアがプレイヤーの視界に入れば通達される
    /// </summary>
    private void NotifyPlayerArrivedAtTargetArea()
    {
        Debug.LogAssertion("Test:WTA エリア視認");
        //行動可能エリアのサイズと位置を変える
        PMAIW.ChangeCombatFase();
        //敵を動かす
        foreach (EnemyUnitMoveManagementScript EUMMS in InstEUMMSList)
        {
            //ステートマシンを起動する
            EUMMS.SMActivate();
        }
    }
    public void SetWTA_Bounds(Bounds postCombatArea, Bounds currentCombatArea)
    {
        //未実装
    }
    public void WaveStartProcess()
    {
        visibleFlag = false;
    }
    public void SetInstEnemy(List<RefineEnemyUnitDestroyManagementScript> inputInstReEUDMSList,
                        List<EnemyUnitMoveManagementScript> inputInstEUMMSList,
                        List<RefineEnemyUnitAttackManagementScript> inputInstReEUAMSList)
    {
        InstReEUDMSList = inputInstReEUDMSList;
        InstEUMMSList = inputInstEUMMSList;
        InstReEUAMSList = inputInstReEUAMSList;
    }
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.transform.tag == GSetting.ObjTagName.PlayerUnit.ToString())
        {
            visibleFlag = true;
        }
    }
}
