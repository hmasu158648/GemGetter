namespace GemCorrecter
{
  using UnityEngine;

  /// <summary>
  /// BIGポーションを、決めた時間のあいだに数回だけ出すためのスクリプトです。
  /// </summary>
  /// <remarks>
  /// 生成位置、生成回数、初回の待ち時間、落下速度をまとめて管理します。
  /// </remarks>
  public class BigPotionGenerator : MonoBehaviour
  {
    [Header("Prefab / Parent")]
    [Tooltip("生成する BIGポーションのプレハブです。")]
    [SerializeField] GameObject bigPotionPrefab;
    [Tooltip("生成した BIGポーションをまとめる親オブジェクトです。未設定なら GeneratedSpecialItems を探します。")]
    [SerializeField] Transform generatedSpecialItemsParent;

    [Header("Spawn Settings")]
    [Tooltip("BIGポーションを出せる横方向の範囲です。")]
    [SerializeField] float spawnWidth = 150f;
    [Tooltip("BIGポーションを下に落とす速さです。")]
    [SerializeField] float potionFallSpeed;
    [Tooltip("BIGポーションの生成を続ける最大時間です。")]
    [SerializeField] float maxTime = 40f;
    [Tooltip("ゲーム開始から最初の BIGポーションが出るまでの待ち時間です。")]
    [SerializeField] float initialDelay = 10f;
    [Tooltip("BIGポーションを何回まで出すかです。")]
    [SerializeField] int maxSpawns = 2;


    // 次に BIGポーションを生成する時刻です。
    private float nextSpawnTime = 0;
    // これまでに生成した BIGポーションの数です。
    private int spawnCount = 0;

    /// <summary>
    /// シーン開始時に、親オブジェクトと最初の生成時刻を準備します。
    /// </summary>
    void Start()
    {
      // Inspector で親が空なら、シーン内の既定の親を探して使います。
      generatedSpecialItemsParent = SpecialItemSpawnHelper.ResolveParent(generatedSpecialItemsParent, "GeneratedSpecialItems");

      // 初回生成の予定時刻を決めます。
      nextSpawnTime = SpecialItemSpawnHelper.CreateInitialSpawnTime(initialDelay, maxTime, maxSpawns);
    }

    /// <summary>
    /// 毎フレーム、BIGポーションを出すタイミングかどうかを確認します。
    /// </summary>
    void Update()
    {
      // 上限数に達したか、制限時間を超えたら何もしません。
      if (spawnCount >= maxSpawns || Time.timeSinceLevelLoad > maxTime) return;

      // 予定時刻になったら BIGポーションを 1 つ出します。
      if (Time.timeSinceLevelLoad >= nextSpawnTime)
      {
        SpawnPotion();

        // 次の予定時刻を更新します。
        nextSpawnTime = SpecialItemSpawnHelper.CreateNextSpawnTime(Time.timeSinceLevelLoad, maxTime, maxSpawns);
        spawnCount++;
      }
    }

    /// <summary>
    /// BIGポーションを 1 つ生成して、落下速度を設定します。
    /// </summary>
    void SpawnPotion()
    {
      Vector3 spawnPosition = CreateSpawnPosition();
      Transform parent = generatedSpecialItemsParent != null
        ? generatedSpecialItemsParent
        : SpecialItemSpawnHelper.ResolveParent(null, "GeneratedSpecialItems");
      GameObject potion = Instantiate(bigPotionPrefab, spawnPosition, bigPotionPrefab.transform.rotation, parent);

      ApplyFallSpeed(potion);
    }

    /// <summary>
    /// 生成する位置を作ります。
    /// </summary>
    /// <returns>BIGポーションを出す位置です。</returns>
    private Vector3 CreateSpawnPosition()
    {
      return SpecialItemSpawnHelper.CreateSpawnPosition(spawnWidth, transform);
    }

    /// <summary>
    /// 生成した BIGポーションを下向きに動かします。
    /// </summary>
    /// <param name="potion">落下速度を設定したい BIGポーションです。</param>
    private void ApplyFallSpeed(GameObject potion)
    {
      SpecialItemSpawnHelper.ApplyFallSpeed(potion, potionFallSpeed, nameof(BigPotionGenerator));
    }
  }
}
