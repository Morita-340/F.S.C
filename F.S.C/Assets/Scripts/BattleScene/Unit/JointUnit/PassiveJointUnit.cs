using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// ジョイント出来るのはActiveJointUnitとの対のみ
/// ファンクションパーツに配置する場合（PassieJointUnitは一つしか置かない）は(0,0,0)に配置して基準とすること
/// </summary>
public class PassiveJointUnit : JointUnit
{
    private Coroutine PurgeEffectCoroutine;
    [SerializeField] Animator PurgeEffectAnimator;
    public void PurgeEffectActive()
    {
        if (PurgeEffectCoroutine != null)
        {
            StopCoroutine(PurgeEffectCoroutine);
        }
        PurgeEffectCoroutine = StartCoroutine(PurgeEffectPlay());
    }
    private IEnumerator PurgeEffectPlay()
    {
        PurgeEffectAnimator.gameObject.SetActive(false);
        PurgeEffectAnimator.gameObject.SetActive(true);
        yield return new WaitUntil(() => PurgeEffectAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1);
        PurgeEffectAnimator.gameObject.SetActive(false);
    }
}
