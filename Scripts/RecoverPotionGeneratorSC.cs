namespace GemCorrecter
{
  using UnityEngine;

  /// <summary>
  /// HP 回復ポーションを、決められた時間内にランダムな位置へ生成するスクリプトです。
  /// </summary>
  /// <remarks>
  /// ポーションは出しすぎないように、生成できる最大回数と最大時間が決められています。
  /// 生成されたポーションには落下速度を設定し、上から下へ落ちるようにします。
  /// </remarks>
  public class RecoverPotionGeneratorSC : MonoBehaviour
  {
    [Header("Prefab / Parent / Spawn Settings")]
    [SerializeField] GameObject potionPrefab; // 生成するポーションの元になるプレハブです。
    [SerializeField] Transform generatedSpecialItemsParent; // 生成したポーションをまとめて入れる親オブジェクトです。
    [SerializeField] float spawnWidth = 150f; // ポーションを出してよい横幅です。
    [SerializeField] float potionFallSpeed; // ポーションが下に落ちる速さです。
    [SerializeField] float maxTime = 40f; // ポーションを生成してよい最大時間です。
    [SerializeField] float initialDelay = 10f; // 最初のポーションを出す前に待つ秒数です。
    [SerializeField] int maxSpawnCount = 2; // ポーションを最大で何回出すかです。


    private float nextSpawnTime = 0; // 次にポーションを出す予定時刻です。
    private int spawnCount = 0; // 今までに出したポーションの数です。

    /// <summary>
    /// ゲーム開始時に、ポーションを入れる親オブジェクトと最初の生成予定時刻を準備します。
    /// </summary>
    /// <remarks>
    /// 親オブジェクトが Inspector で設定されていない場合は、シーン内の
    /// 「GeneratedSpecialItems」という名前の GameObject を探します。
    /// </remarks>
    void Start()
    {
      // 親が未設定なら、シーン内の既定の親を探して使います。
      generatedSpecialItemsParent = SpecialItemSpawnHelper.ResolveParent(generatedSpecialItemsParent, "GeneratedSpecialItems");

      // 最初の生成予定時刻を決めます。
      nextSpawnTime = SpecialItemSpawnHelper.CreateInitialSpawnTime(initialDelay, maxTime, 3);
    }

    /// <summary>
    /// 毎フレーム、ポーションを出す時間になったか確認します。
    /// </summary>
    /// <remarks>
    /// 生成回数が上限に達した場合、または制限時間を過ぎた場合は、何もしません。
    /// まだ生成できる場合だけ、予定時刻になったタイミングでポーションを 1 つ生成します。
    /// </remarks>
    void Update()
    {
      // すでに十分出したか、出せる時間が終わっていたら処理しません。
      if (spawnCount >= maxSpawnCount || Time.timeSinceLevelLoad > maxTime) return;

      // 次の予定時刻に達したら、ポーションを 1 つ出します。
      if (Time.timeSinceLevelLoad >= nextSpawnTime)
      {
        SpawnPotion();
        nextSpawnTime = SpecialItemSpawnHelper.CreateNextSpawnTime(Time.timeSinceLevelLoad, maxTime, maxSpawnCount);
        spawnCount++;
      }
    }

    /// <summary>
    /// ポーションを 1 つ生成し、落下速度を設定します。
    /// </summary>
    /// <remarks>
    /// 生成位置は横方向だけランダムに決めます。
    /// 親オブジェクトが見つかっていれば、その親の下にポーションを生成します。
    /// </remarks>
    void SpawnPotion()
    {
      // 出現位置を作り、親オブジェクトがあればその子として生成します。
      Vector3 spawnPosition = CreateSpawnPosition();
      Transform parent = generatedSpecialItemsParent != null
        ? generatedSpecialItemsParent
        : SpecialItemSpawnHelper.ResolveParent(null, "GeneratedSpecialItems");
      GameObject potion = Instantiate(potionPrefab, spawnPosition, potionPrefab.transform.rotation, parent);

      // 生成したあとで、下向きの速さを設定します。
      ApplyFallSpeed(potion);
    }

    /// <summary>
    /// ポーションを出す位置を作ります。
    /// </summary>
    /// <returns>ポーションを生成する位置です。</returns>
    private Vector3 CreateSpawnPosition()
    {
      return SpecialItemSpawnHelper.CreateSpawnPosition(spawnWidth, transform);
    }

    /// <summary>
    /// 生成したポーションに下向きの速度を設定します。
    /// </summary>
    /// <param name="potion">落下させたいポーションの GameObject です。</param>
    private void ApplyFallSpeed(GameObject potion)
    {
      SpecialItemSpawnHelper.ApplyFallSpeed(potion, potionFallSpeed, nameof(RecoverPotionGeneratorSC));
    }
  }
}
