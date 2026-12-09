using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FSCGeneral;

public class RefineSpawnSystem : MonoBehaviour
{
    private List<RefineEnemyUnitDestroyManagementScript> InstReEUDMSList = new List<RefineEnemyUnitDestroyManagementScript>();
    private List<EnemyUnitMoveManagementScript> InstEUMMSList = new List<EnemyUnitMoveManagementScript>();
    private List<RefineEnemyUnitAttackManagementScript> InstReEUAMSList = new List<RefineEnemyUnitAttackManagementScript>();
    /// <summary>
    /// プレイヤーの戦闘力と一番近い戦闘力の機体が出撃する（ステータスだけ弄った機体ではなく、特性の違う敵を出現させる形。強い敵ほど鹵獲パーツも凄い）
    /// </summary>
    /// <param name="playerCombatPower"></param>
    /// <param name="inputReEUDMSList"></param>
    /// <returns></returns>
    public List<RefineEnemyUnitDestroyManagementScript> Spawn(float playerCombatPower, List<RefineEnemyUnitDestroyManagementScript> inputReEUDMSList, Vector3[] InstPosList)
    {
        InstReEUDMSList.Clear();
        InstEUMMSList.Clear();
        InstReEUAMSList.Clear();
        //リストに格納してあるユニットは全生成
        for (int i = 0; i < inputReEUDMSList.Count; i++)
        {
            //生成位置はカメラを中心とする
            Vector3 InstPos = Camera.main.ViewportToWorldPoint(new Vector3(InstPosList[i].x, InstPosList[i].y) + new Vector3(0, 0, 10));
            Quaternion InstRot = Quaternion.Euler(new Vector3(0, 0, InstPosList[i].z));
            //取得したウェーブの敵機を生成する（生成場所の計算も済ませる）
            if (i < (int)GSetting.UniqueMagicNumber.WaveEnemyListLength)
            {
                GameObject Enemy = Instantiate(inputReEUDMSList[i], InstPos * 1.2f, InstRot).gameObject;
                InstReEUDMSList.Add(Enemy.GetComponent<RefineEnemyUnitDestroyManagementScript>());
                InstEUMMSList.Add(Enemy.GetComponent<EnemyUnitMoveManagementScript>());
                InstReEUAMSList.Add(Enemy.GetComponent<RefineEnemyUnitAttackManagementScript>());
            }
            if (i >= InstPosList.Length) { Debug.LogWarning("ウェーブの敵機数がウェーブの座標数より多いです"); break; }//生成座標の配列の外にアクセスしないようにするため
        }

        return InstReEUDMSList;
    }
    /// <summary>
    /// 敵機をスポーン。Boundsの中で生成
    /// </summary>
    /// <param name="playerCombatPower"></param>
    /// <param name="inputReEUDMSList"></param>
    /// <param name="spawnBounds"></param>
    /// <returns></returns>
    public List<RefineEnemyUnitDestroyManagementScript> Spawn(float playerCombatPower, List<RefineEnemyUnitDestroyManagementScript> inputReEUDMSList, Bounds spawnBounds,GSetting.CombatFaseDiff_8Directions CFD8D)
    {
        Debug.LogAssertion("Test:SpS: " + spawnBounds.center + " " + spawnBounds.max + " " + spawnBounds.min);
        //Spawn位置がおかしい。今回追加したBounds及びcfd8dは正常なので生成座標決定アルゴリズムに問題あり
        InstReEUDMSList.Clear();
        InstEUMMSList.Clear();
        InstReEUAMSList.Clear();
        //ポアソン円盤サンプリングのアルゴリズムを参考に満遍なく敵を配置
        //Boundsの内側8割に絞る
        //範囲の格子は20四方（小型のザコ敵機は大体収まる大きさ）
        int x = (int)((spawnBounds.max.x - spawnBounds.min.x) * 0.8f) / 20;
        int y = (int)((spawnBounds.max.y - spawnBounds.min.y) * 0.8f) / 20;
        //Boundsから格子と二次元配列を対応
        GameObject[,] SpawnList = new GameObject[x, y];
        //リストに格納してあるユニットは全生成
        for (int i = 0; i < inputReEUDMSList.Count; i++)
        {
            //取得したウェーブの敵機を生成する（生成場所の計算も済ませる）
            if (i < (int)GSetting.UniqueMagicNumber.WaveEnemyListLength)
            {
                Vector3 InstPos = Camera.main.transform.position + new Vector3(0, 0, 10);
                Quaternion InstRot = Quaternion.Euler(new Vector3(0, 0, 0));
                switch (CFD8D)
                {
                    case GSetting.CombatFaseDiff_8Directions.Up:
                        {
                            InstRot = Quaternion.Euler(new Vector3(0, 0, 180));
                            break;
                        }
                    case GSetting.CombatFaseDiff_8Directions.Low:
                        {
                            InstRot = Quaternion.Euler(new Vector3(0, 0, 0));
                            break;
                        }
                    case GSetting.CombatFaseDiff_8Directions.Right:
                        {
                            InstRot = Quaternion.Euler(new Vector3(0, 0, 90));
                            break;
                        }
                    case GSetting.CombatFaseDiff_8Directions.Left:
                        {
                            InstRot = Quaternion.Euler(new Vector3(0, 0, -90));
                            break;
                        }
                    case GSetting.CombatFaseDiff_8Directions.UpperRight:
                        {
                            InstRot = Quaternion.Euler(new Vector3(0, 0, 135));
                            break;
                        }
                    case GSetting.CombatFaseDiff_8Directions.UpperLeft:
                        {
                            InstRot = Quaternion.Euler(new Vector3(0, 0, -135));
                            break;
                        }
                    case GSetting.CombatFaseDiff_8Directions.LowerRight:
                        {
                            InstRot = Quaternion.Euler(new Vector3(0, 0, 45));
                            break;
                        }
                    case GSetting.CombatFaseDiff_8Directions.LowerLeft:
                        {
                            InstRot = Quaternion.Euler(new Vector3(0, 0, -45));
                            break;
                        }
                    case GSetting.CombatFaseDiff_8Directions.None:
                        {
                            Debug.LogAssertion("戦闘エリアの8方向決定アルゴリズムが正しく呼ばれていないorアルゴリズムがおかしい");
                            break;
                        }
                }
                //Bounds内で乱数
                        //格子座標に当てはめる
                        //乱数再生成上限を上回るまで繰り返す
                int randomLimit = 30;
                int x_rand = 0;
                int y_rand = 0;
                int j = 0;
                for (j = 0; j < randomLimit; j++)
                {
                    x_rand = Random.Range(0, x);
                    y_rand = Random.Range(0, y);
                    //被るor隣の格子に格納済みなら乱数再生成=乱数値とその周囲の格子が全て未格納なら次のフローに
                    if (SpawnList[x_rand, y_rand] == null &&
                        SpawnList[x_rand + 1 < x ? x_rand + 1 : x_rand, y_rand] == null &&
                        SpawnList[x_rand - 1 >= 0 ? x_rand - 1 : x_rand, y_rand] == null &&
                        SpawnList[x_rand, y_rand + 1 < y ? y_rand + 1 : y_rand] == null &&
                        SpawnList[x_rand, y_rand - 1 >= 0 ? y_rand - 1 : y_rand] == null)
                    {
                        break;
                    }
                }
                Debug.LogAssertion("Test:ReSPS"+j);
                if (j >= randomLimit) { break; }//生成上限を超えてしまったのでこれ以上生成しない
                if (i == 0)
                {
                    x_rand = x / 2;y_rand = y / 2;
                }
                Vector3 offset = new Vector3(spawnBounds.min.x, spawnBounds.min.y);
                InstPos = new Vector3(
                    x_rand * 20 + (spawnBounds.max.x - spawnBounds.min.x) * 0.1f + Random.Range(-3, 3),
                    y_rand * 20 + (spawnBounds.max.y - spawnBounds.min.y) * 0.1f + Random.Range(-3, 3),
                    10)+ offset;
                GameObject Enemy = Instantiate(inputReEUDMSList[i], InstPos, InstRot).gameObject;
                SpawnList[x_rand, y_rand] = Enemy;
                InstReEUDMSList.Add(Enemy.GetComponent<RefineEnemyUnitDestroyManagementScript>());
                InstEUMMSList.Add(Enemy.GetComponent<EnemyUnitMoveManagementScript>());
                InstReEUAMSList.Add(Enemy.GetComponent<RefineEnemyUnitAttackManagementScript>());
            }
        }
        Debug.LogAssertion("Test:ReSPS"+InstReEUDMSList.Count+CFD8D);

        return InstReEUDMSList;
    }
    public List<RefineEnemyUnitDestroyManagementScript> Spawn(float playerCombatPower, List<RefineEnemyUnitDestroyManagementScript> inputReEUDMSList, Vector3[] InstPosList, Vector3 waveTargetPosition)
    {
        InstReEUDMSList.Clear();
        InstEUMMSList.Clear();
        InstReEUAMSList.Clear();
        Vector3 Camera2WTP = waveTargetPosition - Camera.main.transform.position;
        //リストに格納してあるユニットは全生成
        for (int i = 0; i < inputReEUDMSList.Count; i++)
        {
            //生成位置はWTPを中心とする
            Vector3 InstPos = Camera.main.ViewportToWorldPoint(new Vector3(InstPosList[i].x, InstPosList[i].y) + new Vector3(0, 0, 10)) + Camera2WTP;
            Quaternion InstRot = Quaternion.Euler(new Vector3(0, 0, InstPosList[i].z));
            //取得したウェーブの敵機を生成する（生成場所の計算も済ませる）
            if (i < (int)GSetting.UniqueMagicNumber.WaveEnemyListLength)
            {
                GameObject Enemy = Instantiate(inputReEUDMSList[i], InstPos * 1.2f, InstRot).gameObject;
                InstReEUDMSList.Add(Enemy.GetComponent<RefineEnemyUnitDestroyManagementScript>());
                InstEUMMSList.Add(Enemy.GetComponent<EnemyUnitMoveManagementScript>());
                InstReEUAMSList.Add(Enemy.GetComponent<RefineEnemyUnitAttackManagementScript>());
            }
            if (i >= InstPosList.Length) { Debug.LogWarning("ウェーブの敵機数がウェーブの座標数より多いです"); break; }//生成座標の配列の外にアクセスしないようにするため
        }
        return InstReEUDMSList;
    }
    public List<RefineEnemyUnitDestroyManagementScript> GetReEUDMS()
    {
        return InstReEUDMSList;
    }
    public List<EnemyUnitMoveManagementScript> GetEUMMS()
    {
        return InstEUMMSList;
    }
    public List<RefineEnemyUnitAttackManagementScript> GetReEUAMS()
    {
        return InstReEUAMSList;
    }
}
