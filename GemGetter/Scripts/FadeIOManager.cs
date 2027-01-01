namespace GemCorrecter
{
  using UnityEngine;
  using DG.Tweening;

  /// <summary>
  /// 画面全体のフェードイン・フェードアウトを管理するクラスです。
  /// シーン切り替えの前後で画面をなめらかに暗転・明転させます。
  /// </summary>
  public class FadeIOManager : MonoBehaviour
  {
    /// <summary>
    /// フェード対象のUIグループです。
    /// Alpha を 0 にすると透明、1 にすると不透明になります。
    /// </summary>
    [Header("フェード対象設定")]
    [Tooltip("画面フェードに使う CanvasGroup を設定します。")]
    [SerializeField] private CanvasGroup canvasGroup;

    /// <summary>
    /// フェード時間（秒）です。
    /// 0 に近いほど速く、値が大きいほどゆっくり切り替わります。
    /// </summary>
    [Header("フェード時間設定")]
    [Tooltip("フェードにかける時間（秒）です。例: 1.5")]
    [SerializeField] private float fadeDuration = 1.5f;

    /// <summary>
    /// 画面を明るくして見える状態にします（フェードイン）。
    /// </summary>
    public void FadeIn()
    {
      // Alpha を 0 に向かって変化させ、画面を徐々に見えるようにする。
      canvasGroup.DOFade(0, fadeDuration);
    }

    /// <summary>
    /// 画面を暗くして隠す状態にします（フェードアウト）。
    /// </summary>
    public void FadeOut()
    {
      // Alpha を 1 に向かって変化させ、画面を徐々に隠す。
      canvasGroup.DOFade(1, fadeDuration);
    }

    /// <summary>
    /// 画面を暗くしたあとに処理を実行し、最後に明るく戻します。
    /// 例: シーン切り替えを暗転中に実行する。
    /// </summary>
    /// <param name="action">暗転完了後に実行したい処理です（省略可）。</param>
    public void FadeOutIn(TweenCallback action = null)
    {
      // 1. 画面を暗くする。
      // 2. 暗くなりきったら action を実行する。
      // 3. 最後に画面を明るく戻す。
      canvasGroup.DOFade(1, fadeDuration).OnComplete(() =>
      {
        action?.Invoke();
        FadeIn();
      });
    }

    /// <summary>
    /// どこからでも使える FadeIOManager の共通参照です。
    /// </summary>
    public static FadeIOManager instance;

    /// <summary>
    /// 最初に1回だけ呼ばれる初期化処理です。
    /// FadeIOManager がシーンをまたいで1つだけになるようにします。
    /// </summary>
    private void Awake()
    {
      // まだ管理役がいないなら、このオブジェクトを採用する。
      if (instance == null)
      {
        instance = this;

        // シーンが変わっても破棄されないようにする。
        DontDestroyOnLoad(this.gameObject);
      }
      else
      {
        // 2個目以降は不要なので破棄する。
        Destroy(this.gameObject);
      }
    }
  }
}
