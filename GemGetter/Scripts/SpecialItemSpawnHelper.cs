using UnityEngine;

namespace GemCorrecter
{

  /// <summary>
  /// 特殊アイテムを生成するときに使う、共通処理をまとめたヘルパークラスです。
  /// </summary>
  /// <remarks>
  /// このクラスでは、特殊アイテムを「どの親オブジェクトの下に置くか」、
  /// 「何秒後に出すか」、「どの場所に出すか」、「どの速さで落とすか」を計算します。
  /// </remarks>
  public static class SpecialItemSpawnHelper
  {
    /// <summary>
    /// 特殊アイテムを入れておく親オブジェクトの Transform を取得します。
    /// </summary>
    /// <remarks>
    /// 先に Inspector などで親が設定されている場合は、その親をそのまま使います。
    /// 設定されていない場合は、<paramref name="parentName"/> と同じ名前の GameObject をシーン内から探します。
    /// 親が見つからなかった場合は <c>null</c> を返します。
    /// </remarks>
    /// <param name="configuredParent">
    /// Inspector などからあらかじめ設定された親 Transform です。
    /// <c>null</c> でなければ、この Transform が優先されます。
    /// </param>
    /// <param name="parentName">
    /// <paramref name="configuredParent"/> が <c>null</c> のときに、シーン内から探す GameObject の名前です。
    /// </param>
    /// <returns>
    /// 使用する親 Transform です。見つからなかった場合は <c>null</c> です。
    /// </returns>
    public static Transform ResolveParent(Transform configuredParent, string parentName)
    {
      // すでに親が設定されているなら、その参照をそのまま使う
      if (configuredParent != null)
      {
        return configuredParent;
      }

      // 未設定の場合のみ、名前で親オブジェクトをシーンから探す
      GameObject parentObject = GameObject.Find(parentName);

      // 見つかったときは Transform を返し、見つからなければ null を返す
      return parentObject != null ? parentObject.transform : null;
    }

    /// <summary>
    /// 最初の特殊アイテムを、ゲーム開始から何秒後に出すかを決めます。
    /// </summary>
    /// <remarks>
    /// <paramref name="initialDelay"/> の分だけ必ず待ったあと、
    /// <paramref name="maxTime"/> を <paramref name="splitCount"/> で分けた範囲の中からランダムな時間を足します。
    /// <paramref name="splitCount"/> が 0 以下だと割り算で困るため、最低でも 1 として扱います。
    /// </remarks>
    /// <param name="initialDelay">最初のアイテムを出す前に、必ず待つ秒数です。</param>
    /// <param name="maxTime">生成タイミングを決めるために使う最大時間です。</param>
    /// <param name="splitCount">最大時間を何個の区間に分けて考えるかを表す数です。</param>
    /// <returns>最初の特殊アイテムを出す予定時刻です。</returns>
    public static float CreateInitialSpawnTime(float initialDelay, float maxTime, int splitCount)
    {
      // 0除算を避けるため、分割数は最低1を保証する
      int safeSplitCount = Mathf.Max(1, splitCount);

      // 初期遅延に、0〜(maxTime/safeSplitCount) のランダム時間を足して最初の生成時刻を決める
      return initialDelay + Random.Range(0f, maxTime / safeSplitCount);
    }

    /// <summary>
    /// 2 回目以降の特殊アイテムを、次に何秒の時点で出すかを決めます。
    /// </summary>
    /// <remarks>
    /// 現在の経過時間 <paramref name="elapsedTime"/> に、ランダムに決めた待ち時間を足します。
    /// 待ち時間は最低でも <paramref name="minimumInterval"/> 秒になるため、
    /// 特殊アイテムが短い間隔で出すぎることを防げます。
    /// <paramref name="maxSpawnCount"/> が 0 以下だと割り算で困るため、最低でも 1 として扱います。
    /// </remarks>
    /// <param name="elapsedTime">ゲーム開始から現在までに経過した秒数です。</param>
    /// <param name="maxTime">特殊アイテムを出す時間全体の目安です。</param>
    /// <param name="maxSpawnCount">特殊アイテムを最大で何回くらい出すかの目安です。</param>
    /// <param name="minimumInterval">次の生成までに最低限空けたい秒数です。</param>
    /// <returns>次の特殊アイテムを出す予定時刻です。</returns>
    public static float CreateNextSpawnTime(float elapsedTime, float maxTime, int maxSpawnCount, float minimumInterval = 10f)
    {
      // 0除算を避けるため、生成回数は最低1を保証する
      int safeSpawnCount = Mathf.Max(1, maxSpawnCount);

      // 1回あたりの目安間隔を計算する
      float maxInterval = maxTime / safeSpawnCount;

      // 最低間隔以上になるようにランダム間隔を決める
      float interval = Random.Range(minimumInterval, Mathf.Max(minimumInterval, maxInterval));

      // 現在時刻に間隔を加えて、次の生成時刻を返す
      return elapsedTime + interval;
    }

    /// <summary>
    /// 特殊アイテムを出す位置を作ります。
    /// </summary>
    /// <remarks>
    /// 横方向の X 座標だけをランダムに決めます。
    /// 高さの Y 座標と奥行きの Z 座標は <paramref name="origin"/> と同じ値を使うため、
    /// 基準位置と同じ高さ・奥行きにアイテムを出せます。
    /// たとえば <paramref name="spawnWidth"/> が 10 なら、X 座標は -5 から +5 の間になります。
    /// </remarks>
    /// <param name="spawnWidth">アイテムを出してよい横幅です。</param>
    /// <param name="origin">Y 座標と Z 座標の基準にする Transform です。</param>
    /// <returns>特殊アイテムを生成する位置です。</returns>
    public static Vector3 CreateSpawnPosition(float spawnWidth, Transform origin)
    {
      // Xのみランダム化し、Y/Zは基準Transformの位置をそのまま使う
      return new Vector3(Random.Range(-spawnWidth / 2f, spawnWidth / 2f), origin.position.y, origin.position.z);
    }

    /// <summary>
    /// 生成した特殊アイテムに、下向きの落下速度を設定します。
    /// </summary>
    /// <remarks>
    /// <paramref name="target"/> に Rigidbody が付いていれば、その velocity を変更して下方向に動かします。
    /// Rigidbody が付いていない場合は速度を設定できないため、Console に警告を出して処理を終わります。
    /// </remarks>
    /// <param name="target">落下させたい特殊アイテムの GameObject です。</param>
    /// <param name="fallSpeed">下向きに動かす速さです。</param>
    /// <param name="generatorName">警告ログに表示する、生成処理側の名前です。</param>
    public static void ApplyFallSpeed(GameObject target, float fallSpeed, string generatorName)
    {
      // 速度設定に必要な Rigidbody を取得する
      Rigidbody rb = target.GetComponent<Rigidbody>();

      // Rigidbody がない場合は処理できないため警告だけ出して終了する
      if (rb == null)
      {
        Debug.LogWarning($"{generatorName}: {target.name} に Rigidbody がありません。");

        return;
      }

      // 下方向に一定速度を設定して落下させる
      rb.velocity = new Vector3(0f, -fallSpeed, 0f);
    }
  }
}
