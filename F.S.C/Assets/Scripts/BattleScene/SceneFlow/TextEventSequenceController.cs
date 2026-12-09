using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;
using System.IO;
/// <summary>
/// 何をするのかはTimeLineAssetでここのpublic関数を呼び出し、どのテキストを見せるかはシーン呼び出し時にGFMとかから変数にSetterで格納する
/// </summary>
public class TextEventSequenceController : MonoBehaviour
{
    [SerializeField, ReadOnly] TextAsset StartText;
    [SerializeField, ReadOnly] List<TextAsset> WaveTextList;
    [SerializeField, ReadOnly] TextAsset ClearText;
    [SerializeField, ReadOnly] TextAsset FailureText;
    [SerializeField] TextMeshProUGUI SpeakerName;
    [SerializeField] TextMeshProUGUI AnyMessage;
    private Coroutine _showCoroutine;
    public void SetText(TextAsset startText, List<TextAsset> waveTextList, TextAsset clearText, TextAsset failureText)
    {
        StartText = startText;
        WaveTextList = waveTextList;
        ClearText = clearText;
        FailureText = failureText;
    }
    public void ShowStartMessage()
    {
        Debug.LogWarning("HHHHHHH");
        StartCoroutine(ShowAnyMessage(StartText));
    }
    public void ShowClearMessage()
    {
        StartCoroutine(ShowAnyMessage(ClearText));
    }
    public void ShowFailureMessage()
    {
        StartCoroutine(ShowAnyMessage(FailureText));
    }
    public void ShowWaveMessage(int waveNum)
    {
        if (WaveTextList.Count < waveNum) { return; }
        StartCoroutine(ShowAnyMessage(WaveTextList[waveNum - 1]));
    }
    /// <summary>
    /// 文字送り演出を表示する
    /// </summary>
    private IEnumerator ShowAnyMessage(TextAsset textAsset)
    {
        Debug.LogWarning("HHHHHHA");
        RectTransform rectTransform = GetComponent<RectTransform>();
        AnyMessage.color = Color.white;
        AnyMessage.text = " ";
        rectTransform.DOScaleY(1, 0.3f);
        // 前回の演出処理が走っていたら、停止
        if (_showCoroutine != null)
        {
            StopCoroutine(_showCoroutine);
        }
        // １文字ずつ表示する演出のコルーチンを実行する
        _showCoroutine = StartCoroutine(ShowText(textAsset, AnyMessage));
        yield return _showCoroutine;
        Debug.LogWarning("HHHHHHF");
        SpeakerName.DOColor(new Color(1, 1, 1, 0), 0.5f);
        AnyMessage.DOColor(new Color(1, 1, 1, 0), 0.5f);
    }
    /// <summary>
    /// 読み込んだテキストデータを基に発言者を表示して発言内容を1文字ずつ表示する
    /// </summary>
    /// <param name="textAsset"></param>
    /// <returns></returns>
    private IEnumerator ShowText(TextAsset textAsset, TextMeshProUGUI uGUI)
    {
        Debug.LogWarning("HHHHHHB");
        TextAsset Tx = textAsset;
        StringReader Reader = new StringReader(Tx.text);
        if (Reader != null)
        {
            string Line;
            uGUI.maxVisibleCharacters = 0;
            //読み込めるかどうか判定
            Debug.LogWarning("HHHHHHC");
            while (Reader.Peek() > -1)
            {
                //1行ずつ読み込み
                //以下コメントアウトはフォーマット
                //話者名,本文だよ\n本文の二行目だね
                Line = Reader.ReadLine();
                //セル毎に分ける
                string[] Splits = Line.Split(',');
                //0列目は話者名に格納
                SpeakerName.text = Splits[0];
                //\nを改行文字として変換
                //1列目は会話内容として格納
                Splits[1] = Splits[1].Replace("\\n", "\n");
                uGUI.text = Splits[1];
                //会話内容を一文字ずつ表示するコルーチン
                int textLength = uGUI.text.Length;
                for (int i = 0; i < textLength; i++)
                {
                    Debug.LogWarning("HHHHHHD");
                    uGUI.maxVisibleCharacters = i;
                    Debug.Log("DDD" + uGUI.maxVisibleCharacters);
                    char c = uGUI.text[i];
                    float wait = 0.05f;
                    if (c == '\n') wait = 0.5f;
                    else if (c == '、') wait = 0.3f;
                    else if (char.IsWhiteSpace(c)) wait = 0.3f;
                    yield return new WaitForSeconds(wait);
                }
                //uGUI.maxVisibleCharacters = textLength;
                yield return new WaitForSeconds(0.5f);
            }
        }
        Debug.LogWarning("HHHHHHE");
    }
}
