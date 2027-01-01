namespace GemCorrecter
{
  using UnityEngine;

  /// <summary>
  /// カゴを大きくする特殊アイテムを、決められた時間内にランダムな位置へ生成するスクリプトです。
  /// </summary>
  /// <remarks>
  /// 特殊アイテムは出しすぎないように、生成できる最大回数と最大時間が決められています。
  /// 生成された特殊アイテムには落下速度を設定し、上から下へ落ちるようにします。
  /// </remarks>
  public class SpecialItemGeneratorSC : MonoBehaviour
  {
    [Header("Prefab / Spawn Settings")]
    [SerializeField] GameObject SpecialItemPrefab; // 生成する特殊アイテムの元になるプレハブです。
    [SerializeField] float spawnWidth = 120f; // 特殊アイテムを出してよい横幅です。
    [SerializeField] float SpecialItemFallSpeed; // 特殊アイテムが下に落ちる速さです。
    [SerializeField] float maxTime = 40f; // 特殊アイテムを生成してよい最大時間です。
    [SerializeField] float initialDelay = 10f; // 最初の特殊アイテムを出す前に待つ秒数です。
    [SerializeField] int maxSpawnCount = 2; // 特殊アイテムを最大で何回出すかです。

    private float nextSpawnTime = 0; // 次に特殊アイテムを出す予定時刻です。
    private int spawnCount = 0; // 今までに出した特殊アイテムの数です。

    /// <summary>
    /// ゲーム開始時に、最初の特殊アイテムを出す予定時刻を決めます。
    /// </summary>
    /// <remarks>
    /// <c>initialDelay</c> の秒数だけ必ず待ってから、少しランダムなタイミングで出るようにします。
    /// </remarks>
    void Start()
    {
      nextSpawnTime = SpecialItemSpawnHelper.CreateInitialSpawnTime(initialDelay, maxTime, 3);
    }

    /// <summary>
    /// 毎フレーム、特殊アイテムを出す時間になったか確認します。
    /// </summary>
    /// <remarks>
    /// 生成回数が上限に達した場合、または制限時間を過ぎた場合は、何もしません。
    /// まだ生成できる場合だけ、予定時刻になったタイミングで特殊アイテムを 1 つ生成します。
    /// </remarks>
    void Update()
    {
      // すでに十分出したか、出せる時間が終わっていたら処理しません。
      if (spawnCount >= maxSpawnCount || Time.timeSinceLevelLoad > maxTime) return;

      // 次の予定時刻に達したら、特殊アイテムを 1 つ出します。
      if (Time.timeSinceLevelLoad >= nextSpawnTime)
      {
        SpawnSpecialItem();
        nextSpawnTime = SpecialItemSpawnHelper.CreateNextSpawnTime(Time.timeSinceLevelLoad, maxTime, maxSpawnCount);
        spawnCount++;
      }
    }

    /// <summary>
    /// 特殊アイテムを 1 つ生成し、落下速度を設定します。
    /// </summary>
    /// <remarks>
    /// 生成位置は横方向だけランダムに決めます。
    /// 生成するときの回転は、プレハブに設定されている回転をそのまま使います。
    /// </remarks>
    void SpawnSpecialItem()
    {
      // 出現位置を作って、その場所にプレハブを 1 つ生成します。
      Vector3 spawnPosition = CreateSpawnPosition();
      GameObject SpecialItem = Instantiate(SpecialItemPrefab, spawnPosition, SpecialItemPrefab.transform.rotation);

      // 生成したあとで、下向きの速さを設定します。
      ApplyFallSpeed(SpecialItem);
    }

    /// <summary>
    /// 特殊アイテムを出す位置を作ります。
    /// </summary>
    /// <returns>特殊アイテムを生成する位置です。</returns>
    private Vector3 CreateSpawnPosition()
    {
      return SpecialItemSpawnHelper.CreateSpawnPosition(spawnWidth, transform);
    }

    /// <summary>
    /// 生成した特殊アイテムに下向きの速度を設定します。
    /// </summary>
    /// <param name="SpecialItem">落下させたい特殊アイテムの GameObject です。</param>
    private void ApplyFallSpeed(GameObject SpecialItem)
    {
      SpecialItemSpawnHelper.ApplyFallSpeed(SpecialItem, SpecialItemFallSpeed, nameof(SpecialItemGeneratorSC));
    }
  }
}
