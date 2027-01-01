namespace GemCorrecter
{
  using System.Collections;
  using System.Collections.Generic;
  using UnityEngine;

  /// <summary>
  /// 時計アイテムを、決まった時間内に数回だけ出すためのスクリプトです。
  /// </summary>
  /// <remarks>
  /// 出しすぎを防ぐために、生成間隔と生成回数をまとめて管理します。
  /// </remarks>
  public class ClockItemGenerator : MonoBehaviour
  {
    [Header("Prefab")]
    [Tooltip("生成する時計アイテムのプレハブです。")]
    [SerializeField] GameObject clockItemPrefab;

    [Header("Spawn Settings")]
    [Tooltip("時計アイテムを出せる横方向の範囲です。")]
    [SerializeField] float spawnWidth = 150f;
    [Tooltip("時計アイテムを下に落とす速さです。")]
    [SerializeField] float clockFallSpeed;
    [Tooltip("時計アイテムの生成を続ける最大時間です。")]
    [SerializeField] float maxTime = 35f;
    [Tooltip("次の生成までに最低限あけたい時間です。")]
    [SerializeField] float minSpawnInterval = 7f;
    [Tooltip("残り時間表示やシーン切り替え判定に使うカウントダウン管理です。")]
    [SerializeField] CountDownTimer countDownTimer;
    [Tooltip("時計アイテムを何回まで出すかです。")]
    [SerializeField] int maxSpawns = 2;

    // 最後に時計アイテムを生成した時刻です。
    private float lastSpawnTime = 0f;

    /// <summary>
    /// ゲーム開始時に、時計アイテムを出す予定を作ります。
    /// </summary>
    void Start()
    {
      // 最大時間を回数で割って、おおまかな間隔を作ります。
      float timeInterval = maxTime / maxSpawns;

      for (int i = 0; i < maxSpawns; i++)
      {
        // 各区間の中で少しランダムな時刻を選び、偏りすぎないようにします。
        float spawnTime = i * timeInterval + Random.Range(0, timeInterval);
        StartCoroutine(SpawnAtTime(spawnTime));
      }
    }

    /// <summary>
    /// 指定した時間まで待ってから、時計アイテムを 1 つ出します。
    /// </summary>
    /// <param name="delay">生成まで待つ秒数です。</param>
    /// <returns>Unity が使うコルーチンです。</returns>
    IEnumerator SpawnAtTime(float delay)
    {
      // まずは指定された時刻まで待ちます。
      yield return new WaitForSeconds(delay);

      // 前回の生成から十分時間が経っているなら、そのまま出します。
      if (Time.time - lastSpawnTime >= minSpawnInterval)
      {
        SpawnSpecialItem();
        lastSpawnTime = Time.time;
      }
      else
      {
        // まだ早い場合は、足りないぶんだけ待ってから出します。
        yield return new WaitForSeconds(minSpawnInterval - (Time.time - lastSpawnTime));
        SpawnSpecialItem();
        lastSpawnTime = Time.time;
      }
    }

    /// <summary>
    /// 時計アイテムを 1 つ生成して、落下速度を設定します。
    /// </summary>
    void SpawnSpecialItem()
    {
      // 横方向だけランダムな位置に 1 つ生成します。
      Vector3 spawnPosition = CreateSpawnPosition();
      GameObject specialItem = Instantiate(clockItemPrefab, spawnPosition, Quaternion.Euler(0f, 0f, 0));

      // 生成したあとで、下向きの速さを設定します。
      ApplyFallSpeed(specialItem);
    }

    /// <summary>
    /// 生成する位置を作ります。
    /// </summary>
    /// <returns>時計アイテムを出す位置です。</returns>
    private Vector3 CreateSpawnPosition()
    {
      return new Vector3(Random.Range(-spawnWidth / 2, spawnWidth / 2), transform.position.y, transform.position.z);
    }

    /// <summary>
    /// 生成した時計アイテムを下向きに動かします。
    /// </summary>
    /// <param name="specialItem">落下速度を設定したい時計アイテムです。</param>
    private void ApplyFallSpeed(GameObject specialItem)
    {
      Rigidbody rb = specialItem.GetComponent<Rigidbody>();

      // Rigidbody に下向きの速度を入れて、そのまま落下させます。
      rb.velocity = new Vector3(0, -clockFallSpeed, 0);
    }
  }
}
