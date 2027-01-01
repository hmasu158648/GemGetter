namespace GemCorrecter
{
  using UnityEngine;
  using DG.Tweening;

  /// <summary>
  /// このスクリプトを付けたオブジェクトを、横方向にくるくる回しながら上下に動かします。
  /// 宝石やスペシャルアイテムなどを、ゲーム画面で目立たせたいときに使います。
  /// </summary>
  public class DoRotateHorizontal : MonoBehaviour
  {

    [Header("回転の設定")]
    [Tooltip("オブジェクトが横方向に1回転するまでの秒数です。数字を小さくすると速く回ります。")]
    [SerializeField] float duration = 5f;

    [Header("上下移動の設定")]
    [Tooltip("今いる場所から、上にどれだけ動くかを決めます。")]
    [SerializeField] float moveYDistance = 5f;

    [Tooltip("上まで動くまでの秒数です。数字を小さくすると速く上下します。")]
    [SerializeField] float moveYDuration = 1f;

    /// <summary>
    /// ゲームが始まったときに1回だけ呼ばれます。
    /// ここで「ずっと回る動き」と「ずっと上下する動き」を始めます。
    /// </summary>
    void Start()
    {
      // Y軸を中心に360度回します。
      // FastBeyond360 は「360度以上の回転もそのまま回す」という意味です。
      transform.DOLocalRotate(new Vector3(0, 360, 0), duration, RotateMode.FastBeyond360)
               // -1 は「終わらずにずっと繰り返す」という意味です。
               // Incremental は、前の回転に次の回転を足していく設定です。
               .SetLoops(-1, LoopType.Incremental)
               // Linear にすると、途中で速くなったり遅くなったりせず同じ速さで回ります。
               .SetEase(Ease.Linear);

      // Y方向に moveYDistance だけ動かします。
      transform.DOLocalMoveY(moveYDistance, moveYDuration)
               // SetRelative にすると、ワールドの高さではなく「今いる場所から上へ」という動きになります。
               .SetRelative()
               // Yoyo にすると、上へ行ったあと同じ道を戻ります。
               .SetLoops(-1, LoopType.Yoyo)
               // InOutSine にすると、動き始めと止まる直前が少しなめらかになります。
               .SetEase(Ease.InOutSine);
    }
  }
}
