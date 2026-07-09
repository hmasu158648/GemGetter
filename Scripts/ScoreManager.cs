namespace GemCorrecter
{
  using UnityEngine;
  using UnityEngine.UI;
  using UnityEngine.SceneManagement;
  using DG.Tweening;

  /// <summary>
  /// スコアの数値と、画面に出す表示を管理するスクリプトです。
  /// </summary>
  /// <remarks>
  /// 実際のスコア値と、画面にアニメーション表示する途中の値を分けて持つことで、
  /// 点数が増えたときに数字がなめらかに変わるようにしています。
  /// </remarks>
  public class ScoreManager : MonoBehaviour
  {
    // ゲーム全体で共有されるスコアです。
    public static int score = 0;
    // 画面にゆっくり出すための表示用スコアです。
    private int displayScore = 0;

    [Header("UI")]
    [Tooltip("スコアを表示する Text コンポーネントです。")]
    public Text scoreText;

    /// <summary>
    /// 開始時にスコア表示を初期化します。
    /// </summary>
    void Awake()
    {
      // メインゲームに入った直後は、前回のプレイの点数を残さないように 0 点へ戻します。
      if (SceneManager.GetActiveScene().name == "Main")
      {
        score = 0;
      }

      // 画面に見せる途中の点数も 0 にして、最初の表示をそろえます。
      displayScore = 0;
      scoreText.text = "スコア : " + displayScore + "てん";
    }

    /// <summary>
    /// スコアを指定された量だけ増やします。
    /// </summary>
    /// <param name="amount">増やす点数です。</param>
    public void AddScore(int amount)
    {
      // まずは本当のスコアを増やします。
      score += amount;

      // 点数表示用のアニメーションを順番にまとめる入れ物を作ります。
      Sequence sequence = DOTween.Sequence();

      // 表示用の数字を少しずつ増やし、画面の文字もそれに合わせて更新します。
      sequence.Append(DOTween.To(() => displayScore, x => displayScore = x, score, 0.5f)
          .OnUpdate(() =>
          {
            // 毎フレームここが呼ばれ、画面の数字がなめらかに増えて見えます。
            scoreText.text = "スコア : " + displayScore + "てん";
          }));

      // 同時に文字を少し大きくして、点数を取ったことが目で分かるようにします。
      sequence.Insert(0, scoreText.transform.DOScale(Vector3.one * 1.2f, 0.2f).SetEase(Ease.OutQuad));
      sequence.Append(scoreText.transform.DOScale(Vector3.one, 0.2f).SetEase(Ease.InQuad));
    }

    /// <summary>
    /// 現在のスコアをセーブデータに保存します。
    /// </summary>
    public void SaveScore()
    {
      // リザルト画面など別のシーンでも使えるように保存します。
      PlayerPrefs.SetInt("SCORE", score);
    }
  }
}
