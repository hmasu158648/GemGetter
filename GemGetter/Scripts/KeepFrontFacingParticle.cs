namespace GemCorrecter
{
  using UnityEngine;

  /// <summary>
  /// パーティクルや板ポリが、常にカメラの正面を向くようにするスクリプトです。
  /// </summary>
  /// <remarks>
  /// 画面に対して見え方が薄くなったり横を向いたりしないように、
  /// カメラの向きに合わせて回転を調整します。
  /// </remarks>
  public class KeepFrontFacingParticle : MonoBehaviour
  {
    /// <summary>
    /// 正面を合わせたい相手のカメラです。未設定なら Main Camera を使います。
    /// </summary>
    [SerializeField] private Camera targetCamera;
    /// <summary>
    /// true のときはカメラの方向を向き、false のときは元の向きに戻します。
    /// </summary>
    [SerializeField] private bool faceCamera = true;
    /// <summary>
    /// カメラにぴったり合わせたあと、さらに足したい角度です。
    /// </summary>
    [SerializeField] private Vector3 eulerOffset = Vector3.zero;

    // faceCamera をオフにしたときに戻す基準角度を保持する。
    private Quaternion initialWorldRotation;

    /// <summary>
    /// 開始時の向きを記録して、あとで元に戻せるようにします。
    /// </summary>
    private void Awake()
    {
      // シーン開始時のワールド回転を記録しておく。
      initialWorldRotation = transform.rotation;
    }

    /// <summary>
    /// ほかの移動や回転が終わったあとで、最後に見た目の向きを整えます。
    /// </summary>
    private void LateUpdate()
    {
      if (faceCamera)
      {
        if (targetCamera == null)
        {
          // 未設定ならメインカメラを自動で使う。
          targetCamera = Camera.main;
        }

        if (targetCamera == null)
        {
          // 使用できるカメラがなければ回転を更新しない。
          return;
        }

        // カメラと同じ向きに合わせ、必要なら Inspector の補正角度も足します。
        transform.rotation = targetCamera.transform.rotation * Quaternion.Euler(eulerOffset);
      }
      else
      {
        // 自動追従を止めたときは、開始時の向きを基準に補正角度だけ反映します。
        transform.rotation = initialWorldRotation * Quaternion.Euler(eulerOffset);
      }
    }
  }
}
