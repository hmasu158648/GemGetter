namespace GemCorrecter
{
  using System.Collections;
  using UnityEngine;

  /// <summary>
  /// 敵の見た目を点滅させて、危険そうに見せるスクリプトです。
  /// </summary>
  /// <remarks>
  /// 彩度を時間に合わせてゆっくり上下させ、
  /// 白っぽい色から赤い色へ変わることで危険な見た目を作ります。
  /// </remarks>
  public class EnemyRedFlash : MonoBehaviour
  {
    [Header("Material")]
    [Tooltip("点滅させるマテリアルです。未設定なら Renderer から自動取得します。")]
    public Material potionMaterial;

    [Header("Blink Settings")]
    [Tooltip("明るさが変わる速さです。")]
    [SerializeField] float blinkSpeed = 1.0f;
    [Tooltip("一番暗いときの明るさです。")]
    [SerializeField] float minValue = 0.0f;
    [Tooltip("一番明るいときの明るさです。")]
    [SerializeField] float maxValue = 1.0f;

    /// <summary>
    /// マテリアルを準備して、点滅を始めます。
    /// </summary>
    void Start()
    {
      if (potionMaterial == null)
      {
        // 未設定なら、Renderer から現在のマテリアルを取ります。
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
          // material を使うことで、この場で使う見た目だけを変更できます。
          potionMaterial = renderer.material;
        }
      }

      // 毎フレーム色の強さを計算するコルーチンを開始します。
      StartCoroutine(BlinkingValue());
    }

    /// <summary>
    /// 色の明るさをゆっくり変えて、点滅して見せます。
    /// </summary>
    /// <returns>Unity が使うコルーチンです。</returns>
    IEnumerator BlinkingValue()
    {
      while (true)
      {
        // 0 から 1 の間でゆれる値を作ります。
        float t = (Mathf.Sin(Time.time * blinkSpeed) + 1) / 2;

        // ゆれる値を、設定した最小彩度から最大彩度へ変換します。
        float value = Mathf.Lerp(minValue, maxValue, t);

        // 赤系の色を保ったまま、鮮やかさだけを変えて危険そうに見せます。
        potionMaterial.SetColor("_Color", ConvertHsvToRgb(0f, value, 1f));
        yield return null;
      }
    }

    /// <summary>
    /// HSV の値を Unity の Color に変換します。
    /// </summary>
    /// <param name="h">色相です。</param>
    /// <param name="s">彩度です。</param>
    /// <param name="v">明るさです。</param>
    /// <returns>変換した色です。</returns>
    Color ConvertHsvToRgb(float h, float s, float v)
    {
      // Unity の標準色として使える形に変換します。
      return Color.HSVToRGB(h, s, v);
    }
  }
}
