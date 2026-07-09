namespace GemCorrecter
{
  using System.Collections;
  using System.Collections.Generic;
  using UnityEngine;

  /// <summary>
  /// モンスターを決まった間隔で出し続けるスクリプトです。
  /// </summary>
  /// <remarks>
  /// 時間がたつほど出現間隔を少しずつ短くし、
  /// 落下速度も上げてゲームをだんだん難しくします。
  /// </remarks>
  public class MonsterGenerator : MonoBehaviour
  {
    [Header("Prefab")]
    [Tooltip("生成するモンスターのプレハブ一覧です。")]
    [SerializeField] List<GameObject> MonsterPrefabs;
    [Tooltip("モンスターが消えたときに出すエフェクトです。")]
    [SerializeField] GameObject destroyEffectPrefab;

    [Header("Spawn Settings")]
    [Tooltip("モンスターを出す基本間隔です。")]
    [SerializeField] float spawnRate = 2.0f;
    [Tooltip("モンスターを出せる横方向の範囲です。")]
    [SerializeField] float spawnWidth = 150f;
    [Tooltip("特殊アイテム後にモンスターを出さない時間です。")]
    [SerializeField] float enemyNotAppear = 3f;

    [Header("Fall Settings")]
    [Tooltip("最初の落下速度です。")]
    [SerializeField] float initialFallSpeed = -20f;
    [Tooltip("1 回ごとに増える落下速度です。")]
    [SerializeField] float fallSpeedIncrease = 0.5f;
    [Tooltip("落下速度の下限です。")]
    [SerializeField] float maxFallSpeed = -50f;
    [Tooltip("モンスターの出現間隔をどれだけ縮めるかです。")]
    [SerializeField] float spawnRateDecay = 0.05f;
    [Tooltip("出現間隔の最小値です。")]
    [SerializeField] float minimumSpawnRate = 0.5f;

    // 現在の落下速度です。
    private float currentFallSpeed;
    // 次のモンスター生成時刻です。
    private float _nextSpawnTime;
    // 生成を止めるかどうかのフラグです。
    private bool _canSpawn = true;
    // 生成したモンスターを入れる親です。
    private Transform _generatedMonstersRoot;

    /// <summary>
    /// 開始時に、生成速度と親オブジェクトを準備します。
    /// </summary>
    void Start()
    {
      // 最初の 1 体を出す予定時刻と、現在の落下速度を初期化します。
      _nextSpawnTime = Time.time + spawnRate;
      currentFallSpeed = initialFallSpeed;

      // 生成したモンスターをまとめる親オブジェクトを用意します。
      GameObject root = GameObject.Find("GeneratedMonsters");
      if (root == null)
      {
        root = new GameObject("GeneratedMonsters");
      }
      _generatedMonstersRoot = root.transform;
    }

    /// <summary>
    /// 毎フレーム、モンスターを出すタイミングかどうかを確認します。
    /// </summary>
    void Update()
    {
      // 予定時刻になっていて、生成停止中でなければ次のモンスターを出します。
      if (Time.time >= _nextSpawnTime && _canSpawn)
      {
        SpawnMonster();

        // 出現間隔を少しずつ短くして、難しさを上げます。
        spawnRate = Mathf.Max(spawnRate - spawnRateDecay, minimumSpawnRate);

        // 次の生成予定時刻を更新します。
        _nextSpawnTime = Time.time + spawnRate;
      }
    }

    /// <summary>
    /// モンスターを 1 体生成します。
    /// </summary>
    void SpawnMonster()
    {
      // 横方向だけランダムな位置を作ります。
      Vector3 spawnPosition = CreateSpawnPosition();

      // 用意してあるモンスターの中から、どれを出すかランダムに決めます。
      int randomIndex = Random.Range(0, MonsterPrefabs.Count);
      GameObject selectedMonsterPrefab = MonsterPrefabs[randomIndex];
      GameObject monster = Instantiate(selectedMonsterPrefab, spawnPosition, Quaternion.identity, _generatedMonstersRoot);

      // 見た目に変化を出すため、少し大きさをランダムに変えます。
      float scale = Random.Range(12f, 20f);
      monster.transform.localScale = new Vector3(scale, scale, scale);

      // 生成したモンスターに、現在の落下速度を設定します。
      ApplyFallSpeed(monster);

      // 回転用スクリプトがあるモンスターだけ、回る速さをランダムにします。
      RotateObject rotateScript = monster.GetComponent<RotateObject>();
      if (rotateScript != null)
      {
        rotateScript.rotationSpeed = new Vector3(Random.Range(-200, 200), Random.Range(-200, 200), Random.Range(-200, 200));
      }
    }

    /// <summary>
    /// モンスターを出す位置を作ります。
    /// </summary>
    /// <returns>モンスターを生成する位置です。</returns>
    private Vector3 CreateSpawnPosition()
    {
      return new Vector3(Random.Range(-spawnWidth / 2, spawnWidth / 2), transform.position.y, 70);
    }

    /// <summary>
    /// 生成したモンスターに下向きの速度を設定します。
    /// </summary>
    /// <param name="monster">速度を設定したいモンスターです。</param>
    private void ApplyFallSpeed(GameObject monster)
    {
      Rigidbody rb = monster.GetComponent<Rigidbody>();

      // 回を重ねるごとに少し速くしつつ、速くなりすぎないよう上限を決めます。
      currentFallSpeed = Mathf.Max(currentFallSpeed - fallSpeedIncrease, maxFallSpeed);

      // 設定した下向き速度で落下させます。
      rb.velocity = new Vector3(0, currentFallSpeed, 0);
    }

    /// <summary>
    /// 特殊アイテム取得後に、モンスターを一気に消します。
    /// </summary>
    public void OnSpecialItemCollected()
    {
      // 今画面にいるモンスターを全部集めて、一気に消します。
      GameObject[] monsters = GameObject.FindGameObjectsWithTag("Monster");
      foreach (GameObject monster in monsters)
      {
        // 消える場所にエフェクトを出してから破棄します。
        if (destroyEffectPrefab != null)
        {
          Instantiate(destroyEffectPrefab, monster.transform.position, Quaternion.identity);
        }
        Destroy(monster);
      }

      // 少しの間だけ新しいモンスターの出現も止めます。
      StartCoroutine(ResumeSpawning());
    }

    /// <summary>
    /// 少し待ってから、モンスターの生成を再開します。
    /// </summary>
    /// <returns>Unity が使うコルーチンです。</returns>
    IEnumerator ResumeSpawning()
    {
      // 特殊アイテムの効果中は、新しいモンスターを出しません。
      _canSpawn = false;

      // 設定した秒数だけ待ってから再開します。
      yield return new WaitForSeconds(enemyNotAppear);
      _canSpawn = true;
    }
  }
}
