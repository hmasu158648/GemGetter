namespace GemCorrecter
{
  using System.Collections;
  using System.Collections.Generic;
  using UnityEngine;
  using UnityEngine.UI;
  using DG.Tweening;

  /// <summary>
  /// カゴに宝石、モンスター、特殊アイテムなどが入ったときの処理をまとめたスクリプトです。
  /// </summary>
  /// <remarks>
  /// カゴの Trigger に入ってきたオブジェクトの Tag を見て、
  /// スコア加算、HP 回復、カゴの拡大、モンスター削除、宝石の吸い寄せ、ダメージ処理などを行います。
  /// </remarks>
  public class BasketIntoGemAndMonster : MonoBehaviour
  {
    [Header("Generator References")]
    [SerializeField] MonsterGenerator monsterGeneratorReference;
    [SerializeField] GemSpawner gemSpawnerReference;

    [SerializeField] ScoreManager scoreManager;
    [SerializeField] CountDownTimer countDownTimer;

    // 左右のカゴ本体です。Big_Potion 取得時に大きさを変えます。
    [SerializeField] GameObject LeftBacket;
    [SerializeField] GameObject RightBacket;

    // HP 表示とダメージ演出に使う部品です。
    [SerializeField] Slider slider;
    [SerializeField] HP_Control hp;
    [SerializeField] DamageRed damage;

    // 宝石や回復ポーションを取ったときに出す消失エフェクトです。
    [SerializeField] GameObject gemDisappearPrefab;

    // 特殊アイテムやゴールドリングを取ったときに出すエフェクトです。
    [SerializeField] GameObject specialItemEffect;

    // ゴールドリング取得時に、シーン内の宝石を一時的に入れておくリストです。
    List<GameObject> allGems = new List<GameObject>();

    [Header("Gold Ring Gem Move Time")]
    [SerializeField] float gemMoveDurationMin = 1.1f;
    [SerializeField] float gemMoveDurationMax = 1.8f;

    // HP 状態などに合わせて顔の表情を変える部品です。
    [SerializeField] FaceExpressionChange faceChanger;

    // 効果音やボイスを鳴らす部品です。
    [SerializeField] SEAudio SEaudio;

    /// <summary>
    /// Inspector の値が変更されたときに、GoldRingを取得後の宝石の移動時間が正しい範囲になるように直します。
    /// </summary>
    /// <remarks>
    /// 最小時間が 0 秒より小さくならないようにし、
    /// 最大時間が最小時間より小さくならないようにしています。
    /// </remarks>
    void OnValidate()
    {
      if (gemMoveDurationMin < 0f)
      {
        gemMoveDurationMin = 0f;
      }

      if (gemMoveDurationMax < gemMoveDurationMin)
      {
        gemMoveDurationMax = gemMoveDurationMin;
      }
    }



    /// <summary>
    /// カゴの Trigger に何かが入ったときに呼ばれます。
    /// </summary>
    /// <remarks>
    /// 入ってきた相手の Tag を見て、宝石、回復ポーション、カゴ拡大ポーション、
    /// 特殊アイテム、ゴールドリング、モンスターのどれかに分けて処理します。
    /// </remarks>
    /// <param name="other">カゴに入ってきた相手の Collider です。</param>
    void OnTriggerEnter(Collider other)
    {
      // 宝石が入ってきたら、得点加算と取得エフェクト処理を行う
      if (other.CompareTag("Gems"))
      {
        HandleGem(other);
      }

      // HP回復ポーションが入ってきたら、回復処理を行う
      if (other.CompareTag("HP_Potion"))
      {
        HandleHpPotion(other);
      }

      // カゴ拡大ポーションが入ってきたら、カゴを一時的に拡大する
      if (other.CompareTag("Big_Potion"))
      {
        HandleBigPotion(other);
      }

      // 特殊アイテムが入ってきたら、モンスター一掃と特殊スポーンを発動する
      if (other.CompareTag("SpecialItem"))
      {
        HandleSpecialItem(other);
      }

      // ゴールドリングが入ってきたら、宝石吸い寄せ処理を発動する
      if (other.CompareTag("GoldRing"))
      {
        HandleGoldRing(other);
      }

      // モンスターが入ってきたら、ダメージ処理を行う
      if (other.CompareTag("Monster"))
      {
        HandleMonster(other);
      }

    }

    /// <summary>
    /// 宝石がカゴに入ったときの処理です。
    /// </summary>
    /// <remarks>
    /// 宝石の点数をスコアに足し、宝石を消して、取得エフェクトを短時間だけ表示します。
    /// </remarks>
    /// <param name="other">カゴに入った宝石の Collider です。</param>
    private void HandleGem(Collider other)
    {
      // 宝石を取った音を鳴らします。
      SEaudio.PlayGemSE();

      // 宝石ごとに設定されている点数を取り出し、スコアに足します。
      int points = other.GetComponent<GemPoint>().points;
      scoreManager.AddScore(points);

      // 取った宝石は画面から消します。
      Destroy(other.gameObject);

      // カゴの位置に、宝石取得エフェクトを出します。
      GameObject explotion = Instantiate(gemDisappearPrefab, transform.position, Quaternion.Euler(90, 0, 0));

      // エフェクトは出しっぱなしにせず、0.5 秒後に消します。
      Destroy(explotion, 0.5f);
    }

    /// <summary>
    /// HP 回復ポーションがカゴに入ったときの処理です。
    /// </summary>
    /// <remarks>
    /// ポーションを消し、顔の表情を更新し、HP が 0 でなければ HP を全回復します。
    /// </remarks>
    /// <param name="other">カゴに入った HP 回復ポーションの Collider です。</param>
    private void HandleHpPotion(Collider other)
    {
      // 回復ポーションを取った音を鳴らします。
      SEaudio.PlayHpPotionSE();

      // 取ったポーションは画面から消します。
      Destroy(other.gameObject);

      // 回復した状態に合わせて、顔の表情を変えます。
      faceChanger.ChangeFace();

      // HP が 0 になっていないときだけ、HP を全回復します。
      if (!hp.GetIsHpZero())
      {
        hp.AllRecoverHP();
      }

      // カゴの位置に、取得エフェクトを出します。
      GameObject explotion = Instantiate(gemDisappearPrefab, transform.position, Quaternion.Euler(90, 0, 0));

      // エフェクトは出しっぱなしにせず、0.5 秒後に消します。
      Destroy(explotion, 0.5f);
    }

    /// <summary>
    /// カゴを大きくするポーションがカゴに入ったときの処理です。
    /// </summary>
    /// <remarks>
    /// ポーションを消し、左右のカゴを 3 秒かけて大きくします。
    /// そのあと一定時間待ってから、元の大きさへ戻します。
    /// </remarks>
    /// <param name="other">カゴに入ったカゴ拡大ポーションの Collider です。</param>
    private void HandleBigPotion(Collider other)
    {
      // カゴ拡大ポーションを取った音を鳴らします。
      SEaudio.PlayBasketBigPotionSE();

      // 取ったポーションは画面から消します。
      Destroy(other.gameObject);

      // DOTween を使って、左右のカゴを 3 秒かけて大きくします。
      LeftBacket.transform.DOScale(new Vector3(1400f, 900f, 1400f), 3f);
      RightBacket.transform.DOScale(new Vector3(1400f, 900f, 1400f), 3f);

      // 少し待ってから、カゴを元の大きさへ戻す処理を始めます。
      StartCoroutine(BasketShrinksBack());

      // カゴの位置に、取得エフェクトを出します。
      GameObject explotion = Instantiate(gemDisappearPrefab, transform.position, Quaternion.Euler(90, 0, 0));

      // エフェクトは出しっぱなしにせず、0.5 秒後に消します。
      Destroy(explotion, 0.5f);
    }

    /// <summary>
    /// 大きくなったカゴを、時間をおいて元の大きさへ戻します。
    /// </summary>
    /// <returns>Unity がコルーチンとして使う待機処理です。</returns>
    private IEnumerator BasketShrinksBack()
    {
      // 7 秒間は大きいままにします。
      yield return new WaitForSeconds(7f);

      // そのあと、3 秒かけて元の大きさへ戻します。
      LeftBacket.transform.DOScale(new Vector3(900f, 900f, 900f), 3f);
      RightBacket.transform.DOScale(new Vector3(900f, 900f, 900f), 3f);
    }

    /// <summary>
    /// ランプ型の特殊アイテムがカゴに入ったときの処理です。
    /// </summary>
    /// <remarks>
    /// 特殊アイテムを消し、場にいるモンスターを消して、宝石を大量に出す処理を開始します。
    /// </remarks>
    /// <param name="other">カゴに入った特殊アイテムの Collider です。</param>
    private void HandleSpecialItem(Collider other)
    {
      // 特殊アイテムを取った音を鳴らします。
      SEaudio.PlayAladinLampSE();

      // 取った特殊アイテムは画面から消します。
      Destroy(other.gameObject);

      // 現在いるモンスターをまとめて消します。
      if (monsterGeneratorReference != null)
      {
        monsterGeneratorReference.OnSpecialItemCollected();
      }
      else
      {
        Debug.LogWarning($"{nameof(BasketIntoGemAndMonster)}: MonsterGenerator が設定されていません。", this);
      }

      // 宝石をたくさん出す特別な処理を始めます。
      if (gemSpawnerReference != null)
      {
        gemSpawnerReference.ActivateSpecial();
      }
      else
      {
        Debug.LogWarning($"{nameof(BasketIntoGemAndMonster)}: GemSpawner が設定されていません。", this);
      }

      // カゴの位置に、特殊アイテム用のエフェクトを出します。
      GameObject explotion = Instantiate(specialItemEffect, transform.position, Quaternion.identity);

      // このエフェクトは自分で消える設定の可能性があるため、ここでは Destroy していません。
    }

    /// <summary>
    /// ゴールドリングがカゴに入ったときの処理です。
    /// </summary>
    /// <remarks>
    /// ゴールドリングを消し、シーン内にあるすべての宝石を探して、カゴへ向かって移動させます。
    /// </remarks>
    /// <param name="other">カゴに入ったゴールドリングの Collider です。</param>
    private void HandleGoldRing(Collider other)
    {
      // ゴールドリングを取った音を鳴らします。
      SEaudio.PlayGoldRingSE();

      // 取ったゴールドリングは画面から消します。
      Destroy(other.gameObject);

      // カゴの位置に、特殊アイテム用のエフェクトを出します。
      GameObject explotion = Instantiate(specialItemEffect, transform.position, Quaternion.identity);

      // このエフェクトは自分で消える設定の可能性があるため、ここでは Destroy していません。

      // シーン内にある宝石を探して、allGems に入れます。
      FindGems();

      // 見つけた宝石を 1 つずつカゴへ向かわせます。
      foreach (var gem in allGems)
      {
        // 全部が同じ動きにならないように、宝石ごとに移動時間を少し変えます。
        float duration = UnityEngine.Random.Range(gemMoveDurationMin, gemMoveDurationMax);

        DOVirtual.Float(0, 1, duration, (float progress) =>
        {
          // 移動中に宝石が別の処理で消えている可能性があるので、null ではないか確認します。
          if (gem != null)
          {
            // progress は 0 から 1 に増えます。1 に近づくほどカゴの位置へ近づきます。
            gem.transform.position = Vector3.Lerp(gem.transform.position, transform.position, progress);
          }
        }).SetEase(Ease.InQuint);
      }
    }

    /// <summary>
    /// シーン内にあるすべての宝石を探して、<c>allGems</c> に入れ直します。
    /// </summary>
    /// <remarks>
    /// 古い宝石情報が残らないように、最初にリストを空にします。
    /// そのあと、Tag が「Gems」の GameObject をすべて探します。
    /// </remarks>
    private void FindGems()
    {
      allGems.Clear();
      GameObject[] gems = GameObject.FindGameObjectsWithTag("Gems");
      foreach (GameObject gem in gems)
      {
        allGems.Add(gem);
      }
    }

    /// <summary>
    /// モンスターがカゴに入ったときの処理です。
    /// </summary>
    /// <remarks>
    /// シーン切り替え中でなければ、ダメージ音を鳴らし、モンスターの攻撃力ぶん HP を減らします。
    /// そのあと顔の表情と画面のダメージ演出を更新し、モンスターを消します。
    /// </remarks>
    /// <param name="other">カゴに入ったモンスターの Collider です。</param>
    private void HandleMonster(Collider other)
    {
      if (!countDownTimer.GetIsSceneChange())
      {
        // モンスターに当たった音と、プレイヤーが痛がる声を鳴らします。
        SEaudio.PlayGetEnemySE();
        SEaudio.PlayPlayerHurtVoiceSE();

        // モンスター側に設定されている攻撃力を取得します。
        float enemyAttackPoint = other.GetComponent<Enemy>().enemyAttackPoint;

        // HP 回復中でなければ、攻撃力ぶん HP を減らします。
        if (!hp.GetIsHpRecovering() || hp.GetIsHpZero())
        {
          hp.DecreaseHP(enemyAttackPoint);
        }

        // HP の状態に合わせて顔を変えます。
        faceChanger.ChangeFace();

        // ダメージを受けたことが分かるように、画面を赤く点滅させます。
        damage.DamageRedFlashing();

        // 当たったモンスターは画面から消します。
        Destroy(other.gameObject);
      }
    }
  }
}
