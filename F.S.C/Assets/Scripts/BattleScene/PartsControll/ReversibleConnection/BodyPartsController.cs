using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BodyPartsController :ReversibleConnectionPartsController
{
    /// <summary>
    /// 機体撃墜時に必ず破損する場所。ボス撃破時に派手に壊れてほしいので、BodyPart内のユニットを選択する
    /// </summary>
    [SerializeField] List<UnitBase> DestroyBodyUnitListWhenMachineDestroyed = new List<UnitBase>();
    public void DestroyUnitWhenCoreDestroyed()
    {
        if(DestroyBodyUnitListWhenMachineDestroyed.Count ==0){ return; }
        foreach (UnitBase unitBase in DestroyBodyUnitListWhenMachineDestroyed)
        {
            unitBase.HPZero();
        }
    }
    public override void DestroyProcess(UnitData DeleteData, bool inputIsDead)
    {
        DestroyBodyUnitListWhenMachineDestroyed.Remove(DeleteData.ReturnThisUnit());
        base.DestroyProcess(DeleteData, inputIsDead);
    }
    protected override void CountNOFU()
    {
        if (initialFlag)
        {
            numOfInitialFunctionUnit = 0;
            for (int i = 0; i < transform.childCount; i++)
            {
                if (transform.GetChild(i).GetComponent<CoreBase>())
                {
                    numOfInitialFunctionUnit++;
                }
            }
            numOfFunctionUnit = numOfInitialFunctionUnit;
        }
        else
        {
            numOfFunctionUnit = 0;
            for (int i = 0; i < transform.childCount; i++)
            {
                if (transform.GetChild(i).GetComponent<CoreBase>())
                {
                    numOfFunctionUnit++;
                }
            }
        }
    }  
}
