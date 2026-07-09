namespace GemCorrecter
{
  using System.Collections;
  using UnityEngine;
  using UnityEngine.UI;

  /// <summary>
  /// HP の残りに合わせて、顔の表情を切り替えるスクリプトです。
  /// </summary>
  /// <remarks>
  /// ダメージを受けた直後はいったん苦しい顔にし、
  /// 少し待ってから現在の HP に合う表情へ戻します。
  /// </remarks>
  public class FaceExpressionChange : MonoBehaviour
  {
    [Header("Face Sprites")]
    [Tooltip("HP が十分あるときに表示する顔です。")]
    [SerializeField] Sprite normalFace;
    [Tooltip("ダメージを受けた直後に表示する顔です。")]
    [SerializeField] Sprite hurtFace;
    [Tooltip("HP が少ないときに表示する顔です。")]
    [SerializeField] Sprite worryFace;
    [Tooltip("HP が 0 のときに表示する顔です。")]
    [SerializeField] Sprite cryFace;

    [Header("UI References")]
    [Tooltip("顔の画像を表示している SpriteRenderer です。")]
    [SerializeField] SpriteRenderer faceImage;
    [Tooltip("HP の残りを確認するための Slider です。")]
    [SerializeField] Slider slider;

    /// <summary>
    /// ダメージを受けた直後の顔に切り替えます。
    /// </summary>
    public void ChangeFace()
    {
      // まずは「苦しい顔」に切り替えます。
      faceImage.sprite = hurtFace;

      // 少し待ってから、HP に合った顔へ戻します。
      StartCoroutine(ResetFaceExpression());
    }

    /// <summary>
    /// 少し待ってから、HP の残りに合う表情へ戻します。
    /// </summary>
    /// <returns>Unity が使うコルーチンです。</returns>
    IEnumerator ResetFaceExpression()
    {
      // 少し間を置いて、表情が変わったことを見せます。
      yield return new WaitForSeconds(0.5f);

      if (slider.value > 0.5f)
      {
        // HP が多いなら、通常の顔に戻します。
        faceImage.sprite = normalFace;
      }
      else if (slider.value <= 0)
      {
        // HP が 0 なら、泣いた顔にします。
        faceImage.sprite = cryFace;
      }
      else if (slider.value <= 0.5f)
      {
        // HP が少ないなら、不安そうな顔にします。
        faceImage.sprite = worryFace;
      }
    }
  }
}
