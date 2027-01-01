namespace GemCorrecter
{
  using System.Collections;
  using System.Collections.Generic;
  using UnityEngine.UI;
  using UnityEngine;
  using DG.Tweening;

  /// <summary>
  /// 画面に赤いダメージ演出を出すためのスクリプトです。
  /// </summary>
  /// <remarks>
  /// 被弾した瞬間に赤い色を強く出し、
  /// そのあと少しずつ透明に戻して「ダメージを受けた感じ」を見せます。
  /// </remarks>
  public class DamageRed : MonoBehaviour
  {
    [Header("UI References")]
    [Tooltip("ダメージ時に赤くする画像です。")]
    [SerializeField] Image DamageImg;
    [Tooltip("HP 表示を包んでいる Canvas です。")]
    [SerializeField] Canvas hpWrapper;

    // HP 表示の揺れに使う RectTransform です。
    private RectTransform hpRect;

    /// <summary>
    /// 開始時に、演出に使う部品を準備します。
    /// </summary>
    void Start()
    {
      // 最初は赤い画像を完全に透明にしておきます。
      DamageImg.color = Color.clear;

      // 揺らしたい HP 表示の RectTransform を取っておきます。
      hpRect = hpWrapper.GetComponent<RectTransform>();
    }

    /// <summary>
    /// 毎フレーム、赤い表示を少しずつ消していきます。
    /// </summary>
    void Update()
    {
      DamageImg.color = Color.Lerp(DamageImg.color, Color.clear, Time.deltaTime);
    }

    /// <summary>
    /// ダメージを受けたときに、赤い点滅と揺れを出します。
    /// </summary>
    public void DamageRedFlashing()
    {
      // まずは赤い画像をはっきり見せて、被弾をすぐ分かるようにします。
      DamageImg.color = new Color(0.7f, 0, 0, 0.7f);

      // HP 表示を少し揺らして、衝撃があった感じを足します。
      hpRect.DOShakePosition(0.5f, 20f, 20, 90, false, true);
    }
  }
}
