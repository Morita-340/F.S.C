using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
/// <summary>
/// オブジェクトの演出で何かしたいならTimeLineAssetでここのpublic関数を呼び出し、動かしたいオブジェクトはシーン呼び出し時にGFMとかから変数にSetterで格納する
/// </summary>
public class ObjectEventSequenceController : MonoBehaviour
{
    ///　↓生成後にセットするやつら
    [SerializeField, ReadOnly] private RefinePlayerUnitDestroyManagementScript RePUDMS;
    [SerializeField, ReadOnly] private PlayerUnitMoveManagementScript PUMMS;
    [SerializeField, ReadOnly] private List<EnemyUnitMoveManagementScript> EUMMSList;
    [SerializeField, ReadOnly] private List<RefineEnemyUnitAttackManagementScript> ReEUAMSList;
    private RefineEnemyUnitAttackManagementScript BossReEUAMS;
    private EnemyUnitMoveManagementScript BossEUMMS;
    ///　↑生成後にセットするやつら

    ///　↓BSDからセットするやつら（開始演出で流すだけのやつ）
    /// <summary>
    /// アステロイド大
    /// </summary>
    [SerializeField, ReadOnly] private List<GameObject> LargeAsteroids = new List<GameObject>();
    /// <summary>
    /// アステロイド中
    /// </summary>
    [SerializeField, ReadOnly] private List<GameObject> MiddleAsteroids = new List<GameObject>();
    /// <summary>
    /// アステロイド小
    /// </summary>
    [SerializeField, ReadOnly] private List<GameObject> SmallAsteroids = new List<GameObject>();
    /// <summary>
    /// 残骸色々
    /// </summary>
    [SerializeField, ReadOnly] private List<GameObject> AbandonedWreckage = new List<GameObject>();
    /// <summary>
    /// 廃棄コロニー
    /// </summary>
    [SerializeField, ReadOnly] private GameObject AbandonedColony;
    /// <summary>
    /// プレイヤーのイベント操作を行うオブジェクトをセットする
    /// </summary>
    /// <param name="Player"></param>
    public void SetPlayer(GameObject Player)
    {
        if (Player.TryGetComponent<RefinePlayerUnitDestroyManagementScript>(out RePUDMS))
        {

        }
        if (Player.TryGetComponent<PlayerUnitMoveManagementScript>(out PUMMS))
        {

        }
    }
    public void SetAsteroids(List<GameObject> LargeAsteroids, List<GameObject> MiddleAsteroids, List<GameObject> SmallAsteroids)
    {
        this.LargeAsteroids = LargeAsteroids;
        this.MiddleAsteroids = MiddleAsteroids;
        this.SmallAsteroids = SmallAsteroids;
    }
    public void SetWreckage(List<GameObject> AbandonedWreckage, GameObject AbandonedColony)
    {
        this.AbandonedWreckage = AbandonedWreckage;
        this.AbandonedColony = AbandonedColony;
    }
//以下、PlayableAssetで呼び出されるメソッド
    /// <summary>
    /// 敵機のイベント操作を行うオブジェクトをセットする。基本的に雑魚敵登場時の威嚇射撃や移動などの制御を行うためにセットする
    /// </summary>
    /// <param name="Enemy"></param>
    public void AddEnemy(GameObject Enemy)
    {
        RefineEnemyUnitAttackManagementScript ReEUAMS;
        if (Enemy.TryGetComponent<RefineEnemyUnitAttackManagementScript>(out ReEUAMS))
        {
            ReEUAMSList.Add(ReEUAMS);
        }
        EnemyUnitMoveManagementScript EUMMS;
        if (Enemy.TryGetComponent<EnemyUnitMoveManagementScript>(out EUMMS))
        {
            EUMMSList.Add(EUMMS);
        }
    }
    public void ClearEnemyList()
    {
        EUMMSList.Clear();
        ReEUAMSList.Clear();
    }
    /// <summary>
    /// 敵機のイベント操作を行うオブジェクトをセットする。基本的にボス登場時の威嚇射撃や移動などの制御を行うためにセットする
    /// </summary>
    /// <param name="Boss"></param>
    public void SetBoss(GameObject Boss)
    {
        if (Boss.TryGetComponent<RefineEnemyUnitAttackManagementScript>(out BossReEUAMS))
        {

        }
        if (Boss.TryGetComponent<EnemyUnitMoveManagementScript>(out BossEUMMS))
        {

        }
    }
    /// <summary>
    /// 横パーツのパージイベント
    /// </summary>
    public void Player_PurgeSideParts()
    {
        PartSlot[] partsArray = RePUDMS.GetPartSlotList();
        if (partsArray.Count() == 0) { return; }
        ReversibleConnectionPartsController LeftRCPC =
            partsArray[2].GetPart() as ReversibleConnectionPartsController ??
            partsArray[1].GetPart() as ReversibleConnectionPartsController ??
            partsArray[3].GetPart() as ReversibleConnectionPartsController ;
        ReversibleConnectionPartsController RightRCPC =
            partsArray[6].GetPart() as ReversibleConnectionPartsController ??
            partsArray[7].GetPart() as ReversibleConnectionPartsController ??
            partsArray[5].GetPart() as ReversibleConnectionPartsController;
        LeftRCPC?.GetActiveJointLink().PurgeProcess();
        RightRCPC?.GetActiveJointLink().PurgeProcess();
        StartCoroutine(RePUDMS.SetUnitData());
    }
    /// <summary>
    /// Stopが呼び出されるまでずっと画面上からアステロイドを下に流す
    /// </summary>
    public void FlowAsteroids()
    {

    }
    /// <summary>
    /// アステロイドが流れるのを止める（これが呼び出された時点で出現させるのを停止し、出現しているものが流れきったら終了）
    /// </summary>
    public void StopFlowingAsteroids()
    {

    }
}
