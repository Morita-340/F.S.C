using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
[RequireComponent(typeof(SpriteRenderer))]
public class VisibleBeacon : MonoBehaviour
{
    private WaveTargetArea WTA;
    private SpriteRenderer BeaconBodySR;
    private SpriteRenderer LampSR;
    private bool flashFlag = true;
    [SerializeField,ReadOnly]private bool visibleFlag = false;
    private BoolEdgeTrigger visibleTrigger;
    private void Start()
    {
        WTA = transform.parent.GetComponent<WaveTargetArea>();
        BeaconBodySR = GetComponent<SpriteRenderer>();
        LampSR = transform.GetChild(0).GetComponent<SpriteRenderer>();
        //LampSR.color = Color.red;
        visibleTrigger = new BoolEdgeTrigger(() => visibleFlag);
    }
    private void Update()
    {
        visibleTrigger.Update();
        if (BeaconBodySR.isVisible)
        {
            visibleFlag = true;
        }
        if (visibleTrigger.Rising())
        {
            NotificationPlayerArriveAtWaveTargetPoint();
        }
    }
    private void NotificationPlayerArriveAtWaveTargetPoint()
    {
        flashFlag = false;
        //LampSR.color = Color.cyan;
        //WTA.NotifyPlayerArrivedAtTargetPosition();
    }
    public IEnumerator WaveEndProcess()
    {
        //LampSR.DOColor(new Color(0, 0, 0, 0), 1.0f);
        yield return new WaitForSeconds(1.0f);
        Destroy(this.gameObject);
    }
}
