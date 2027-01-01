namespace GemCorrecter
{
  using UnityEngine;

  /// <summary>
  /// 画面外の破棄エリアに入った落下物を、Tag の種類に応じて削除します。
  /// </summary>
  public class DisposalGems : MonoBehaviour
  {
    /// <summary>
    /// この破棄エリアに入ったら消したい Tag の一覧です。
    /// </summary>
    [SerializeField]
    private string[] destroyTags =
    {
      "Gems",
      "Monster",
      "ClockItem",
      "Big_Potion",
      "HP_Potion",
      "SpecialItem",
      "GoldRing"
    };

    /// <summary>
    /// 何かが破棄エリアに入ったとき、その種類を見て必要なら削除します。
    /// </summary>
    /// <param name="other">このエリアに入ってきたオブジェクトです。</param>
    private void OnTriggerEnter(Collider other)
    {
      // 配列に登録してある Tag だけを消し、関係ない物は残します。
      foreach (string tagName in destroyTags)
      {
        if (other.CompareTag(tagName))
        {
          // 対象の種類だったので、画面外に出た物として削除します。
          Destroy(other.gameObject);
          return;
        }
      }
    }
  }
}
