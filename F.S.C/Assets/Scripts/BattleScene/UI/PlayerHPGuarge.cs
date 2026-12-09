using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class PlayerHPGuarge : MonoBehaviour
{
    [SerializeField] private LineRenderer forGuargeFrame; // 円を描画するための LineRenderer
    [SerializeField] private LineRenderer forGuarge;
    [SerializeField,Range(1,100)] private float radius = 1;       // 円の半径
    [SerializeField,Range(1,100)] private float lineWidth = 1;    // 円の線の太さ
    private int segments = 300;
    private int degOffset = 30;
    private Coroutine HPChangeCoroutine;
    private float currentHPGuargeRatio = 1;
    private RectTransform rectTransform;
    [SerializeField,ReadOnly]private Vector2 MouseWorldPosition;
    [SerializeField,ReadOnly]private GameObject Player;
    public void SetPlayer(GameObject inputPlayer)
    {
        Player = inputPlayer;
    }
    private void Reset()
    {
        forGuargeFrame = GetComponent<LineRenderer>();
    }

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }
    private void LateUpdate()
    {
        MouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition); //+Camera.main.transform.position;
        GuargeFrame();
        HPGuarge(currentHPGuargeRatio);
    }

    private void GuargeFrame()
    {
        int frameSegment = segments + 10;
        forGuargeFrame.startWidth = lineWidth*transform.localScale.x;
        forGuargeFrame.endWidth = lineWidth*transform.localScale.x;
        forGuargeFrame.positionCount = frameSegment;
        forGuargeFrame.numCapVertices = 10;
        forGuargeFrame.loop = false;
        forGuargeFrame.useWorldSpace = true; // transform.localScale を適用するため

        var points = new Vector3[frameSegment];
        int offSet = -10;
        for (var i = 0; i < frameSegment; i++)
        {
            //ゲージを反時計回りに増やしたいので
            //var rad = Mathf.Deg2Rad * (i + degOffset -5 + Player.transform.rotation.eulerAngles.z);
            //var x = MouseWorldPosition.x-Mathf.Sin(rad) * radius*transform.localScale.x;
            //var y = MouseWorldPosition.y+Mathf.Cos(rad) * radius*transform.localScale.y;
            var x = MouseWorldPosition.x + (-frameSegment/ 2 + i)/20 ;
            var y = MouseWorldPosition.y + offSet;
            points[i] = new Vector3(x, y, 0);
        }
        forGuargeFrame.startColor = new Color(0,0,0,0.7f);
        forGuargeFrame.endColor = new Color(0,0,0,0.7f);
        forGuargeFrame.SetPositions(points);
    }
    public void HPChange(float inputHPRatio)
    {
        Debug.LogAssertion(inputHPRatio);
        if (HPChangeCoroutine != null)
        {
            StopCoroutine(HPChangeCoroutine);
        }
        HPChangeCoroutine = StartCoroutine(HPGuargeAnim(inputHPRatio));
    }
    private IEnumerator HPGuargeAnim(float inputHPRatio)
    {
        float ratio = currentHPGuargeRatio;
        DOVirtual.Float(
            ratio,
            inputHPRatio,
            1.0f,
            value => { currentHPGuargeRatio = value; }
        ).SetEase(Ease.OutCubic);
        yield return new WaitForSeconds(1.0f);
    }
    /// <summary>
    /// 変更時にゲージを変更
    /// </summary>
    /// <param name="inputHPRatio"></param>
    private void HPGuarge(float inputHPRatio)
    {
        int HPSegment = (int)(segments * inputHPRatio);
        forGuarge.startWidth = lineWidth * 0.5f*transform.localScale.x;
        forGuarge.endWidth = lineWidth * 0.5f*transform.localScale.x;
        if(HPSegment>0)forGuarge.positionCount = HPSegment;
        else forGuarge.positionCount = 0;
        forGuarge.numCapVertices = 10;
        forGuarge.loop = false;
        forGuarge.useWorldSpace = true; // transform.localScale を適用するため
        var points = new Vector3[HPSegment];
        int offSet = -10;
        for (var i = 0; i < HPSegment; i++)
        {
            //ゲージを反時計回りに増やしたいので
            //var rad = Mathf.Deg2Rad * (i + degOffset + Player.transform.rotation.eulerAngles.z);
            //var x =  MouseWorldPosition.x -Mathf.Sin(rad) * radius*transform.localScale.x;
            //var y =  MouseWorldPosition.y +Mathf.Cos(rad) * radius*transform.localScale.y;
            var x = MouseWorldPosition.x + (-segments / 2 + i)/22;
            var y = MouseWorldPosition.y + offSet;
            points[i] = new Vector3(x, y, 0);
        }
        forGuarge.startColor = Color.red;
        forGuarge.endColor = new Color(
            inputHPRatio > 0.5f ? 2 - (inputHPRatio * 2) : 1,
            inputHPRatio > 0.5f ? 1 : (inputHPRatio * 2),
            0);
        forGuarge.SetPositions(points);
    }
}
