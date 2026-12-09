using System.Collections;
using System.Collections.Generic;
using FSCGeneral;
using UnityEngine;

public class PlayerMovableAreaInWave : MonoBehaviour
{
    [SerializeField]private BareerGenerator UpperRightBareerG;
    [SerializeField]private BareerGenerator UpperLeftBareerG;
    [SerializeField]private BareerGenerator DownerRightBareerG;
    [SerializeField]private BareerGenerator DownerLeftBareerG;
    [SerializeField]private Bareer UpBareer;
    [SerializeField]private Bareer DownBareer;
    [SerializeField]private Bareer RightBareer;
    [SerializeField]private Bareer LeftBareer;
    /// <summary>
    /// デバッグ時確認用
    /// </summary>
    [SerializeField, ReadOnly] bool isCombatFase = false;
    /// <summary>
    /// デバッグ時確認用
    /// </summary>
    [SerializeField, ReadOnly] bool isMoveFase = false;
    [SerializeField, ReadOnly] Bounds MoveFaseArea;
    [SerializeField, ReadOnly] Bounds CombatFaseArea;
    [SerializeField] private SpriteRenderer MoveFase_SR;
    [SerializeField] private SpriteRenderer postCombatFase_SR;
    [SerializeField] private SpriteRenderer currentCombatFase_SR;
    /// <summary>
    /// 子オブジェクト
    /// </summary>
    [SerializeField] protected WaveTargetArea WTA;
    [SerializeField, ReadOnly] GSetting.CombatFaseDiff_8Directions CFD8D;
    public void PMAIW_Init(Bounds postCombatArea, Bounds currentCombatArea)
    {
        CFD8D = SetMoveAreaSize(postCombatArea, currentCombatArea);
        WTA.Init(this, currentCombatArea, CFD8D);
        ChangeMoveFase();
        WTA.WaveStartProcess();
    }
    public GSetting.CombatFaseDiff_8Directions GetCFD8D() {
        return CFD8D;
    }
    public WaveTargetArea GetWTA()
    {
        return WTA;
    }
    /// <summary>
    /// 前ウェーブのCombatFaseのサイズと現ウェーブのCombatFaseのサイズを渡せば自動的にMoveFaseのサイズを計算
    /// </summary>
    /// <param name="postCombatArea"></param>
    /// <param name="currentCombatArea"></param>
    private GSetting.CombatFaseDiff_8Directions SetMoveAreaSize(Bounds postCombatArea, Bounds currentCombatArea)
    {
        CombatFaseArea = currentCombatArea;
        currentCombatFase_SR.transform.localScale = CombatFaseArea.size;
        currentCombatFase_SR.transform.position = CombatFaseArea.center;
        postCombatFase_SR.transform.localScale = postCombatArea.size;
        postCombatFase_SR.transform.position = postCombatArea.center;
        //MoveFaseは前後のCombatFaseを完全に含むサイズである必要があるため
        float Upper_X = Mathf.Max(postCombatArea.max.x, currentCombatArea.max.x);
        float Upper_Y = Mathf.Max(postCombatArea.max.y, currentCombatArea.max.y);
        float Lower_X = Mathf.Min(postCombatArea.min.x, currentCombatArea.min.x);
        float Lower_Y = Mathf.Min(postCombatArea.min.y, currentCombatArea.min.y);
        Vector2 UpperRight = new Vector2(Upper_X,
                                         Upper_Y);
        Vector2 UpperLeft = new Vector2(Lower_X,
                                         Upper_Y);
        Vector2 DownerRight = new Vector2(Upper_X,
                                         Lower_Y);
        Vector2 DownerLeft = new Vector2(Lower_X,
                                         Lower_Y);
        MoveFaseArea = new Bounds(
            new Vector3((Upper_X + Lower_X) / 2,
                        (Upper_Y + Lower_Y) / 2,
                        0),
            new Vector3(Upper_X - Lower_X,
                        Upper_Y - Lower_Y,
                        0));
        MoveFase_SR.transform.localScale = MoveFaseArea.size;
        MoveFase_SR.transform.position = MoveFaseArea.center;
        GSetting.CombatFaseDiff_8Directions cfd8d = GSetting.CombatFaseDiff_8Directions.None;
        if (postCombatArea.max.x <= currentCombatArea.center.x)
        {
            if (postCombatArea.max.y <= currentCombatArea.center.y)
            {
                cfd8d = GSetting.CombatFaseDiff_8Directions.UpperRight;
            }
            else if (postCombatArea.min.y >= currentCombatArea.center.y)
            {
                cfd8d = GSetting.CombatFaseDiff_8Directions.LowerRight;
            }
            else
            {
                cfd8d = GSetting.CombatFaseDiff_8Directions.Right;
            }
        }
        else if (postCombatArea.min.x >= currentCombatArea.center.x)
        {
            if (postCombatArea.max.y <= currentCombatArea.center.y)
            {
                cfd8d = GSetting.CombatFaseDiff_8Directions.UpperLeft;
            }
            else if (postCombatArea.min.y >= currentCombatArea.center.y)
            {
                cfd8d = GSetting.CombatFaseDiff_8Directions.LowerLeft;
            }
            else
            {
                cfd8d = GSetting.CombatFaseDiff_8Directions.Left;
            }
        }
        else
        {
            if (postCombatArea.max.y <= currentCombatArea.center.y)
            {
                cfd8d = GSetting.CombatFaseDiff_8Directions.Up;
            }
            else if (postCombatArea.min.y >= currentCombatArea.center.y)
            {
                cfd8d = GSetting.CombatFaseDiff_8Directions.Low;
            }
            else
            {
                float postAreaBoundsSlope = (postCombatArea.max.y - postCombatArea.min.y) / (postCombatArea.max.x - postCombatArea.min.x);
                if (postCombatArea.center.x <= currentCombatArea.center.x)
                {
                    if (currentCombatArea.center.x * postAreaBoundsSlope <= currentCombatArea.center.y)
                    {
                        cfd8d = GSetting.CombatFaseDiff_8Directions.Up;
                    }
                    else if (currentCombatArea.center.x * (-postAreaBoundsSlope) >= currentCombatArea.center.y)
                    {
                        cfd8d = GSetting.CombatFaseDiff_8Directions.Low;
                    }
                    else
                    {
                        cfd8d = GSetting.CombatFaseDiff_8Directions.Right;
                    }
                }
                else
                {
                    if (currentCombatArea.center.x * (-postAreaBoundsSlope) <= currentCombatArea.center.y)
                    {
                        cfd8d = GSetting.CombatFaseDiff_8Directions.Up;
                    }
                    else if (currentCombatArea.center.x * postAreaBoundsSlope >= currentCombatArea.center.y)
                    {
                        cfd8d = GSetting.CombatFaseDiff_8Directions.Low;
                    }
                    else
                    {
                        cfd8d = GSetting.CombatFaseDiff_8Directions.Left;
                    }
                }
            }
        }
        Debug.LogAssertion("Test:PMAIW" + MoveFaseArea.center +""+MoveFaseArea.extents);
        Debug.LogAssertion("Test:PMAIW" + CombatFaseArea.center +""+CombatFaseArea.extents);
        return cfd8d;
    }
    /// <summary>
    /// WaveRuntimeから呼び出し
    /// </summary>
    /// <param name="UpperRightWorld"></param>
    /// <param name="DownerLeftWorld"></param>
    //public void SetMoveFaseAreaSize(Bounds areaBound, Vector2 center)
    //{
    //    isMoveFase = true;
    //    isCombatFase = false;
    //    Bounds bounds = areaBound;
    //    transform.position = center;
    //    SetAreaBounds(bounds);
    //}
    //public void SetCombatFaseAreaLength(Vector2 XYLength)
    //{
    //    CombatFaseAreaXLength = (int)XYLength.x;
    //    CombatFaseAreaYLength = (int)XYLength.y;
    //}
    //public void SetCombatFaseAreaSize(Vector3 WTPWorldPos)
    //{
    //    isMoveFase = false;
    //    isCombatFase = true;
    //    Bounds bounds = new Bounds(WTPWorldPos, new Vector3(CombatFaseAreaXLength, CombatFaseAreaYLength, 1));
    //    SetAreaBounds(bounds);
    //}
    private void SetAreaBounds(Bounds areaBounds)
    {
        //バリア発生装置
        UpperRightBareerG.transform.position = areaBounds.max;
        UpperLeftBareerG.transform.position = new Vector3(
            areaBounds.center.x - areaBounds.size.x/2,
            areaBounds.center.y + areaBounds.size.y/2,
            areaBounds.center.z + areaBounds.size.z/2);
        DownerRightBareerG.transform.position = new Vector3(
            areaBounds.center.x + areaBounds.size.x/2,
            areaBounds.center.y - areaBounds.size.y/2,
            areaBounds.center.z + areaBounds.size.z/2);
        DownerLeftBareerG.transform.position = areaBounds.min;
        //バリア
        UpBareer.transform.position = new Vector3(areaBounds.center.x, areaBounds.max.y, areaBounds.center.z);
        UpBareer.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 180));
        UpBareer.transform.localScale = new Vector3(areaBounds.size.x, 1, 1);
        DownBareer.transform.position = new Vector3(areaBounds.center.x, areaBounds.min.y, areaBounds.center.z);
        DownBareer.transform.rotation = Quaternion.Euler(Vector3.zero);
        DownBareer.transform.localScale = new Vector3(areaBounds.size.x, 1, 1);
        RightBareer.transform.position = new Vector3(areaBounds.max.x, areaBounds.center.y, areaBounds.center.z);
        RightBareer.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 90));
        RightBareer.transform.localScale = new Vector3(areaBounds.size.y, 1, 1);
        LeftBareer.transform.position = new Vector3(areaBounds.min.x, areaBounds.center.y, areaBounds.center.z);
        LeftBareer.transform.rotation = Quaternion.Euler(new Vector3(0, 0, -90));
        LeftBareer.transform.localScale = new Vector3(areaBounds.size.y,1,1);
    }
    /// <summary>
    /// 移動フェーズに切り替え（ウェーブ開始直後からこれ）
    /// </summary>
    private void ChangeMoveFase()
    {
        SetAreaBounds(MoveFaseArea);
        isMoveFase = true;
        isCombatFase = false;
    }
    /// <summary>
    /// 戦闘フェーズに切り替え（WTA検知後）
    /// </summary>
    public void ChangeCombatFase()
    {
        SetAreaBounds(CombatFaseArea);
        isMoveFase = false;
        isCombatFase = true;
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
