namespace GemCorrecter
{
  using System.Collections;
  using System.Collections.Generic;
  using UnityEngine;
  using UnityEngine.SceneManagement;

  /// <summary>
  /// ボタン操作などをきっかけに、シーン遷移をまとめて管理するクラスです。
  /// 画面フェードとBGMフェードを組み合わせて、自然に画面を切り替えます。
  /// </summary>
  public class SceneChangeManager : MonoBehaviour
  {

    /// <summary>
    /// BGMフェードを担当するコンポーネントへの参照です。
    /// </summary>
    private BGMFade BGM_Fade;

    /// <summary>
    /// ゲーム開始時に呼ばれ、必要な参照を取得します。
    /// </summary>
    void Start()
    {
      // シーン内のBGMAudioManagerを探して、BGMFadeを取得する。
      BGM_Fade = GameObject.Find("BGMAudioManager").GetComponent<BGMFade>();
    }

    /// <summary>
    /// Title から Main へ遷移するときに呼ぶ処理です。
    /// </summary>
    public void OnTransitionToGameScene()
    {
      // 先にBGMをフェードアウトする。
      BGM_Fade.FadeOutBGM();

      // 画面を暗転させ、暗転完了後にMainシーンへ移動する。
      FadeIOManager.instance.FadeOutIn(SceneToMain);
    }

    /// <summary>
    /// Title へ戻るときに呼ぶ処理です。
    /// </summary>
    public void OnTransitionToTitleScene()
    {
      // 先にBGMをフェードアウトする。
      BGM_Fade.FadeOutBGM();

      // 画面フェード後にTitleシーンへ移動する。
      FadeIOManager.instance.FadeOutIn(SceneToTitle);
    }

    /// <summary>
    /// GameClear へ遷移するときに呼ぶ処理です。
    /// </summary>
    public void OnTransitionToGameClear()
    {
      // 現在はBGMフェードアウトを使わず、画面フェードのみ行う設定。
      // BGM_Fade.FadeOutBGM();

      // 画面フェード後にGameClearシーンへ移動する。
      FadeIOManager.instance.FadeOutIn(SceneToGameClear);
    }

    /// <summary>
    /// GameOver へ遷移するときに呼ぶ処理です。
    /// </summary>
    public void OnTransitionToGameOver()
    {
      // 現在はBGMフェードアウトを使わず、画面フェードのみ行う設定。
      // BGM_Fade.FadeOutBGM();

      // 画面フェード後にGameOverシーンへ移動する。
      FadeIOManager.instance.FadeOutIn(SceneToGameOver);
    }

    /// <summary>
    /// HowToPlay へ遷移するときに呼ぶ処理です。
    /// </summary>
    public void OnTransitionToHowToPlay()
    {
      // 先にBGMをフェードアウトする。
      BGM_Fade.FadeOutBGM();

      // 画面フェード後にHowToPlayシーンへ移動する。
      FadeIOManager.instance.FadeOutIn(SceneToHowToPlay);
    }

    /// <summary>
    /// ゲームを終了するときに呼ぶ処理です。
    /// </summary>
    public void OnTransitionToQuitGame()
    {
      // 終了前にBGMをフェードアウトする。
      BGM_Fade.FadeOutBGM();

      // 画面フェード後に終了処理を実行する。
      FadeIOManager.instance.FadeOutIn(QuitGame);
    }

    /// <summary>
    /// Title シーンを読み込みます。
    /// </summary>
    void SceneToTitle()
    {
      SceneManager.LoadScene("Title");
    }

    /// <summary>
    /// Main シーンを読み込みます。
    /// </summary>
    void SceneToMain()
    {
      SceneManager.LoadScene("Main");
    }

    /// <summary>
    /// GameClear シーンを読み込みます。
    /// </summary>
    void SceneToGameClear()
    {
      SceneManager.LoadScene("GameClear");
    }

    /// <summary>
    /// GameOver シーンを読み込みます。
    /// </summary>
    void SceneToGameOver()
    {
      SceneManager.LoadScene("GameOver");
    }

    /// <summary>
    /// HowToPlay シーンを読み込みます。
    /// </summary>
    void SceneToHowToPlay()
    {
      SceneManager.LoadScene("HowToPlay");
    }

    /// <summary>
    /// ゲーム終了処理を行います。
    /// エディタ再生中とビルド実行中で終了方法が異なります。
    /// </summary>
    public void QuitGame()
    {
#if UNITY_EDITOR
      // Unityエディタ上では再生を停止する。
      UnityEditor.EditorApplication.isPlaying = false;
#else
      // ビルドしたゲームではアプリを終了する。
      Application.Quit();
#endif
    }
  }
}
