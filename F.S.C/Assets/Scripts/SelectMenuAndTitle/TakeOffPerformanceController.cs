using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using FSCGeneral;
using UnityEngine;

public class TakeOffPerformanceController : MonoBehaviour
{
    [SerializeField, ReadOnly]
    PlayerUnitMoveManagementScript PUMMS;
    [SerializeField, ReadOnly]
    RefinePlayerUnitDestroyManagementScript RePUDMS;
    [SerializeField, ReadOnly]
    PlayerSelectManager PSM;
    [SerializeField]
    SpriteRenderer Alert;
    [SerializeField]
    GameObject InstPosObj;
    bool alertRedBlinkingFlag = true;
    [SerializeField]
    GameObject LeftArm;
    [SerializeField]
    GameObject RightArm;
    [SerializeField]
    BoosterParts LeftBooster;
    [SerializeField]
    BoosterParts RightBooster;
    [SerializeField, ReadOnly]
    BodyFlag nowSelectedBody;
    float redvalue, greenvalue, bluevalue, alphavalue = 0f;
    [SerializeField, ReadOnly]
    SoundController SCer;
    [SerializeField] GameObject DestroyedObj;
    [SerializeField] MainCameraController MCC;
    // Start is called before the first frame update
    void Start()
    {
        SCer = GetComponent<SoundController>();
        //遷移演出発火まで点滅を続ける
        StartCoroutine(AlertRedBlink());
    }
    public void SetPSM(PlayerSelectManager PSM)
    {
        this.PSM = PSM;
    }

