namespace GemCorrecter
{
  using UnityEngine;

  /// <summary>
  /// ゴールドリングを、決められた時間内にランダムな位置へ生成するスクリプトです。
  /// </summary>
  /// <remarks>
  /// ゴールドリングは何度も出しすぎないように、生成できる最大回数と最大時間が決められています。
  /// 生成されたリングには落下速度を設定し、上から下へ落ちるようにします。
  /// </remarks>
  public class GoldRingGeneratorSC : MonoBehaviour
  {
    [Header("Prefab / Parent")]
    [Tooltip("生成するゴールドリングのプレハブです。")]
    [SerializeField] GameObject RingPrefab;
    [Tooltip("生成したゴールドリングをまとめる親オブジェクトです。未設定なら GeneratedSpecialItems を探します。")]
    [SerializeField] Transform generatedSpecialItemsParent;

    [Header("Spawn Settings")]
    [Tooltip("ゴールドリングを出せる横方向の範囲です。")]
    [SerializeField] float spawnWidth = 150f;
    [Tooltip("ゴールドリングを下に落とす速さです。")]
    [SerializeField] float RingFallSpeed;
    [Tooltip("ゴールドリングの生成を続ける最大時間です。")]
    [SerializeField] float maxTime = 40f;
    [Tooltip("ゲーム開始から最初のゴールドリングが出るまでの待ち時間です。")]
    [SerializeField] float initialDelay = 10f;
    [Tooltip("ゴールドリングを何回まで出すかです。")]
    [SerializeField] int maxSpawnCount = 2;


    // 次にリングを出す予定時刻です。
    private float nextSpawnTime = 0;
    // これまでに出したリングの数です。
    private int spawnCount = 0;

    /// <summary>
    /// ゲーム開始時に、リングを入れる親オブジェクトと最初の生成予定時刻を準備します。
    /// </summary>
    /// <remarks>
    /// 親オブジェクトが Inspector で設定されていない場合は、シーン内の
    /// 「GeneratedSpecialItems」という名前の GameObject を探します。
    /// </remarks>
    void Start()
    {
      // Inspector で親が空なら、シーン内の既定の親を探して使います。
      generatedSpecialItemsParent = SpecialItemSpawnHelper.ResolveParent(generatedSpecialItemsParent, "GeneratedSpecialItems");

      // 最初の生成予定時刻を決めます。
      nextSpawnTime = SpecialItemSpawnHelper.CreateInitialSpawnTime(initialDelay, maxTime, 3);
    }

    /// <summary>
    /// 毎フレーム、リングを出す時間になったか確認します。
    /// </summary>
    /// <remarks>
    /// 生成回数が上限に達した場合、または制限時間を過ぎた場合は、何もしません。
    /// まだ生成できる場合だけ、予定時刻になったタイミングでリングを 1 つ生成します。
    /// </remarks>
    void Update()
    {
      // 上限数に達したか、制限時間を過ぎたら何もしません。
      if (spawnCount >= maxSpawnCount || Time.timeSinceLevelLoad > maxTime) return;

      // 予定時刻になったらリングを 1 つ生成します。
      if (Time.timeSinceLevelLoad >= nextSpawnTime)
      {
        SpawnRing();
        nextSpawnTime = SpecialItemSpawnHelper.CreateNextSpawnTime(Time.timeSinceLevelLoad, maxTime, maxSpawnCount);
        spawnCount++;
      }
    }

    /// <summary>
    /// リングを 1 つ生成し、落下速度を設定します。
    /// </summary>
    /// <remarks>
    /// 生成位置は横方向だけランダムに決めます。
    /// 親オブジェクトが見つかっていれば、その親の下にリングを生成します。
    /// </remarks>
    void SpawnRing()
    {
      // 出現位置を作り、親オブジェクトがあればその子として生成します。
      Vector3 spawnPosition = CreateSpawnPosition();
      Transform parent = generatedSpecialItemsParent != null
        ? generatedSpecialItemsParent
        : SpecialItemSpawnHelper.ResolveParent(null, "GeneratedSpecialItems");
      GameObject ring = Instantiate(RingPrefab, spawnPosition, RingPrefab.transform.rotation, parent);

      // 生成したあとで、下向きの速さを設定します。
      ApplyFallSpeed(ring);
    }

    /// <summary>
    /// リングを出す位置を作ります。
    /// </summary>
    /// <returns>リングを生成する位置です。</returns>
    private Vector3 CreateSpawnPosition()
    {
      return SpecialItemSpawnHelper.CreateSpawnPosition(spawnWidth, transform);
    }

    /// <summary>
    /// 生成したリングに下向きの速度を設定します。
    /// </summary>
    /// <param name="ring">落下させたいリングの GameObject です。</param>
    private void ApplyFallSpeed(GameObject ring)
    {
      SpecialItemSpawnHelper.ApplyFallSpeed(ring, RingFallSpeed, nameof(GoldRingGeneratorSC));
    }
  }
}
