using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

/// <summary>
/// 基本的に機体後方（Back,BackRightLeft）に装着し、前進時のみブースターを吹かす。登場時の演出で使うだけの予定だが、何かの機会で移動速度向上パーツ（効果時間有限）として使うかも
/// </summary>
public class BoosterParts : ReversibleConnectionPartsController, PartConnectToUI_IF
{
    [SerializeField] GameObject BackAugmentor;
    /// <summary>
    /// 呼び出されている間、閾値までアフターバーナーが伸びる
    /// サイズが閾値に到達すると少し縮み再び伸びるので炎が靡く演出代わりに使える
    /// 閾値より大きい場合は縮む
    /// </summary>
    /// <param name="Augmentor">対象のアフターバーナー</param>
    /// <param name="maxAugmentorScale">伸びの上限</param>
    private void EffectIncrease(GameObject Augmentor, float maxAugmentorScale)
    {
        if (maxAugmentorScale <= 0) { Debug.LogAssertion("Invalid inputValue"); return; }
        float yLocalScale = Augmentor.transform.localScale.y;
        float xLocalScale = 1f;
        if (yLocalScale < maxAugmentorScale)
        {
            yLocalScale += 0.1f;
            Augmentor.transform.localScale = new Vector3(xLocalScale,
                                                        yLocalScale,
                                                        Augmentor.transform.localScale.z);
        }
        else
        {
            if (yLocalScale > 0.2f)
            {
                Augmentor.transform.localScale = new Vector3(xLocalScale,
                                                            maxAugmentorScale - 0.2f,
                                                            Augmentor.transform.localScale.z);
            }
            else
            {
                Augmentor.transform.localScale = new Vector3(xLocalScale,
                                                            0,
                                                            Augmentor.transform.localScale.z);
            }
        }
    }
    /// <summary>
    /// 細長くアフターバーナーを伸ばしたいときに使う
    /// </summary>
    /// <param name="Augmentor"></param>
    /// <param name="maxAugmentorScale"></param>
    private void EffectTinyIncrease(GameObject Augmentor, float maxAugmentorScale, float minWidthScale)
    {
        if (maxAugmentorScale <= 0 || minWidthScale <= 0) { Debug.LogAssertion("Invalid inputValue"); return; }
        float yLocalScale = Augmentor.transform.localScale.y;
        float xLocalScale = Augmentor.transform.localScale.x;
        if (xLocalScale > minWidthScale)
        {
            xLocalScale -= 0.05f;
            Augmentor.transform.localScale = new Vector3(xLocalScale,
                                                        yLocalScale,
                                                        Augmentor.transform.localScale.z);
        }
        if (yLocalScale < maxAugmentorScale)
        {
            yLocalScale += 0.1f;
            Augmentor.transform.localScale = new Vector3(xLocalScale,
                                                        yLocalScale,
                                                        Augmentor.transform.localScale.z);
        }
        else
        {
            if (yLocalScale > 0.2f)
            {
                Augmentor.transform.localScale = new Vector3(xLocalScale,
                                                            maxAugmentorScale - 0.2f,
                                                            Augmentor.transform.localScale.z);
            }
            else
            {
                Augmentor.transform.localScale = new Vector3(xLocalScale,
                                                            0,
                                                            Augmentor.transform.localScale.z);
            }
        }
    }
    /// <summary>
    /// 呼び出されると即座に引数のサイズまでアフターバーナーが伸びる
    /// </summary>
    /// <param name="Augmentor"></param>
    /// <param name="augmentorScale"></param>
    private void EffectIncreaseRapidly(GameObject Augmentor, float augmentorScale)
    {
        Augmentor.transform.localScale = new Vector3(Augmentor.transform.localScale.x,
                                                    augmentorScale,
                                                    Augmentor.transform.localScale.z);
    }
    private IEnumerator EfefctReduction(GameObject Augmentor)
    {
        Augmentor.transform.DOScaleY(0, 0.2f);
        yield return new WaitUntil(() => Augmentor.transform.localScale.y == 0);
    }
    public void SetPartIcon(Sprite sprite)
    {
        PartIconSprite = sprite;
    }
    public Sprite GetThisPartIcon()
    {
        return PartIconSprite;
    }
    /// <summary>
    /// 武装UIにパラメータを渡す用のメソッド
    /// </summary>
    public (bool, float) GetActionProperty()
    {
        return (GetInRange(), GetNowChargeTime());
    }
    public bool GetInRange()
    {
        if (ChildAttackUnitList?.Count == 0) { return false; }
        foreach (var AU in ChildAttackUnitList)
        {
            if (AU == null) { continue; }
            if (AU.InRange()) { return true; }
        }
        return false;
    }
    public float GetNowChargeTime()
    {
        if (ChildAttackUnitList?.Count == 0) { return 0; }
        foreach (var AU in ChildAttackUnitList)
        {
            if (AU == null) { continue; }
            return AU.GetAttackTimeOffset();
        }
        return 0;
    }
    public float GetMaxChargeTime()
    {
        if (ChildAttackUnitList?.Count == 0) { return 1; }
        foreach (var AU in ChildAttackUnitList)
        {
            if (AU == null) { continue; }
            return AU.GetAttackTimeOffset();
        }
        return 1;
    }
    public void IgniteBoost()
    {
        EffectTinyIncrease(BackAugmentor, 1f, 0.3f);
    }
    public void MoveForward()
    {
        //Debug.LogWarning("AAAAAAA");
        EffectIncrease(BackAugmentor, 1f);
    }
    /// <summary>
    /// 引数のサイズまで即座に伸びる
    /// </summary>
    /// <param name="inputBoostEfficiency"></param>
    public void MoveForward(float inputBoostEfficiency){
        float boostEfficiency = inputBoostEfficiency;
        if(boostEfficiency <= 0)boostEfficiency = 0.1f;
        StartCoroutine(EfefctReduction(BackAugmentor));
    }
    public void Idle()
    {
        StartCoroutine(EfefctReduction(BackAugmentor));
    }
}
