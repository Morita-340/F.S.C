using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
/// <summary>
/// 敵全滅を目的とするウェーブ
/// </summary>
[Serializable]
[CreateAssetMenu(fileName = "RefineWaveData", menuName = "CreateRefineWaveData/敵撃破ウェーブ")]
public class DefeatAllEnamy : RefineWaveData
{
    [SerializeField]
    List<RefineEnemyUnitDestroyManagementScript> instantiableEnemyList = new List<RefineEnemyUnitDestroyManagementScript>();
    DefeatAllEnemyRunTime DAERT;
    //色んなルール（変数）を記述
    public override IWaveRuntime InitialSetting(RefineBattleSceneFlowManager ReBSFM, RefinePlayerUnitDestroyManagementScript inputRePUDMS,MainCameraController MCC,PlayerMovableAreaInWave PMAIW)
    {
        Debug.LogWarning("WWWWWWWW");
        DAERT = ReBSFM.AddComponent<DefeatAllEnemyRunTime>();
        waveRuntime = DAERT;
        DAERT.InitialSetting(
            inputRePUDMS,
            instantiableEnemyList,
            GetSelectedWaveShapePreset(),
            PMAIW,
            PostCombatFaseAreaBounds,
            CurrentCombatFaseAreaBounds);
        waveRuntime.CameraFocusObject(CameraFocus,MCC);
        return DAERT;
    }
    public override void DestroyProcess(RefineBattleSceneFlowManager ReBSFM)
    {
        DAERT.DestroyProcess();
        Destroy(DAERT);
    }
    public override string GetGoalText()
    {
        return GoalText;
    }
    public override string GetExplainText()
    {
        return ExplainText;
    }
    public override Vector2 GetExplainTexPos()
    {
        return ExplainTexPos;
    }
}
