namespace GemCorrecter
{
  using UnityEngine;

  /// <summary>
  /// オブジェクトを毎フレーム少しずつ回転させるスクリプトです。
  /// </summary>
  /// <remarks>
  /// X、Y、Z の各軸ごとに回す速さを決めて、
  /// 見た目に動きが出るようにします。
  /// </remarks>
  public class RotateObject : MonoBehaviour
  {
    /// <summary>
    /// 1 秒あたりにどれくらい回すかを、X・Y・Z ごとに決める値です。
    /// </summary>
    public Vector3 rotationSpeed = new Vector3(20, 20, 20);

    /// <summary>
    /// 毎フレーム、現在の回転に少しずつ角度を足します。
    /// </summary>
    void Update()
    {
      // Time.deltaTime を掛けて、PC の速さが違っても同じくらいの速さで回るようにします。
      transform.Rotate(rotationSpeed * Time.deltaTime);
    }
  }
}
