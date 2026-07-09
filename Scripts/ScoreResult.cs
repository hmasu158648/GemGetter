namespace GemCorrecter
{
  using System.Collections;
  using System.Collections.Generic;
  using UnityEngine;
  using UnityEngine.UI;
  using DG.Tweening;
  using DG.Tweening.Core;
  using UnityEngine.SceneManagement;
  using UnityEngine.Serialization;

  /// <summary>
  /// リザルト画面で、スコア・ハイスコア・ランキング表示をまとめて動かすクラスです。
  /// 「点数を表示する」「ハイスコアを保存する」「ランキングを見せる」を担当します。
  /// </summary>
  public class ScoreResult : MonoBehaviour
  {
    [Header("ランキング表示件数")]
    [Tooltip("ランキングに表示・保存する件数です。通常は3のまま使います。")]
    [SerializeField] private int rankingCount = 3;

    [Header("スコア初期値")]
    [Tooltip("スコアをリセットしたときに入れる初期値です。通常は0を使います。")]
    [SerializeField] private int defaultScoreValue = 0;

    [Header("スコア文字フェード時間")]
    [Tooltip("スコア文字が見えるまでの時間（秒）です。")]
    [SerializeField] private float scoreFadeDuration = 0.7f;

    [Header("カウントアップ時間")]
    [Tooltip("スコア数字が増えきるまでの時間（秒）です。")]
    [SerializeField] private float countUpDuration = 1f;

    [Header("ポップ拡大時間")]
    [Tooltip("拡大・縮小アニメーションの1段あたりの時間（秒）です。")]
    [SerializeField] private float scaleUpDuration = 0.5f;

    [Header("非表示アルファ値")]
    [Tooltip("UIを隠すときの透明度です。0で完全に透明になります。")]
    [SerializeField] private float hiddenAlpha = 0f;

    [Header("表示アルファ値")]
    [Tooltip("UIを表示するときの透明度です。1で完全に表示されます。")]
    [SerializeField] private float visibleAlpha = 1f;

    [Header("ランキング表示待機時間")]
    [Tooltip("スコア演出のあと、ランキング表示を始めるまでの待ち時間（秒）です。")]
    [SerializeField] private float leaderBoardWaitSeconds = 1f;

    [Header("ランキング背景フェード時間")]
    [Tooltip("ランキング背景が表示されるまでの時間（秒）です。")]
    [SerializeField] private float leaderBoardFadeDuration = 1f;

    [Header("ランキング文字フェード時間")]
    [Tooltip("ランキングタイトルと各行テキストの表示時間（秒）です。")]
    [SerializeField] private float leaderBoardTitleFadeDuration = 0.5f;

    [Header("トロフィーポップ時間")]
    [Tooltip("トロフィーが拡大表示される時間（秒）です。")]
    [SerializeField] private float trophyPopDuration = 0.2f;

    // 紙吹雪を出す対象シーン名
    private const string GameClearSceneName = "GameClear";

    // UI 演出で使う拡大率（スコア / ハイスコア / トロフィー）
    private static readonly Vector3 ScorePopScale = Vector3.one * 1.2f;
    private static readonly Vector3 HiScoreStartScale = new Vector3(3f, 3f, 1f);
    private static readonly Vector3 TrophyShowScale = new Vector3(33.7f, 33.7f, 33.7f);

    // Inspector からつなぐ表示・音・演出オブジェクト
    [Header("スコア表示UI")]
    [SerializeField] Text scoreUI;
    [SerializeField] Text hiscoreUI;

    [Header("結果演出サウンド")]
    [FormerlySerializedAs("SE_audioSource")]
    [SerializeField] AudioSource resultSeSource;
    [FormerlySerializedAs("Hakusyu")]
    [SerializeField] AudioClip applauseClip;

    [Header("ハイスコア演出")]
    [FormerlySerializedAs("kamifubuki")]
    [SerializeField] GameObject confettiObject;

    [Header("ランキング表示")]
    [SerializeField] Image leaderBoardBGImage;
    [SerializeField] Text scoreRankingTitle;
    [SerializeField] Text[] leaderBoardScoreTexts; // 上位3件のスコア表示
    [FormerlySerializedAs("trophys")]
    [SerializeField] List<GameObject> trophies;


    // 今回プレイで取ったスコア
    private int score = 0;

    // これまでの最高スコア
    private int hiScore = 0;

    // 画面にアニメーション表示するための現在値（今回スコア）
    private int displayScore = 0;

    // 画面にアニメーション表示するための現在値（ハイスコア）
    private int displayHiScore = 0;

    /// <summary>
    /// 結果画面が開いたときに最初に1回だけ呼ばれます。
    /// 文字をいったん見えなくして、スコア表示を始める準備をします。
    /// </summary>
    private void Start()
    {
      // 1. Tween の初期化
      DOTween.Init();

      // 2. UI の初期状態を「見えない」にする
      HideResultUiAtStart();

      // 3. 保存済みのハイスコアを読み込んで表示テキストを準備
      HiScoreInit();

      // 4. 今回スコアのカウントアップ演出を開始
      AddScore();

      // 5. ランキング表示テキストを保存データに合わせて更新
      UpdateScoreUI();
    }

    /// <summary>
    /// 保存してあるハイスコアとランキングを0点に戻します。
    /// テストするときや、記録を初期化したいときに使います。
    /// </summary>
    public void ScoreReset()
    {
      // 1. ハイスコアを初期値に戻す
      ResetHiScoreToDefault();

      // 2. ランキング（上位3件）を初期値に戻す
      ResetRankingScoresToDefault();

      // 3. 画面のテキスト表示を保存データに合わせて更新する
      UpdateScoreUI();
    }

    /// <summary>
    /// 今回のスコアを読み込み、数字が増えるアニメーションで表示します。
    /// 表示後にハイスコア更新チェックへ進みます。
    /// </summary>
    public void AddScore()
    {
      // 1. 保存されている「今回のスコア」を読み込む
      score = ScoreStorage.LoadCurrentScore();

      // 2. 読み込んだスコアをランキング保存データにも反映する
      SaveScore(score);

      // 3. ここから見た目のアニメーションを作る
      Sequence sequence = DOTween.Sequence();

      // 4. 文字を表示しながら、数字を 0 から目標点まで増やす
      AppendFadeAndCountUpAnimation(
        sequence,
        scoreUI,
        () => displayScore,
        value =>
        {
          // 毎フレームこの中が呼ばれ、表示数字が少しずつ増える
          displayScore = value;
          SetScoreText(displayScore);
        },
        score);

      // 5. 文字を一瞬大きくして戻す（ポップ演出）
      AppendPopScaleAnimation(sequence, scoreUI.transform);

      // 6. スコア演出が終わったら、次にハイスコア判定へ進む
      sequence.OnComplete(() => { AddHiScore(); });
    }

    /// <summary>
    /// 今回のスコアがハイスコアを超えたかを判定します。
    /// 超えていたら保存して、演出を出してからランキングを表示します。
    /// </summary>
    public void AddHiScore()
    {
      // 今回スコアがハイスコア以下なら、記録更新はなし
      if (score <= hiScore)
      {
        // そのままランキング表示へ進む
        StartCoroutine(LeaderBoardDisplay());
        return;
      }

      // ここに来たら「新記録」なので、保存してお祝い演出を出す
      ApplyNewHiScore();
      ShowHiScoreCelebration();
    }

    /// <summary>
    /// 少し待ってから、ランキング掲示板を順番に表示します。
    /// </summary>
    private IEnumerator LeaderBoardDisplay()
    {
      // 1. 少し待ってから表示を開始
      yield return new WaitForSeconds(leaderBoardWaitSeconds);

      // 2. 背景とタイトルを表示
      Sequence sequence = CreateLeaderBoardHeaderSequence();

      // 3. ランキングの各行を1つずつ表示
      int rankingDisplayCount = GetRankingDisplayCount();
      for (int i = 0; i < rankingDisplayCount; i++)
      {
        AppendRankingEntryReveal(sequence, i);
      }
    }

    /// <summary>
    /// 保存されているランキングを読み込んで、画面の文字を更新します。
    /// </summary>
    public void UpdateScoreUI()
    {
      // 1. 保存済みのランキング点数を上位から読み込む
      List<int> rankingScores = ScoreStorage.LoadTopRankingScores(rankingCount);

      // 2. 画面に表示できる件数を決める
      int rankingTextCount = GetRankingTextCount();

      // 3. 1位から順番に、読み込んだ点数を表示する
      for (int i = 0; i < rankingTextCount; i++)
      {
        // i番目（0始まり）の点数を取り出す
        int rankingScore = rankingScores[i];

        // i番目の表示欄に文字をセットする
        SetRankingText(i, rankingScore);
      }
    }

    /// <summary>
    /// 新しいスコアをランキング（上位3件）に保存します。
    /// いったん4件にして並び替え、上から3件だけ残します。
    /// </summary>
    /// <param name="newScore">今回のスコア</param>
    public void SaveScore(int newScore)
    {
      List<int> scores = ScoreStorage.LoadTopRankingScores(rankingCount);

      // 新しい点数を入れて、高い順に並べる
      scores.Add(newScore);
      scores.Sort((a, b) => b.CompareTo(a));

      // 上位3件だけを保存し直す
      ScoreStorage.SaveTopRankingScores(scores, rankingCount, defaultScoreValue);
    }

    /// <summary>
    /// 画面を開いた直後の見た目をそろえるため、UIをいったん透明にします。
    /// </summary>
    private void HideResultUiAtStart()
    {
      // 1. スコア関連の文字を最初は見えないようにする
      SetTextAlpha(scoreUI, hiddenAlpha);
      SetTextAlpha(hiscoreUI, hiddenAlpha);

      // 2. ランキングの背景とタイトルも見えないようにする
      SetImageAlpha(leaderBoardBGImage, hiddenAlpha);
      SetTextAlpha(scoreRankingTitle, hiddenAlpha);

      // 3. ランキングの各行（1位、2位、3位...）も順番に見えないようにする
      for (int i = 0; i < GetRankingTextCount(); i++)
      {
        SetTextAlpha(leaderBoardScoreTexts[i], hiddenAlpha);
      }
    }

    /// <summary>
    /// 以前保存したハイスコアを読み込み、UIに表示します。
    /// </summary>
    private void HiScoreInit()
    {
      // 1. 保存してあるハイスコアを読み込む
      hiScore = ScoreStorage.LoadHiScore();

      // 2. 画面に出すための表示用変数にも同じ値を入れる
      displayHiScore = hiScore;

      // 3. ハイスコアの文字を作って画面に表示する
      SetHiScoreText(displayHiScore);
    }

    /// <summary>
    /// ハイスコアを初期値に戻して、表示テキストも同じ値にそろえます。
    /// </summary>
    private void ResetHiScoreToDefault()
    {
      // 1. ハイスコア本体の値を初期値に戻す
      hiScore = defaultScoreValue;

      // 2. 画面表示用の値も同じ初期値にそろえる
      displayHiScore = defaultScoreValue;

      // 3. 次回起動しても初期値になるように保存データを書き換える
      ScoreStorage.SaveHiScore(defaultScoreValue);

      // 4. 画面のハイスコア文字も初期値で表示し直す
      SetHiScoreText(defaultScoreValue);
    }

    /// <summary>
    /// 保存してあるランキングをすべて初期値に戻します。
    /// </summary>
    private void ResetRankingScoresToDefault()
    {
      ScoreStorage.ResetRankingScores(rankingCount, defaultScoreValue);
    }

    /// <summary>
    /// 今回のスコアを新しいハイスコアとして保存します。
    /// </summary>
    private void ApplyNewHiScore()
    {
      hiScore = score;
      ScoreStorage.SaveHiScore(hiScore);
    }

    /// <summary>
    /// ハイスコア更新時の見た目演出を再生します。
    /// 音・数字のアニメーション・紙吹雪をここで動かします。
    /// </summary>
    private void ShowHiScoreCelebration()
    {
      // 1. 新記録のお祝い音を1回だけ鳴らす
      resultSeSource.PlayOneShot(applauseClip);

      // 2. ハイスコア文字を大きい状態から始める（目立たせる準備）
      hiscoreUI.transform.localScale = HiScoreStartScale;

      // 3. ここからハイスコア演出の流れを作る
      Sequence sequence = DOTween.Sequence();

      // 4. 文字を表示しながら、数字を現在値から新ハイスコアまで増やす
      AppendFadeAndCountUpAnimation(
        sequence,
        hiscoreUI,
        () => displayHiScore,
        value =>
        {
          // 毎フレーム少しずつ数字を更新して表示する
          displayHiScore = value;
          SetHiScoreText(displayHiScore);
        },
        hiScore);

      // 5. 文字を一瞬大きくして戻す（ポップ演出）
      AppendPopScaleAnimation(sequence, hiscoreUI.transform);

      // 6. クリアシーンのときだけ紙吹雪を出す
      ActivateConfettiIfGameClear();

      // 7. 演出が終わったらランキング表示へ進む
      sequence.OnComplete(() => { StartCoroutine(LeaderBoardDisplay()); });
    }

    /// <summary>
    /// 現在のシーンがゲームクリアなら紙吹雪を表示します。
    /// </summary>
    private void ActivateConfettiIfGameClear()
    {
      // 「今のシーンがゲームクリア」かつ「紙吹雪オブジェクトがある」ときだけ実行する
      if (SceneManager.GetActiveScene().name == GameClearSceneName && confettiObject != null)
      {
        // 紙吹雪を表示（有効化）する
        confettiObject.SetActive(true);
      }
    }

    /// <summary>
    /// ランキング背景とタイトルを表示するアニメーションを作ります。
    /// </summary>
    /// <returns>背景とタイトル表示をまとめたシーケンス</returns>
    private Sequence CreateLeaderBoardHeaderSequence()
    {
      // 1. ランキング見出し用のアニメーション入れ物を作る
      Sequence sequence = DOTween.Sequence();

      // 2. 背景をだんだん見えるようにする
      sequence.Append(leaderBoardBGImage.DOFade(visibleAlpha, leaderBoardFadeDuration));

      // 3. 背景の回転も同時に0度へ戻して、まっすぐ表示する
      sequence.Join(leaderBoardBGImage.rectTransform.DORotate(new Vector3(0, 0, 0), leaderBoardFadeDuration));

      // 4. 背景のあとでタイトル文字を表示する
      sequence.Append(scoreRankingTitle.DOFade(visibleAlpha, leaderBoardTitleFadeDuration));

      // 5. 完成したアニメーションの流れを呼び出し元へ返す
      return sequence;
    }

    /// <summary>
    /// ランキング1行ぶんの表示アニメーションを追加します。
    /// テキストとトロフィーを同時に出します。
    /// </summary>
    /// <param name="sequence">追加先のアニメーション列</param>
    /// <param name="index">表示する順位番号（0が1位）</param>
    private void AppendRankingEntryReveal(Sequence sequence, int index)
    {
      // 1. この行のスコア文字をだんだん見えるようにする（ここが開始タイミング）
      sequence.Append(leaderBoardScoreTexts[index].DOFade(visibleAlpha, leaderBoardTitleFadeDuration));

      // 2. 上と同じタイミングで、文字の回転を0度に戻してまっすぐ見せる
      sequence.Join(leaderBoardScoreTexts[index].rectTransform.DORotate(new Vector3(0, 0, 0), leaderBoardTitleFadeDuration));

      // 3. さらに同じタイミングで、対応するトロフィーをポップ表示する
      sequence.Join(trophies[index].transform.DOScale(TrophyShowScale, trophyPopDuration));
    }

    /// <summary>
    /// 指定した順位テキストを作って、画面に反映します。
    /// </summary>
    /// <param name="index">順位番号（0が1位）</param>
    /// <param name="rankingScore">表示する点数</param>
    private void SetRankingText(int index, int rankingScore)
    {
      // index は0始まりなので +1 して「1位、2位...」の形で表示する
      leaderBoardScoreTexts[index].text = BuildRankingText(index + 1, rankingScore);
    }

    /// <summary>
    /// Textの透明度だけを変更します。
    /// </summary>
    /// <param name="targetText">透明度を変えるText</param>
    /// <param name="alpha">0から1の透明度</param>
    private void SetTextAlpha(Text targetText, float alpha)
    {
      // 1. いまの文字色（R,G,B,A）をいったん取り出す
      Color color = targetText.color;

      // 2. A（透明度）だけを、受け取った値に変える
      color.a = alpha;

      // 3. 変更した色をTextに戻して、見た目へ反映する
      targetText.color = color;
    }

    /// <summary>
    /// Imageの透明度だけを変更します。
    /// </summary>
    /// <param name="targetImage">透明度を変えるImage</param>
    /// <param name="alpha">0から1の透明度</param>
    private void SetImageAlpha(Image targetImage, float alpha)
    {
      // 1. いまの画像色（R,G,B,A）をいったん取り出す
      Color color = targetImage.color;

      // 2. A（透明度）だけを、受け取った値に変える
      color.a = alpha;

      // 3. 変更した色をImageに戻して、見た目へ反映する
      targetImage.color = color;
    }

    /// <summary>
    /// ランキングテキストとして安全に使える件数を返します。
    /// </summary>
    /// <returns>表示可能な件数</returns>
    private int GetRankingTextCount()
    {
      // 「設定件数」と「表示欄の数」の小さい方を使い、配列はみ出しを防ぐ
      return Mathf.Min(rankingCount, leaderBoardScoreTexts.Length);
    }

    /// <summary>
    /// テキストとトロフィーの両方がそろっている件数を返します。
    /// </summary>
    /// <returns>実際に表示できる件数</returns>
    private int GetRankingDisplayCount()
    {
      // 文字欄の数とトロフィーの数の小さい方を使い、足りない参照を防ぐ
      return Mathf.Min(GetRankingTextCount(), trophies.Count);
    }

    /// <summary>
    /// 文字のフェードインと数字カウントアップを1つの流れにして追加します。
    /// </summary>
    /// <param name="sequence">追加先のアニメーション列</param>
    /// <param name="targetText">表示を変えるText</param>
    /// <param name="getter">現在値を取得する関数</param>
    /// <param name="setter">現在値を更新する関数</param>
    /// <param name="targetValue">最終的な目標値</param>
    private void AppendFadeAndCountUpAnimation(
      Sequence sequence,
      Text targetText,
      DOGetter<int> getter,
      DOSetter<int> setter,
      int targetValue)
    {
      // 1. 文字をだんだん見えるようにする（今のタイミングに重ねる）
      sequence.Join(targetText.DOFade(visibleAlpha, scoreFadeDuration));

      // 2. つぎに、数字を現在値から目標値まで少しずつ増やす
      sequence.Append(DOTween.To(getter, setter, targetValue, countUpDuration));
    }

    /// <summary>
    /// 2段階の拡大縮小（ポップ）演出を追加します。
    /// </summary>
    /// <param name="sequence">追加先のアニメーション列</param>
    /// <param name="targetTransform">拡大縮小する対象</param>
    private void AppendPopScaleAnimation(Sequence sequence, Transform targetTransform)
    {
      // 1. シーケンスの最初（0秒）から、少し大きくする動きを始める
      sequence.Insert(0, targetTransform.DOScale(ScorePopScale, scaleUpDuration).SetEase(Ease.OutQuad));

      // 2. そのあとで、元の大きさ（1,1,1）に戻す
      sequence.Append(targetTransform.DOScale(Vector3.one, scaleUpDuration).SetEase(Ease.InQuad));
    }

    /// <summary>
    /// 今回スコア用の表示文字を作って反映します。
    /// </summary>
    /// <param name="value">表示したい点数</param>
    private void SetScoreText(int value)
    {
      scoreUI.text = ResultTextFormatter.BuildScoreText(value);
    }

    /// <summary>
    /// ハイスコア用の表示文字を作って反映します。
    /// </summary>
    /// <param name="value">表示したい点数</param>
    private void SetHiScoreText(int value)
    {
      hiscoreUI.text = ResultTextFormatter.BuildHiScoreText(value);
    }

    /// <summary>
    /// ランキング表示用の文字列を作って返します。
    /// </summary>
    /// <param name="rank">順位（1始まり）</param>
    /// <param name="rankingScore">その順位の点数</param>
    /// <returns>表示用の文字列</returns>
    private string BuildRankingText(int rank, int rankingScore)
    {
      return ResultTextFormatter.BuildRankingText(rank, rankingScore);
    }


    /// <summary>
    /// UI表示文字を作る小さな専用クラスです。
    /// 表示ルールを1か所に集めて、修正しやすくします。
    /// </summary>
    private static class ResultTextFormatter
    {
      private const string ScoreLabel = "スコア : ";
      private const string HiScoreLabel = "ハイスコア : ";
      private const string PointSuffix = "てん";

      /// <summary>
      /// 今回スコア表示用の文字列を作ります。
      /// </summary>
      /// <param name="score">表示する点数</param>
      /// <returns>表示用の文字列</returns>
      public static string BuildScoreText(int score)
      {
        return ScoreLabel + score + PointSuffix;
      }

      /// <summary>
      /// ハイスコア表示用の文字列を作ります。
      /// </summary>
      /// <param name="hiScore">表示する点数</param>
      /// <returns>表示用の文字列</returns>
      public static string BuildHiScoreText(int hiScore)
      {
        return HiScoreLabel + hiScore + PointSuffix;
      }

      /// <summary>
      /// ランキング1行分の文字列を作ります。
      /// </summary>
      /// <param name="rank">順位（1始まり）</param>
      /// <param name="rankingScore">表示する点数</param>
      /// <returns>表示用の文字列</returns>
      public static string BuildRankingText(int rank, int rankingScore)
      {
        return rank + "ばん：　" + rankingScore + PointSuffix;
      }
    }

    /// <summary>
    /// スコア関連データを PlayerPrefs へ保存・読み込みする専用クラスです。
    /// </summary>
    private static class ScoreStorage
    {
      // ハイスコアを保存するキー名
      private const string HiScoreKey = "HISCORE";

      // 今回のスコアを保存するキー名
      private const string CurrentScoreKey = "SCORE";

      // ランキング用キーの共通プレフィックス（例: SCORE0, SCORE1, SCORE2）
      private const string RankingScoreKeyPrefix = "SCORE";

      /// <summary>
      /// 今回プレイしたスコアを保存データから読み込みます。
      /// 保存がなければ 0 点を返します。
      /// </summary>
      public static int LoadCurrentScore()
      {
        return PlayerPrefs.GetInt(CurrentScoreKey, 0);
      }

      /// <summary>
      /// これまでのハイスコアを保存データから読み込みます。
      /// 保存がなければ 0 点を返します。
      /// </summary>
      public static int LoadHiScore()
      {
        return PlayerPrefs.GetInt(HiScoreKey, 0);
      }

      /// <summary>
      /// ハイスコアを保存します。
      /// </summary>
      /// <param name="value">保存したいハイスコア</param>
      public static void SaveHiScore(int value)
      {
        PlayerPrefs.SetInt(HiScoreKey, value);
      }

      /// <summary>
      /// 指定した順位のスコアを読み込みます。
      /// 保存がなければ 0 点を返します。
      /// </summary>
      /// <param name="index">順位の番号（0 が1位）</param>
      public static int LoadRankingScore(int index)
      {
        return PlayerPrefs.GetInt(BuildRankingScoreKey(index), 0);
      }

      /// <summary>
      /// 指定した順位にスコアを保存します。
      /// </summary>
      /// <param name="index">順位の番号（0 が1位）</param>
      /// <param name="value">保存したいスコア</param>
      public static void SaveRankingScore(int index, int value)
      {
        PlayerPrefs.SetInt(BuildRankingScoreKey(index), value);
      }

      /// <summary>
      /// 上位から指定件数ぶんのランキングスコアを読み込みます。
      /// </summary>
      /// <param name="count">読み込む件数</param>
      /// <returns>順位順のスコア一覧</returns>
      public static List<int> LoadTopRankingScores(int count)
      {
        List<int> scores = new List<int>(count);
        for (int i = 0; i < count; i++)
        {
          scores.Add(LoadRankingScore(i));
        }

        return scores;
      }

      /// <summary>
      /// 並び替え済みのスコア一覧を、上位から指定件数ぶん保存します。
      /// 件数が足りないところは fallbackValue で埋めます。
      /// </summary>
      /// <param name="sortedScores">高い順に並んだスコア一覧</param>
      /// <param name="count">保存する件数</param>
      /// <param name="fallbackValue">足りないときに入れる初期値</param>
      public static void SaveTopRankingScores(List<int> sortedScores, int count, int fallbackValue)
      {
        // 保存できる分だけ先に保存する（配列外アクセスを防ぐ）
        int availableCount = Mathf.Min(count, sortedScores.Count);
        for (int i = 0; i < availableCount; i++)
        {
          SaveRankingScore(i, sortedScores[i]);
        }

        // 余った順位には初期値を入れて、必ず count 件そろえる
        for (int i = availableCount; i < count; i++)
        {
          SaveRankingScore(i, fallbackValue);
        }
      }

      /// <summary>
      /// ランキングの保存データを、指定件数ぶん初期値でリセットします。
      /// </summary>
      /// <param name="count">リセットする件数</param>
      /// <param name="defaultValue">リセット時の値</param>
      public static void ResetRankingScores(int count, int defaultValue)
      {
        for (int i = 0; i < count; i++)
        {
          SaveRankingScore(i, defaultValue);
        }
      }

      /// <summary>
      /// ランキング保存用のキー文字列を作ります。
      /// 例: index が 1 のとき "SCORE1"
      /// </summary>
      /// <param name="index">順位の番号</param>
      /// <returns>PlayerPrefs に使うキー</returns>
      private static string BuildRankingScoreKey(int index)
      {
        return RankingScoreKeyPrefix + index;
      }
    }
  }
}
