using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FSCGeneral;

/// <summary>
/// 画面外マーカーの制御。シーン上のディレクトリ構造は
/// Coreユニット
/// -本コンポーネントの付いたオブジェクト（Camera.mainとCoreの位置関係からlocalRotetion.eularAngles.zとx,yのどちらかのpositionが決まる）
///     -敵機種判別アイコン（常にlocalRotetion.eularAngles.z = 0）
///     -距離表示スプライト1（Coreとカメラの距離に応じて表示するか決める）
///     -距離表示スプライト2（Coreとカメラの距離に応じて表示するか決める）
///     -距離表示スプライト3（Coreとカメラの距離に応じて表示するか決める）
///     -距離表示スプライト用背景スプライト（距離表示スプライトの表示個数は0~3個なので、0個の時を認識しやすくするために必要）
/// </summary>
public class OutDisplayBoundsMarker : MonoBehaviour
{
    /// <summary>
    /// 表示位置の計算で使用
    /// </summary>
    [SerializeField, ReadOnly] private Camera MainCamera;
    /// <summary>
    /// 表示位置の計算で使用
    /// </summary>
    [SerializeField, ReadOnly] private GameObject ParentCore;
    [SerializeField] private GameObject EnemyCategorySprite;
    [SerializeField] private GameObject[] DistanceSpritesArray = new GameObject[3];
    [SerializeField] private GameObject BackSpriteForDistanceSprites;
    [SerializeField, ReadOnly] private GSetting.OutDisplayBoundsMarkerPosition outDisplayBoundsMarkerPosition;
    [SerializeField, ReadOnly] bool Camera2CoreVecAbsSlope_Is_UpperThanDisplayAspectRatioSlope;
    /// <summary>
    /// カメラ（画面中心）からコアへ向かう線分ベクトル
    /// </summary>
    [SerializeField, ReadOnly] private Vector2 Camera2CoreVec;
    // Start is called before the first frame update
    void Start()
    {
        MainCamera = Camera.main;
        ParentCore = transform.parent.gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        transform.rotation = Quaternion.Euler(Vector3.zero);
        Camera2CoreVec = ParentCore.transform.position - MainCamera.transform.position;
        MarkerPosition();
        CameraCoreDistance();
    }
    /// <summary>
    /// このオブジェクトの配置座標を求める
    /// </summary>
    private void MarkerPosition()
    {
        //カメラ（画面中心）からコアへの傾き（の絶対値）が画面比（x:y=16:9なので9/16）より鋭いかの判断
        Camera2CoreVecAbsSlope_Is_UpperThanDisplayAspectRatioSlope
            = 9 * Mathf.Abs(Camera2CoreVec.x) < 16 * Mathf.Abs(Camera2CoreVec.y);
        //画面のどこに配置するのかを場合分け
        outDisplayBoundsMarkerPosition = GSetting.OutDisplayBoundsMarkerPosition.None;
        if (Camera2CoreVec.x >= 0)
        {
            //画面右上
            if (Camera2CoreVec.y >= 0)
            {
                if (Camera2CoreVecAbsSlope_Is_UpperThanDisplayAspectRatioSlope)
                {
                    outDisplayBoundsMarkerPosition = GSetting.OutDisplayBoundsMarkerPosition.UpSide;
                }
                else
                {
                    outDisplayBoundsMarkerPosition = GSetting.OutDisplayBoundsMarkerPosition.RightSide;
                }
            }//画面右下
            else
            {
                if (Camera2CoreVecAbsSlope_Is_UpperThanDisplayAspectRatioSlope)
                {
                    outDisplayBoundsMarkerPosition = GSetting.OutDisplayBoundsMarkerPosition.DownSide;
                }
                else
                {
                    outDisplayBoundsMarkerPosition = GSetting.OutDisplayBoundsMarkerPosition.RightSide;
                }
            }
        }
        else
        {
            //画面左上
            if (Camera2CoreVec.y >= 0)
            {
                if (Camera2CoreVecAbsSlope_Is_UpperThanDisplayAspectRatioSlope)
                {
                    outDisplayBoundsMarkerPosition = GSetting.OutDisplayBoundsMarkerPosition.UpSide;
                }
                else
                {
                    outDisplayBoundsMarkerPosition = GSetting.OutDisplayBoundsMarkerPosition.LeftSide;
                }
            }//画面左下
            else
            {
                if (Camera2CoreVecAbsSlope_Is_UpperThanDisplayAspectRatioSlope)
                {
                    outDisplayBoundsMarkerPosition = GSetting.OutDisplayBoundsMarkerPosition.DownSide;
                }
                else
                {
                    outDisplayBoundsMarkerPosition = GSetting.OutDisplayBoundsMarkerPosition.LeftSide;
                }
            }
        }
        //画面のどこに配置するかで計算方法を場合分け
        //カメラ-マーカー座標（画面の端の辺上なのでx,yのどちらかは既に決まっている）-コアの座標の3点のx,yどちらかの座標を用いて比率から計算（交点を方程式から求めるより現実的）
        switch (outDisplayBoundsMarkerPosition)
        {
            case GSetting.OutDisplayBoundsMarkerPosition.UpSide:
                {
                    transform.rotation = Quaternion.Euler(Vector3.zero);
                    float marker_Y_WorldPosition = MainCamera.ViewportToWorldPoint(Vector2.one).y;
                    float Camera2CoreDivededCamera2MarkerRatio_y
                        = Mathf.Abs(marker_Y_WorldPosition - MainCamera.transform.position.y) /Mathf.Abs(Camera2CoreVec.y);
                    if (Camera2CoreVec.x == 0)
                    {
                        transform.position = MainCamera.transform.position + new Vector3(0, marker_Y_WorldPosition, 5);
                    }
                    else
                    {
                        transform.position
                        = new Vector3(Camera2CoreVec.x * Camera2CoreDivededCamera2MarkerRatio_y + MainCamera.transform.position.x, marker_Y_WorldPosition, 5);
                    }
                    break;
                }
            case GSetting.OutDisplayBoundsMarkerPosition.DownSide:
                {
                    transform.rotation = Quaternion.Euler(new Vector3(0, 0, 180));
                    float marker_Y_WorldPosition = MainCamera.ViewportToWorldPoint(Vector2.zero).y;
                    float Camera2CoreDivededCamera2MarkerRatio_y
                        = Mathf.Abs(marker_Y_WorldPosition - MainCamera.transform.position.y) /Mathf.Abs(Camera2CoreVec.y);
                    if (Camera2CoreVec.x == 0)
                    {
                        transform.position = MainCamera.transform.position + new Vector3(0, marker_Y_WorldPosition, 5);
                    }
                    else
                    {
                        transform.position
                        = new Vector3(Camera2CoreVec.x * Camera2CoreDivededCamera2MarkerRatio_y + MainCamera.transform.position.x, marker_Y_WorldPosition, 5);
                    }
                    break;
                }
            case GSetting.OutDisplayBoundsMarkerPosition.RightSide:
                {
                    transform.rotation = Quaternion.Euler(new Vector3(0, 0, -90));
                    float marker_X_WorldPosition = MainCamera.ViewportToWorldPoint(Vector2.one).x;
                    float Camera2CoreDivededCamera2MarkerRatio_x
                        = Mathf.Abs(marker_X_WorldPosition - MainCamera.transform.position.x) /Mathf.Abs(Camera2CoreVec.x);
                    if (Camera2CoreVec.y == 0)
                    {
                        transform.position = MainCamera.transform.position + new Vector3(marker_X_WorldPosition,0, 5);
                    }
                    else
                    {
                        transform.position
                        = new Vector3(marker_X_WorldPosition, Camera2CoreVec.y * Camera2CoreDivededCamera2MarkerRatio_x + MainCamera.transform.position.y, 5);
                    }
                    break;
                }
            case GSetting.OutDisplayBoundsMarkerPosition.LeftSide:
                {
                    transform.rotation = Quaternion.Euler(new Vector3(0, 0, 90));
                    float marker_X_WorldPosition = MainCamera.ViewportToWorldPoint(Vector2.zero).x;
                    float Camera2CoreDivededCamera2MarkerRatio_x
                        = Mathf.Abs(marker_X_WorldPosition - MainCamera.transform.position.x) /Mathf.Abs(Camera2CoreVec.x);
                    if (Camera2CoreVec.y == 0)
                    {
                        transform.position = MainCamera.transform.position + new Vector3(marker_X_WorldPosition,0, 5);
                    }
                    else
                    {
                        transform.position
                        = new Vector3(marker_X_WorldPosition, Camera2CoreVec.y * Camera2CoreDivededCamera2MarkerRatio_x + MainCamera.transform.position.y, 5);
                    }
                    break;
                }
            default: break;
        }
    }
    private void CameraCoreDistance()
    {
        float distance = Camera2CoreVec.x * Camera2CoreVec.x + Camera2CoreVec.y * Camera2CoreVec.y;
        Vector2 displayEdge = MainCamera.ViewportToWorldPoint(Vector2.one) - MainCamera.transform.position;
        float displayEdgeDistance = displayEdge.x * displayEdge.x + displayEdge.y * displayEdge.y;
        if (distance > displayEdgeDistance * 16){
            DistanceSpritesArray[0].gameObject.SetActive(false);
            DistanceSpritesArray[1].gameObject.SetActive(false);
            DistanceSpritesArray[2].gameObject.SetActive(false);
        }else if (distance > displayEdgeDistance * 9){
            DistanceSpritesArray[0].gameObject.SetActive(true);
            DistanceSpritesArray[1].gameObject.SetActive(false);
            DistanceSpritesArray[2].gameObject.SetActive(false);
        }else if (distance > displayEdgeDistance * 4){
            DistanceSpritesArray[0].gameObject.SetActive(true);
            DistanceSpritesArray[1].gameObject.SetActive(true);
            DistanceSpritesArray[2].gameObject.SetActive(false);
        }else{
            DistanceSpritesArray[0].gameObject.SetActive(true);
            DistanceSpritesArray[1].gameObject.SetActive(true);
            DistanceSpritesArray[2].gameObject.SetActive(true);
        }
    }
}
