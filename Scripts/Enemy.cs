namespace GemCorrecter
{
  using UnityEngine;

  /// <summary>
  /// モンスターがプレイヤーへ与えるダメージ量を保持します。
  /// </summary>
  /// <remarks>
  /// モンスターごとにこの値を変えると、当たったときに減る HP の大きさを調整できます。
  /// </remarks>
  public class Enemy : MonoBehaviour
  {
    /// <summary>
    /// カゴに入ったときに減らす HP 量です。
    /// </summary>
    public float enemyAttackPoint = 0.1f;
  }
}
