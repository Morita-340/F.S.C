using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// ジョイント出来るのはPassiveJointUnitとの対のみ
/// </summary>

public class ActiveJointUnit : JointUnit
{
    private Coroutine AttachEffectCoroutine;
    [SerializeField] Animator AttachEffectAnimator;
    public void AttachEffectActive()
    {
        if (AttachEffectCoroutine != null)
        {
            StopCoroutine(AttachEffectCoroutine);
        }
        AttachEffectCoroutine = StartCoroutine(AttachEffectPlay());
    }
    private IEnumerator AttachEffectPlay()
    {
        AttachEffectAnimator.gameObject.SetActive(false);
        AttachEffectAnimator.gameObject.SetActive(true);
        yield return new WaitUntil(() => AttachEffectAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1);
        AttachEffectAnimator.gameObject.SetActive(false);
    }
    public void PurgeProcess()
    {
        PassiveJointUnit passiveJointUnit = ThisUnitData.ReturnFourWayLink()[1]?.ReturnThisUnit() as PassiveJointUnit;
        passiveJointUnit?.PurgeEffectActive();
        isPrime = false;
        DestroyUnit();
    }
}
