using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FSCGeneral;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
[CreateAssetMenu(fileName = "BattleStageData", menuName = "CreateBattleStageData")]
public class BattleStageData : ScriptableObject
{
    [SerializeField]
    private List<RefineWaveData> WaveDataList = new List<RefineWaveData>();
    [SerializeField]
    private string StageName;
    [SerializeField, TextArea]
    private string StageSummary;
    [SerializeField, TextArea]
    private string StageAdvise;
    [SerializeField]
    private Vector3 afterCleared1stMovePos;
    [SerializeField]
    private Vector3 afterClearedLastMovePos;
    [SerializeField]
    private bool StageAlreadyCleared = false;
    [SerializeField]
    private GSetting.SceneName scene;
    [SerializeField] TextAsset StartText;
    [SerializeField] List<TextAsset> WaveTextList;
    [SerializeField] TextAsset ClearText;
    [SerializeField] TextAsset FailureText;
    [SerializeField] PlayableAsset StartPerformanceA;
    [SerializeField] PlayableAsset StartPerformanceB;
    [SerializeField] List<PlayableAsset> WavePerformanceS;
    [SerializeField] PlayableAsset ClearPerformance;
    [SerializeField] PlayableAsset FailurePerformance;
    /// <summary>
    /// アステロイド大
    /// </summary>
    [SerializeField] private List<GameObject> LargeAsteroids = new List<GameObject>();
    /// <summary>
    /// アステロイド中
    /// </summary>
    [SerializeField] private List<GameObject> MiddleAsteroids = new List<GameObject>();
    /// <summary>
    /// アステロイド小
    /// </summary>
    [SerializeField] private List<GameObject> SmallAsteroids = new List<GameObject>();
    /// <summary>
    /// 残骸色々
    /// </summary>
    [SerializeField] private List<GameObject> AbandonedWreckage = new List<GameObject>();
    /// <summary>
    /// 廃棄コロニー
    /// </summary>
    [SerializeField] private GameObject AbandonedColony;

    public List<RefineWaveData> GetWaveDataList()
    {
        return WaveDataList;
    }
    public string GetStageName()
    {
        return StageName;
    }
    public string GetStageSummary()
    {
        return StageSummary;
    }
    public string GetStageAdvise()
    {
        return StageAdvise;
    }
    public Vector3 GetAfterCleared1stMovePos()
    {
        return afterCleared1stMovePos;
    }
    public Vector3 GetAfterClearedLastMovePos()
    {
        return afterClearedLastMovePos;
    }
    public GSetting.SceneName GetSceneName()
    {
        return scene;
    }
    public TextAsset GetStartText()
    {
        return StartText;
    }
    public List<TextAsset> GetWaveTextList()
    {
        return WaveTextList;
    }
    public TextAsset GetClearText()
    {
        return ClearText;
    }
    public (List<GameObject>, List<GameObject>, List<GameObject>) GetAsteroidsList()
    {
        return (LargeAsteroids, MiddleAsteroids, SmallAsteroids);
    }
    public (List<GameObject>, GameObject) GetWreckage()
    {
        return (AbandonedWreckage, AbandonedColony);
    }
    public (TextAsset, List<TextAsset>, TextAsset, TextAsset) GetPerformanceText()
    {
        return (StartText, WaveTextList, ClearText, FailureText);
    }
    public PlayableAsset GetStartPerformA()
    {
        return StartPerformanceA;
    }
    public PlayableAsset GetStartPerformB()
    {
        return StartPerformanceB;
    }
    public List<PlayableAsset> GetWavePerform()
    {
        return WavePerformanceS;
    }
    public PlayableAsset GetClearPerform()
    {
        return ClearPerformance;
    }
    public PlayableAsset GetFailurePerform()
    {
        return FailurePerformance;
    }
}
