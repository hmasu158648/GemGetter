namespace GemCorrecter
{
  using System.Collections;
  using System.Collections.Generic;
  using UnityEngine;
  using UnityEngine.UI;
  using DG.Tweening;

  /// <summary>
  /// プレイヤーHPの増減と、HPが0になったときの処理を管理するクラスです。
  /// </summary>
  public class HP_Control : MonoBehaviour
  {
    /// <summary>
    /// HP表示用のスライダーです。
    /// </summary>
    [Header("参照設定")]
    [Tooltip("HP表示に使う Slider を設定します。")]
    [SerializeField] Slider slider;

    /// <summary>
    /// シーン遷移を担当するマネージャーです。
    /// </summary>
    [Tooltip("ゲームオーバー遷移を呼ぶ SceneChangeManager を設定します。")]
    [SerializeField] SceneChangeManager sceneChangeManager;

    /// <summary>
    /// スコア保存を担当するマネージャーです。
    /// </summary>
    [Tooltip("スコア保存に使う ScoreManager を設定します。")]
    [SerializeField] ScoreManager scoreManager;

    /// <summary>
    /// タイマー状態を参照するコンポーネントです。
    /// </summary>
    [Tooltip("タイマーによるシーン遷移済みかを確認する CountDownTimer です。")]
    [SerializeField] CountDownTimer countDownTimer;

    /// <summary>
    /// 効果音を再生するコンポーネントです。
    /// </summary>
    [Tooltip("プレイヤー被弾音などを再生する SEAudio です。")]
    [SerializeField] SEAudio seAudio;

    /// <summary>
    /// HPスライダーが動く時間（秒）です。
    /// </summary>
    [Header("HPアニメーション設定")]
    [Tooltip("HPバーの変化にかかる時間（秒）です。")]
    [SerializeField] private float duration = 0.5f;

    /// <summary>
    /// HPが0になったかどうかを記録します。
    /// </summary>
    private bool isHpZero = false;

    /// <summary>
    /// HPを回復中かどうかを記録します。
    /// </summary>
    private bool isHpRecovering;

    /// <summary>
    /// 開始時にHPを満タン（1）へ初期化します。
    /// </summary>
    void Start()
    {
      slider.value = 1;
    }

    /// <summary>
    /// 受けたダメージ量だけHPを減らします。
    /// </summary>
    /// <param name="enemyAttackValue">敵の攻撃による減少量です。</param>
    public void DecreaseHP(float enemyAttackValue)
    {
      // すでにHPが0以下なら、これ以上減らす処理はしない。
      if (slider.value > 0)
      {
        // 新しいHP値を計算する。
        float newValue = slider.value - enemyAttackValue;

        // HPバーをなめらかに動かす。
        slider.DOValue(newValue, duration).SetEase(Ease.Linear);

        // HPが0以下で、タイマー起因のシーン遷移中でなければゲームオーバーへ進む。
        if (newValue <= 0 && !countDownTimer.GetIsSceneChange())
        {
          seAudio.PlayPlayerCryVoiceSE();
          isHpZero = true;

          // 表示上は確実に0へ固定する。
          slider.value = 0;

          // シーン遷移前にスコアを保存する。
          scoreManager.SaveScore();
          sceneChangeManager.OnTransitionToGameOver();
        }
      }
    }

    /// <summary>
    /// HPを満タンまで回復します。
    /// </summary>
    public void AllRecoverHP()
    {
      this.isHpRecovering = true;

      // 回復アニメーションが終わったら、回復中フラグを戻す。
      slider.DOValue(1, duration).SetEase(Ease.Linear).OnComplete(() =>
      {
        this.isHpRecovering = false;
      });
    }

    /// <summary>
    /// HPが0かどうかを返します。
    /// </summary>
    public bool GetIsHpZero()
    {
      return this.isHpZero;
    }

    /// <summary>
    /// HPを回復中かどうかを返します。
    /// </summary>
    public bool GetIsHpRecovering()
    {
      return this.isHpRecovering;
    }
  }
}
