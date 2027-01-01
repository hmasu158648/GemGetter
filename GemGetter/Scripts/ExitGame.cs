namespace GemCorrecter
{
  using System.Collections;
  using System.Collections.Generic;
  using UnityEngine;

  /// <summary>
  /// プレイ中に Esc キーが押されたら、ゲームを終了するためのスクリプトです。
  /// </summary>
  /// <remarks>
  /// Unity Editor で動かしているときは再生を止め、
  /// 実際のアプリではゲームを終了します。
  /// </remarks>
  public class ExitGame : MonoBehaviour
  {
    /// <summary>
    /// 毎フレーム Esc キーが押されたかどうかを確認します。
    /// </summary>
    void Update()
    {
      EndGame();
    }

    /// <summary>
    /// Esc キーが押されたら、実行中の環境に合わせてゲームを終了します。
    /// </summary>
    private void EndGame()
    {
      // 終了キーとして Esc が押されたときだけ処理します。
      if (Input.GetKey(KeyCode.Escape))
      {

#if UNITY_EDITOR
        // Editor 上ではアプリ終了の代わりに、再生モードを止めます。
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // ビルドしたゲームでは、アプリそのものを終了します。
        Application.Quit();
#endif
      }

    }
  }
}
