using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class DefeatAllEnemyRunTime : IWaveRuntime
{

    public void InitialSetting(RefinePlayerUnitDestroyManagementScript inputRePUDMS,
                            List<RefineEnemyUnitDestroyManagementScript> EUDMSList,
                            Vector3[] InstPosList,
                            PlayerMovableAreaInWave inputPMAIW,
                            Bounds PostCombatFaseAreaBounds,
                            Bounds CurrentCombatFaseAreaBounds)
    {
        RePUDMS = inputRePUDMS;
        ReSpS = this.AddComponent<RefineSpawnSystem>();
        Init(EUDMSList,inputPMAIW,PostCombatFaseAreaBounds,CurrentCombatFaseAreaBounds);
        initialSettingFlag = true;
    }
    protected override void DetermineSuccessORFailure()
    {
        if (SpawnedEnemyList.All(x => x == null)) successFlag = true;
        base.DetermineSuccessORFailure();
    }
    protected override void Update()
    {
        base.Update();
    }
    public override void DestroyProcess()
    {
        base.DestroyProcess();
    }
}
