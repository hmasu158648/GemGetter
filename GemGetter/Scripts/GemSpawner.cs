namespace GemCorrecter
{
  using System.Collections.Generic;
  using UnityEngine;

  /// <summary>
  /// 宝石を決まった間隔で出し続けるスクリプトです。
  /// </summary>
  /// <remarks>
  /// 通常時とスペシャルモード時で生成間隔を切り替えながら、
  /// 宝石を上から落としてゲームの流れを作ります。
  /// </remarks>
  public class GemSpawner : MonoBehaviour
  {
    [Header("Prefab")]
    [Tooltip("生成する宝石プレハブの一覧です。")]
    [SerializeField] List<GameObject> gemPrefabs;

    [Header("Spawn Settings")]
    [Tooltip("通常時に宝石を出す間隔です。")]
    [SerializeField] float spawnRate = 1.25f;
    [Tooltip("スペシャルモード中の生成間隔です。")]
    [SerializeField] float specialSpawnRate = 0.1f;
    [Tooltip("スペシャルモードが続く時間です。")]
    [SerializeField] float specialModeTerm = 2f;
    [Tooltip("宝石を出せる横方向の範囲です。")]
    [SerializeField] float spawnWidth = 150f;

    [Header("Fall Settings")]
    [Tooltip("宝石の初期落下速度です。")]
    [SerializeField] float GemFallSpeed = 10f;
    [Tooltip("落下速度をどれだけ上げるかです。")]
    [SerializeField] float speedIncreaseRate = 0.5f;
    [Tooltip("落下速度の上限です。")]
    [SerializeField] float maxFallSpeed = 50f;

    [Header("Hierarchy Settings")]
    [Tooltip("生成した宝石を入れる親オブジェクトです。")]
    [SerializeField] Transform gemParent;

    // 次に宝石を生成する時刻です。
    private float _nextSpawnTime;
    // スペシャルモードが動いているかどうかです。
    private bool isSpecialActive = false;

    /// <summary>
    /// 開始時に、親オブジェクトと最初の生成時刻を準備します。
    /// </summary>
    void Start()
    {
      // 親が未設定なら、生成した宝石をまとめる入れ物を自動で作ります。
      if (gemParent == null)
      {
        GameObject parentObject = new GameObject("Generated Gems");
        gemParent = parentObject.transform;
      }

      // 最初の 1 個を出す予定時刻を決めます。
      _nextSpawnTime = Time.time + spawnRate;
    }

    /// <summary>
    /// 毎フレーム、宝石を出すタイミングかどうかを確認します。
    /// </summary>
    void Update()
    {
      // 予定時刻になったら、次の宝石を生成します。
      if (Time.time >= _nextSpawnTime)
      {
        // 宝石を 1 つ生成します。
        SpawnGem();

        // スペシャルモード中なら、次も短い間隔で出すようにします。
        _nextSpawnTime = Time.time + (isSpecialActive ? specialSpawnRate : spawnRate);

        // 時間がたつほど少しずつ速く落ちるようにして、難しさを上げます。
        if (GemFallSpeed < maxFallSpeed)
        {
          GemFallSpeed += speedIncreaseRate * Time.deltaTime;
        }
      }
    }

    /// <summary>
    /// 宝石を 1 つ生成します。
    /// </summary>
    void SpawnGem()
    {
      if (gemPrefabs == null || gemPrefabs.Count == 0)
      {
        Debug.LogWarning("宝石プレハブが設定されていません。");
        return;
      }

      // 用意してある宝石の中から、どれを出すかランダムに決めます。
      int index = Random.Range(0, gemPrefabs.Count);

      // 横方向だけランダムな位置を作ります。
      Vector3 spawnPosition = CreateSpawnPosition();

      // 決めたプレハブを、親オブジェクトの子として生成します。
      GameObject gem = Instantiate(
        gemPrefabs[index],
        spawnPosition,
        Quaternion.identity,
        gemParent
      );

      // 回転用スクリプトが付いている宝石だけ、回る速さをランダムにします。
      RotateObject rotateScript = gem.GetComponent<RotateObject>();

      if (rotateScript != null)
      {
        rotateScript.rotationSpeed = new Vector3(
          Random.Range(-200, 200),
          Random.Range(-200, 200),
          Random.Range(-200, 200)
        );
      }

      ApplyFallSpeed(gem);
    }

    /// <summary>
    /// 宝石を出す位置を作ります。
    /// </summary>
    /// <returns>宝石を生成する位置です。</returns>
    private Vector3 CreateSpawnPosition()
    {
      return new Vector3(
        Random.Range(-spawnWidth / 2, spawnWidth / 2),
        transform.position.y,
        transform.position.z
      );
    }

    /// <summary>
    /// 生成した宝石に下向きの速度を設定します。
    /// </summary>
    /// <param name="gem">速度を設定したい宝石です。</param>
    private void ApplyFallSpeed(GameObject gem)
    {
      Rigidbody rb = gem.GetComponent<Rigidbody>();

      // Rigidbody がある宝石だけ、下向きの速さを設定します。
      if (rb != null)
      {
        rb.velocity = new Vector3(0, -GemFallSpeed, 0);
      }
      else
      {
        Debug.LogWarning($"{gem.name} に Rigidbody がありません。");
      }
    }

    /// <summary>
    /// スペシャルモードを開始します。
    /// </summary>
    public void ActivateSpecial()
    {
      // スペシャルモード中は、宝石の出る間隔を短くします。
      isSpecialActive = true;

      // 一定時間後にスペシャルモードを終えます。
      Invoke(nameof(DeactivateSpecial), specialModeTerm);
    }

    /// <summary>
    /// スペシャルモードを終了します。
    /// </summary>
    void DeactivateSpecial()
    {
      // 通常の生成間隔に戻します。
      isSpecialActive = false;
    }
  }
}
