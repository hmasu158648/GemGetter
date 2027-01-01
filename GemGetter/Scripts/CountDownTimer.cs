namespace GemCorrecter
{
  using UnityEngine;
  using UnityEngine.UI;

  /// <summary>
  /// 制限時間を減らし、時間切れ時のシーン遷移を管理するクラスです。
  /// </summary>
  public class CountDownTimer : MonoBehaviour
  {
    /// <summary>
    /// シーン遷移を担当するオブジェクトです。
    /// </summary>
    [Header("参照設定")]
    [Tooltip("時間切れ時のシーン遷移を担当する SceneChangeManager です。")]
    [SerializeField] SceneChangeManager sceneChangeManagerReference;

    /// <summary>
    /// スコア管理を担当するオブジェクトです。
    /// </summary>
    [Tooltip("時間切れ時にスコアを保存する ScoreManager です。")]
    [SerializeField] ScoreManager scoreManagerReference;

    [HideInInspector]
    [SerializeField] GameObject sceneManager;
    [HideInInspector]
    [SerializeField] GameObject scoreManager;

    /// <summary>
    /// HP状態を確認するためのコンポーネントです。
    /// </summary>
    [Tooltip("HP_Control を設定します。HP0時は時間切れ遷移をしません。")]
    [SerializeField] HP_Control HP_Control;

    /// <summary>
    /// タイマー表示に使うUIテキストです。
    /// </summary>
    [Header("タイマー表示設定")]
    [Tooltip("残り時間を表示する Text を設定します。")]
    public Text countDownText;

    /// <summary>
    /// 残り時間（秒）です。初期値は60秒です。
    /// </summary>
    [Tooltip("現在の残り時間（秒）です。")]
    public float timeRemaining = 60f;

    /// <summary>
    /// すでにシーン遷移を開始したかどうかのフラグです。
    /// </summary>
    bool isSceneChange = false;

    private SceneChangeManager SceneChangeManagerReference
    {
      get
      {
        if (sceneChangeManagerReference != null)
        {
          return sceneChangeManagerReference;
        }

        return sceneManager != null ? sceneManager.GetComponent<SceneChangeManager>() : null;
      }
    }

    private ScoreManager ScoreManagerReference
    {
      get
      {
        if (scoreManagerReference != null)
        {
          return scoreManagerReference;
        }

        return scoreManager != null ? scoreManager.GetComponent<ScoreManager>() : null;
      }
    }

    /// <summary>
    /// 毎フレーム呼ばれ、残り時間の更新と時間切れ判定を行います。
    /// </summary>
    void Update()
    {
      if (timeRemaining > 0)
      {
        // フレーム時間ぶんだけ残り時間を減らす。
        timeRemaining -= Time.deltaTime;

        // 画面表示を更新する（小数は四捨五入して整数表示）。
        countDownText.text = "じかん: " + Mathf.RoundToInt(timeRemaining).ToString();
      }
      else if (!isSceneChange && !HP_Control.GetIsHpZero())
      {
        // 時間切れで、まだ遷移しておらず、HP0でもない場合にクリア遷移を行う。
        ChangeScene();
      }
    }

    /// <summary>
    /// 時間切れ時のシーン遷移処理です。
    /// スコア保存後にゲームクリア遷移を開始します。
    /// </summary>
    void ChangeScene()
    {
      // 重複実行を防ぐため、先にフラグを立てる。
      isSceneChange = true;

      // 遷移前にスコアを保存する。
      ScoreManager resolvedScoreManager = ScoreManagerReference;
      if (resolvedScoreManager != null)
      {
        resolvedScoreManager.SaveScore();
      }
      else
      {
        Debug.LogWarning($"{nameof(CountDownTimer)}: ScoreManager が設定されていません。", this);
      }

      // 画面フェード付きでGameClearへ遷移する。
      SceneChangeManager resolvedSceneChangeManager = SceneChangeManagerReference;
      if (resolvedSceneChangeManager != null)
      {
        resolvedSceneChangeManager.OnTransitionToGameClear();
      }
      else
      {
        Debug.LogWarning($"{nameof(CountDownTimer)}: SceneChangeManager が設定されていません。", this);
      }
    }

    /// <summary>
    /// 残り時間を増やします。
    /// </summary>
    /// <param name="increaseTime">加算したい秒数です。</param>
    public void TimerIncrease(float increaseTime)
    {
      this.timeRemaining += increaseTime;
    }

    /// <summary>
    /// 現在の残り時間（秒）を返します。
    /// </summary>
    public float GetTimeRemaining()
    {
      return this.timeRemaining;
    }

    /// <summary>
    /// シーン遷移を開始済みかどうかを返します。
    /// </summary>
    public bool GetIsSceneChange()
    {
      return this.isSceneChange;
    }
  }
}
