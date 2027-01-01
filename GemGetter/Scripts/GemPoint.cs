namespace GemCorrecter
{
  using UnityEngine;

  /// <summary>
  /// 宝石ごとの獲得点数を保持します。
  /// </summary>
  /// <remarks>
  /// 宝石の種類ごとにこの値を変えると、取ったときのスコアを簡単に調整できます。
  /// </remarks>
  public class GemPoint : MonoBehaviour
  {
    /// <summary>
    /// カゴに入ったときに加算する点数です。
    /// </summary>
    public int points = 10;
  }
}
