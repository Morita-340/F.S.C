using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FSCGeneral;
using System;

public class UnitData
{
    public UnitData(UnitBase thisUnit, int ShapeType, bool Prime, Action inputUpperSparkEffectActive, Action inputDownerSparkEffectActive, Action inputRightSparkEffectActive, Action inputLeftSparkEffectActive)
    {
        //thisUnit = ThisUnit;
        //upperUnit = UpperUnit;
        //downerUnit = DownerUnit;
        //rightUnit = RightUnit;
        //leftUnit = LeftUnit;
        //ShapeType = ShapeTypeNum;
        ThisUnit = thisUnit;
        ShapeTypeNum = ShapeType;
        isPrime = Prime;
        UpperSparkEffectActive = inputUpperSparkEffectActive;
        DownerSparkEffectActive = inputDownerSparkEffectActive;
        RightSparkEffectActive = inputRightSparkEffectActive;
        LeftSparkEffectActive = inputLeftSparkEffectActive;
    }
    private UnitData UpperUnit;
    private UnitData DownerUnit;
    private UnitData RightUnit;
    private UnitData LeftUnit;
    //データベースのキー扱い
    private UnitBase ThisUnit;
    private int MaxHitPoint;
    private float AttackPower;
    public bool dividable = false;
    public int ShapeTypeNum;
    public bool isPrime;
    //探索時に探索済みであるかを判別してもらう
    public bool AlreadySearch = false;
    private Action UpperSparkEffectActive;
    private Action DownerSparkEffectActive;
    private Action RightSparkEffectActive;
    private Action LeftSparkEffectActive;
    public UnitBase ReturnThisUnit()
    {
        return ThisUnit;
    }
    public List<UnitData> ReturnFourWayLink(){
        List<UnitData> ReturnFourWayLink = new List<UnitData>(){UpperUnit,DownerUnit,RightUnit,LeftUnit};
        return ReturnFourWayLink;
    }
    public void ReRegistFourWayLink(UnitBase upperUnit,UnitBase downerUnit,UnitBase rightUnit,UnitBase leftUnit){
        UpperUnit   = upperUnit?.   GetThisUnitData();
        DownerUnit  = downerUnit?.  GetThisUnitData();
        RightUnit   = rightUnit?.   GetThisUnitData();
        LeftUnit    = leftUnit?.    GetThisUnitData();
    }
    /// <summary>
    /// 自身と紐づけられたUnitのHitPointが0になった場合に呼び出され周囲から自分へのLinkを削除する処理
    /// </summary>
    public void DeleteFourWayLink(){
        if(UpperUnit != null)UpperUnit.DeleteDestroyUnitLink(this);
        if(DownerUnit != null)DownerUnit.DeleteDestroyUnitLink(this);
        if(RightUnit != null)RightUnit.DeleteDestroyUnitLink(this);
        if(LeftUnit != null)LeftUnit.DeleteDestroyUnitLink(this);
    }
    /// <summary>
    /// DeleteFourWayLinkを拡張。データのdividableがfalse即ち分離対象に選ばれていなければdividableなunitとのリンクを相互で削除する
    /// これによりdividableなユニットのリンクをコアから独立させることが出来る
    /// </summary>
    public void DeleteFourWayLinkThatIsNotDividable(){
        if(UpperUnit?.dividable == false){
            UpperUnit.DeleteDestroyUnitLink(this);
            UpperUnit = null;}
        if(DownerUnit?.dividable == false){
            DownerUnit.DeleteDestroyUnitLink(this);
            DownerUnit = null;}
        if(RightUnit?.dividable == false){
            RightUnit.DeleteDestroyUnitLink(this);
            RightUnit = null;}
        if(LeftUnit?.dividable == false){
            LeftUnit.DeleteDestroyUnitLink(this);
            LeftUnit = null;}
    }
    /// <summary>
    /// DeleteFourWayLink内でのみ呼び出され周囲のUnitの自分へのLinkを削除する
    /// </summary>
    /// <param name="DestroyUnitData"></param>
    protected void DeleteDestroyUnitLink(UnitData DestroyUnitData){
        if (UpperUnit == DestroyUnitData)
        {
            UpperUnit = null;
            UpperSparkEffectActive.Invoke();
        }
        else if (DownerUnit == DestroyUnitData)
        {
            DownerUnit = null;
            DownerSparkEffectActive.Invoke();
        }
        else if (RightUnit == DestroyUnitData)
        {
            RightUnit = null;
            RightSparkEffectActive.Invoke();
        }
        else if (LeftUnit == DestroyUnitData)
        {
            LeftUnit = null;
            LeftSparkEffectActive.Invoke();
        }
        else
        {
            if (ThisUnit == null)
            {
                FieldManager FM = FieldManager.GetInstance();
                FM.DeleteData(this);
            }
            else if (ThisUnit.gameObject == null)
            {
                FieldManager FM = FieldManager.GetInstance();
                FM.DeleteData(this);
            }
            else { Debug.LogWarning("DeleteDestroyUnitLink Was Called but DestroyUnitData isNot in" + ThisUnit.gameObject.name); }
        }
        return;
    }
}
