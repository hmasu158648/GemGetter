namespace GemCorrecter
{
  using System.Collections;
  using UnityEngine;

  /// <summary>
  /// アイテムを点滅させて、目立たせるためのスクリプトです。
  /// </summary>
  /// <remarks>
  /// 明るさを時間に合わせてゆっくり上下させることで、
  /// アイテムが光っているような見た目を作ります。
  /// </remarks>
  public class BlinkingEffect : MonoBehaviour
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

      // 毎フレーム明るさを計算するコルーチンを開始します。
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

        // ゆれる値を、設定した最小明るさから最大明るさへ変換します。
        float value = Mathf.Lerp(minValue, maxValue, t);

        // 白黒の明るさだけを変えて、点滅しているように見せます。
        potionMaterial.SetColor("_Color", ConvertHsvToRgb(0f, 0f, value));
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