    // Update is called once per frame
    void Update()
    {
        Alert.color = new Color(redvalue, greenvalue, bluevalue, alphavalue);
    }
    public void SetMachine(BodyFlag inputBodyFlag)
    {
        if (nowSelectedBody != inputBodyFlag)
        {
            nowSelectedBody = inputBodyFlag;
            if (PUMMS != null)
            {
                Destroy(PUMMS.gameObject);
            }
            GameObject Player = Instantiate(inputBodyFlag.Body, InstPosObj.transform.position, InstPosObj.transform.rotation);
            if (Player.TryGetComponent<PlayerUnitMoveManagementScript>(out PUMMS))
            {
                PUMMS.SetNotDrive();
            }
            if (Player.TryGetComponent<RefinePlayerUnitDestroyManagementScript>(out RePUDMS)){}
        }
    }
    public IEnumerator Perform()
    {
        //ブースターパーツ取り付け
        yield return StartCoroutine(AttachBooster());
        //アフターバーナーちょび点火
        //StartCoroutine(PUMMS.Ignition());
        alertRedBlinkingFlag = false;
        yield return new WaitForSeconds(1.0f);
        //アラート赤点滅処理実行
        //SCer.PlaySE(0);
        //yield return StartCoroutine(AlertRedBlink());
        //アラート緑点灯
        SCer.PlaySE(1);
        redvalue = 0; greenvalue = 1; bluevalue = 0;
        //機体発進！
        MCC.EngineIgniteShake();
        yield return StartCoroutine(PUMMS.TakeOFF());
        PSM.MenuClose();
        Debug.LogAssertion("AAAAA");
        yield return null;
    }
    private IEnumerator AlertRedBlink()
    {
        //遷移発火するまで点滅を続ける
        float changeSpan = 0.7f;
        Debug.LogWarning("DDDDD");
        redvalue = 1; greenvalue = 0; bluevalue = 0; alphavalue = 1f;
        while (alertRedBlinkingFlag) {
            DOTween.To(() => alphavalue, (x) => alphavalue = x, 1f, changeSpan);
            yield return new WaitForSeconds(changeSpan);
            if (!alertRedBlinkingFlag) break;
            DOTween.To(() => alphavalue, (x) => alphavalue = x, 0f, changeSpan);
            yield return new WaitForSeconds(changeSpan);
        }
        alphavalue = 1;
        yield break;

        //float changeSpan = 0.7f;
        //Debug.LogWarning("DDDDD");
        //redvalue = 1;greenvalue = 0;bluevalue = 0;alphavalue = 1f;
        //DOTween.To(() => alphavalue,(x) => alphavalue = x, 1f,changeSpan);
        //yield return new WaitForSeconds(changeSpan);
        //DOTween.To(() => alphavalue,(x) => alphavalue = x, 0f,changeSpan);
        //yield return new WaitForSeconds(changeSpan);
        //DOTween.To(() => alphavalue,(x) => alphavalue = x, 1f,changeSpan);
        //yield return new WaitForSeconds(changeSpan);
        //DOTween.To(() => alphavalue,(x) => alphavalue = x, 0f,changeSpan);
        //yield return new WaitForSeconds(changeSpan);
        //DOTween.To(() => alphavalue,(x) => alphavalue = x, 1f,changeSpan);
        //yield return new WaitForSeconds(changeSpan);
        //DOTween.To(() => alphavalue,(x) => alphavalue = x, 0f,changeSpan);
        //yield return new WaitForSeconds(changeSpan);
        //DOTween.To(() => alphavalue,(x) => alphavalue = x, 1f,changeSpan);
        //yield return new WaitForSeconds(1f);
        //yield break;
    }
    /// <summary>
    /// ブースターを取り付ける
    /// </summary>
    /// <returns></returns>
    private IEnumerator AttachBooster()
    {
        Debug.LogAssertion("GGG");
        //取付位置を取得（基本横側につけるが、機体によって空きジョイントが前・中央・後ろのどこにあるか分からないのでここで判別。優先順位は高いほうから中央・前・後ろ）
        PartSlot[] partSlot = RePUDMS.GetPartSlotList();
        Vector3 LeftAttachPosition = Vector3.zero;
        Vector3 RightAttachPosition = Vector3.zero;
        Debug.LogAssertion("GGG"
                    + partSlot[1].PartNullCheck() +" "
                    + partSlot[2].PartNullCheck() +" "
                    + partSlot[3].PartNullCheck() +" "
                    + partSlot[5].PartNullCheck() +" "
                    + partSlot[6].PartNullCheck() +" "
                    + partSlot[7].PartNullCheck()
                    );
        if (partSlot[2].PartNullCheck() && partSlot[2].SlotFlag()
            && partSlot[6].PartNullCheck() && partSlot[6].SlotFlag())
        {
            LeftAttachPosition = partSlot[2].GetPassiveJointUnit().GetEmptyLinkPosition();
            RightAttachPosition = partSlot[6].GetPassiveJointUnit().GetEmptyLinkPosition();
        }
        else
        {
            if (partSlot[1].PartNullCheck() && partSlot[1].SlotFlag()
                && partSlot[7].PartNullCheck() && partSlot[7].SlotFlag())
            {
                LeftAttachPosition = partSlot[1].GetPassiveJointUnit().GetEmptyLinkPosition();
                RightAttachPosition = partSlot[7].GetPassiveJointUnit().GetEmptyLinkPosition();
            }
            else
            {
                if (partSlot[3].PartNullCheck() && partSlot[3].SlotFlag()
                && partSlot[5].PartNullCheck() && partSlot[5].SlotFlag())
                {
                    LeftAttachPosition = partSlot[3].GetPassiveJointUnit().GetEmptyLinkPosition();
                    RightAttachPosition = partSlot[5].GetPassiveJointUnit().GetEmptyLinkPosition();
                }
                else
                {
                    yield return null;
                }
            }
        }
        GameObject LeftBoosterObj = Instantiate(DestroyedObj, LeftArm.transform.position, LeftArm.transform.rotation);
        GameObject RightBoosterObj = Instantiate(DestroyedObj, RightArm.transform.position, RightArm.transform.rotation);
        BoosterParts LeftBooster = Instantiate(this.LeftBooster, LeftBoosterObj.transform);
        BoosterParts RightBooster = Instantiate(this.RightBooster, RightBoosterObj.transform);
        //DoMoveによるアームとパーツの移動（パーツの合体位置＝ジョイントユニットをオブジェクト中心=LocalPos=Vector2.zeroとする）
        LeftArm.transform.DOMove(LeftAttachPosition + new Vector3(-1, 0, 0), 0.5f);
        LeftBoosterObj.transform.DOMove(LeftAttachPosition + new Vector3(-1, 0, 0), 0.5f);
        RightArm.transform.DOMove(RightAttachPosition + new Vector3(1, 0, 0), 0.5f);
        RightBoosterObj.transform.DOMove(RightAttachPosition + new Vector3(1, 0, 0), 0.5f);
        yield return new WaitForSeconds(0.5f);
        //移動が終わるまで待つ
        LeftArm.transform.DOMove(LeftAttachPosition, 0.5f);
        LeftBoosterObj.transform.DOMove(LeftAttachPosition, 0.5f);
        RightArm.transform.DOMove(RightAttachPosition, 0.5f);
        RightBoosterObj.transform.DOMove(RightAttachPosition, 0.5f);
        yield return new WaitForSeconds(0.5f);
        //機体にブースターパーツの情報を渡す
        //左
        CaptureObjInfo LeftPart = new CaptureObjInfo();
        LeftPart.position = LeftAttachPosition;
        LeftPart.rotation = LeftBooster.transform.rotation;
        LeftPart.CaptureParts = LeftBooster;
        List<CaptureObjInfo> LeftList = new List<CaptureObjInfo>() { LeftPart };
        //右
        CaptureObjInfo RightPart = new CaptureObjInfo();
        RightPart.position = RightAttachPosition;
        RightPart.rotation = RightBooster.transform.rotation;
        RightPart.CaptureParts = RightBooster;
        List<CaptureObjInfo> RightList = new List<CaptureObjInfo>() { RightPart };
        //取付位置到着時に合体
        RePUDMS.AttachParts(LeftList);
        RePUDMS.AttachParts(RightList);
        Destroy(LeftBoosterObj);
        Destroy(RightBoosterObj);
        //合体処理は処理完了まで数フレーム掛かるため
        yield return null;
        yield return null;
        //アームを戻す。このタイミングで次の処理（点火）を始めてほしいので、以降yield return ~は記述しない
        LeftArm.transform.DOMove(LeftArm.transform.position + new Vector3(-5, -30, 0), 3f);
        RightArm.transform.DOMove(RightArm.transform.position + new Vector3(5, -30, 0), 3f);
    }
}
