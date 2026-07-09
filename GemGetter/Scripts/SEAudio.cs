namespace GemCorrecter
{
  using System.Collections;
  using System.Collections.Generic;
  using UnityEngine;

  /// <summary>
  /// 効果音とプレイヤーボイスの再生を管理するコンポーネントです。
  /// </summary>
  /// <remarks>
  /// 同種SEの連続再生で音が重なりすぎないように、種類ごとに短いクールダウンを設けています。
  /// また、被弾ボイスは同時多重再生を避けるため、再生中フラグで制御しています。
  /// </remarks>
  public class SEAudio : MonoBehaviour
  {
    /// <summary>宝石取得SEを再生する AudioSource です。</summary>
    [Header("再生に使うAudioSource")]
    [Tooltip("宝石を取ったときの効果音を鳴らす AudioSource です。")]
    [SerializeField] AudioSource gemSEAudioSource;
    /// <summary>特殊アイテム系SEを再生する AudioSource です。</summary>
    [Tooltip("ランプやリングなど、特殊アイテムの効果音を鳴らす AudioSource です。")]
    [SerializeField] AudioSource specialItemAudioSource;
    /// <summary>敵接触SEを再生する AudioSource です。</summary>
    [Tooltip("モンスターに当たったときの効果音を鳴らす AudioSource です。")]
    [SerializeField] AudioSource enemySEAudioSource;
    /// <summary>プレイヤーボイスを再生する AudioSource です。</summary>
    [Tooltip("プレイヤーの声を鳴らす AudioSource です。")]
    [SerializeField] AudioSource playerVoiceAudioSource;

    /// <summary>宝石取得時にランダム再生する SE クリップ一覧です。</summary>
    [Header("再生する効果音クリップ")]
    [Tooltip("宝石を取ったときに、この中からランダムで1つ再生します。")]
    [SerializeField] List<AudioClip> gemGetSEs;
    /// <summary>アラジンランプ取得時の SE クリップです。</summary>
    [Tooltip("アラジンランプを取ったときに鳴らす効果音です。")]
    [SerializeField] AudioClip aladinLampSE;
    /// <summary>ゴールドリング取得時の SE クリップです。</summary>
    [Tooltip("ゴールドリングを取ったときに鳴らす効果音です。")]
    [SerializeField] AudioClip goldRingSE;
    /// <summary>HP 回復ポーション取得時の SE クリップです。</summary>
    [Tooltip("HP回復ポーションを取ったときに鳴らす効果音です。")]
    [SerializeField] AudioClip hpPotionSE;
    /// <summary>カゴ拡大ポーション取得時の SE クリップです。</summary>
    [Tooltip("カゴを大きくするポーションを取ったときに鳴らす効果音です。")]
    [SerializeField] AudioClip basketBigPotionSE;
    /// <summary>モンスター接触時の SE クリップです。</summary>
    [Tooltip("モンスターに当たったときに鳴らす効果音です。")]
    [SerializeField] AudioClip enemyGetSE;

    /// <summary>被弾時にランダム再生するボイスクリップ一覧です。</summary>
    [Header("再生するプレイヤーボイス")]
    [Tooltip("ダメージを受けたときに、この中からランダムで1つ再生します。")]
    [SerializeField] List<AudioClip> playerHurtVoices;
    /// <summary>号泣時に再生するボイスクリップです。</summary>
    [Tooltip("号泣演出で必ず再生するプレイヤーボイスです。")]
    [SerializeField] AudioClip playerCryVoice;

    /// <summary>被弾ボイス再生中かどうかを保持するフラグです。</summary>
    bool isPlaying_PlayerSE = false;

    /// <summary>宝石SEの再生クールダウン残り時間です。</summary>
    private float GemSoundTimer = 0.0f;
    /// <summary>宝石SEを連続再生する最小間隔（秒）です。</summary>
    private float GemsoundInterval = 0.08f;

    /// <summary>特殊アイテムSEの再生クールダウン残り時間です。</summary>
    private float SpecSoundTimer = 0.0f;
    /// <summary>特殊アイテムSEを連続再生する最小間隔（秒）です。</summary>
    private float SpecsoundInterval = 0.08f;


    /// <summary>
    /// フレームごとにSE再生制御用タイマーとボイス再生フラグを更新します。
    /// </summary>
    void Update()
    {
      // 宝石取得SE重複防止用タイマー更新
      if (GemSoundTimer > 0)
      {
        GemSoundTimer -= Time.deltaTime;
      }

      // 特殊アイテム系SE重複防止用タイマー更新
      if (SpecSoundTimer > 0)
      {
        SpecSoundTimer -= Time.deltaTime;
      }

      // プレイヤーボイスの再生が終了したかチェック
      if (isPlaying_PlayerSE && !playerVoiceAudioSource.isPlaying)
      {
        isPlaying_PlayerSE = false;  // フラグをリセット
      }
    }

    /// <summary>
    /// 宝石取得SEをランダムで1つ再生します。
    /// </summary>
    /// <remarks>
    /// 連打による過剰な重なりを防ぐため、一定時間内は再生しません。
    /// </remarks>
    public void PlayGemSE()
    {
      // クールダウンが切れているときだけ再生する
      if (GemSoundTimer <= 0)
      {
        // 登録済みの宝石SEからランダムに選ぶ
        int randomIndex = UnityEngine.Random.Range(0, gemGetSEs.Count);
        // 効果音を再生し、タイマーをリセット
        gemSEAudioSource.PlayOneShot(gemGetSEs[randomIndex]);
        GemSoundTimer = GemsoundInterval;
      }
    }


    /// <summary>
    /// HP回復ポーション取得SEを再生します。
    /// </summary>
    public void PlayHpPotionSE()
    {
      // 特殊アイテム系SEの重複再生を防ぐ
      if (SpecSoundTimer <= 0)
      {
        specialItemAudioSource.PlayOneShot(hpPotionSE);
        SpecSoundTimer = SpecsoundInterval;
      }
    }


    /// <summary>
    /// アラジンランプ取得SEを再生します。
    /// </summary>
    public void PlayAladinLampSE()
    {
      // 特殊アイテム系SEの重複再生を防ぐ
      if (SpecSoundTimer <= 0)
      {
        specialItemAudioSource.PlayOneShot(aladinLampSE);
        SpecSoundTimer = SpecsoundInterval;

      }
    }

    /// <summary>
    /// ゴールドリング取得SEを再生します。
    /// </summary>
    public void PlayGoldRingSE()
    {
      // 特殊アイテム系SEの重複再生を防ぐ
      if (SpecSoundTimer <= 0)
      {
        specialItemAudioSource.PlayOneShot(goldRingSE);
        SpecSoundTimer = SpecsoundInterval;

      }
    }


    /// <summary>
    /// カゴ拡大ポーション取得SEを再生します。
    /// </summary>
    public void PlayBasketBigPotionSE()
    {
      // 特殊アイテム系SEの重複再生を防ぐ
      if (SpecSoundTimer <= 0)
      {
        specialItemAudioSource.PlayOneShot(basketBigPotionSE);
        SpecSoundTimer = SpecsoundInterval;

      }
    }


    /// <summary>
    /// モンスター接触SEを再生します。
    /// </summary>
    /// <remarks>
    /// このSEはゲーム体験上すぐに鳴ることを優先し、クールダウン制御は行いません。
    /// </remarks>
    public void PlayGetEnemySE()
    {

      enemySEAudioSource.PlayOneShot(enemyGetSE);
    }


    /// <summary>
    /// 被弾ボイスをランダムで1つ再生します。
    /// </summary>
    /// <remarks>
    /// すでに被弾ボイス再生中の場合は、新たに再生しません。
    /// </remarks>
    public void PlayPlayerHurtVoiceSE()
    {
      if (!isPlaying_PlayerSE)
      {
        // 登録済みの被弾ボイスからランダムに選ぶ
        int randomIndex = Random.Range(0, playerHurtVoices.Count);
        playerVoiceAudioSource.PlayOneShot(playerHurtVoices[randomIndex]);
        isPlaying_PlayerSE = true;
      }
    }


    /// <summary>
    /// 号泣ボイスを最優先で再生します。
    /// </summary>
    /// <remarks>
    /// 既存のプレイヤーボイスを停止してから再生することで、確実に号泣ボイスを聞かせます。
    /// </remarks>
    public void PlayPlayerCryVoiceSE()
    {
      // 先に既存ボイスを止めて、号泣ボイスを優先再生する
      playerVoiceAudioSource.Stop();
      playerVoiceAudioSource.PlayOneShot(playerCryVoice);
    }

  }
}
