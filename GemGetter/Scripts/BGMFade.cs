namespace GemCorrecter
{
  using System.Collections;
  using UnityEngine;
  using UnityEngine.SceneManagement;

  [RequireComponent(typeof(AudioSource))]
  /// <summary>
  /// シーンが切り替わってもBGMを流し続ける管理クラスです。
  /// シーン名に合わせて曲を切り替え、必要なときにフェード演出を呼びます。
  /// </summary>
  public class BGMFade : MonoBehaviour
  {
    /// <summary>
    /// タイトル画面で使うBGMです。
    /// </summary>
    [Header("BGMクリップ設定")]
    [Tooltip("タイトル画面で再生するBGMを設定します。")]
    [SerializeField] private AudioClip BGM_Title;

    /// <summary>
    /// メインゲーム中に使うBGMです。
    /// </summary>
    [Tooltip("Main / HowToPlay / GameOver / GameClear で使うBGMを設定します。")]
    [SerializeField] private AudioClip BGM_Main;

    /// <summary>
    /// 実際に音を再生するAudioSourceです。
    /// </summary>
    [Header("再生コンポーネント設定")]
    [Tooltip("BGMを再生するAudioSourceです。未設定なら同じGameObjectから自動取得します。")]
    [SerializeField] private AudioSource audioSource;

    /// <summary>
    /// 1つ前にいたシーン名を覚えておく変数です。
    /// </summary>
    private string beforeScene;

    /// <summary>
    /// ほかのクラスからこのBGM管理を使うための参照です。
    /// </summary>
    public static BGMFade BGM_instance { get; private set; }

    /// <summary>
    /// 最初に1回だけ呼ばれる初期化処理です。
    /// BGM管理を1つに固定し、AudioSourceの準備をします。
    /// </summary>
    private void Awake()
    {
      // どのシーンでもBGM管理役を1つだけにする。
      if (BGM_instance != null && BGM_instance != this)
      {
        Destroy(gameObject);
        return;
      }

      // このオブジェクトを「唯一のBGM管理役」として登録する。
      BGM_instance = this;

      // シーン遷移しても消えないようにする。
      DontDestroyOnLoad(gameObject);

      // Inspectorで未設定でも動くように自動で取得する。
      if (audioSource == null)
      {
        audioSource = GetComponent<AudioSource>();
      }

      // AudioSourceがないと再生できないので、ここで止める。
      if (audioSource == null)
      {
        Debug.LogError("AudioSource component is missing on BGMAudioManager.");
        enabled = false;
        return;
      }
    }

    /// <summary>
    /// コンポーネントが有効になったときに呼ばれます。
    /// シーン変更イベントの受け取りを開始します。
    /// </summary>
    private void OnEnable()
    {
      // シーンが変わったことを受け取る準備をする。
      SceneManager.activeSceneChanged += OnActiveSceneChanged;
    }

    /// <summary>
    /// コンポーネントが無効になったときに呼ばれます。
    /// シーン変更イベントの受け取りを停止します。
    /// </summary>
    private void OnDisable()
    {
      // 無効化されたら登録を外し、重複呼び出しを防ぐ。
      SceneManager.activeSceneChanged -= OnActiveSceneChanged;
    }

    /// <summary>
    /// ゲーム開始直後に呼ばれます。
    /// 現在のシーン名を見て、最初のBGMを再生します。
    /// </summary>
    private void Start()
    {
      // 念のため、開始時にもAudioSourceを確認する。
      if (audioSource == null)
      {
        audioSource = GetComponent<AudioSource>();
      }

      // ここでも見つからなければ、以降の処理は行わない。
      if (audioSource == null) return;

      // 今のシーン名を覚えて、そのシーン用のBGMを再生する。
      beforeScene = SceneManager.GetActiveScene().name;
      PlayBGMBySceneName(beforeScene);
    }

    /// <summary>
    /// シーンが切り替わった瞬間に呼ばれます。
    /// 新しいシーンに合うBGMへ切り替えます。
    /// </summary>
    /// <param name="prevScene">切り替え前のシーンです（情報として受け取ります）。</param>
    /// <param name="nextScene">切り替え後のシーンです。</param>
    private void OnActiveSceneChanged(Scene prevScene, Scene nextScene)
    {
      // 参照が切れていた場合でも、もう一度取得を試す。
      if (audioSource == null)
      {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
          Debug.LogError("AudioSource is null!");
          return;
        }
      }

      // 次のシーン名に合わせてBGMを切り替える。
      PlayBGMBySceneName(nextScene.name);

      // 次の判定で使えるよう、直前シーン名を更新する。
      beforeScene = nextScene.name;
    }

    /// <summary>
    /// シーン名に合わせて再生するBGMを選び、必要なら再生を切り替えます。
    /// </summary>
    /// <param name="sceneName">現在のシーン名です。</param>
    private void PlayBGMBySceneName(string sceneName)
    {
      // 1. シーン名に対応するBGMを選ぶ。
      AudioClip nextClip = null;

      if (sceneName == "Title")
      {
        // タイトル画面はタイトル用BGMを使う。
        nextClip = BGM_Title;
      }
      else if (sceneName == "Main")
      {
        // メイン画面はメイン用BGMを使う。
        nextClip = BGM_Main;
      }
      else if (sceneName == "HowToPlay")
      {
        // 遊び方画面もメイン用BGMを使う。
        nextClip = BGM_Main;
      }
      else if (sceneName == "GameOver")
      {
        // ゲームオーバー画面もメイン用BGMを使う。
        nextClip = BGM_Main;
      }
      else if (sceneName == "GameClear")
      {
        // クリア画面もメイン用BGMを使う。
        nextClip = BGM_Main;
      }

      // 2. 対応するBGMがないシーンでは再生しない。
      if (nextClip == null)
      {
        Debug.LogWarning($"BGMが設定されていないシーンです: {sceneName}");
        return;
      }

      // 3. すでに同じ曲を流しているなら、切り替えない。
      if (audioSource.clip == nextClip && audioSource.isPlaying)
      {
        return;
      }

      // 4. 曲を差し替えて再生する。
      audioSource.clip = nextClip;
      audioSource.Play();
    }

    /// <summary>
    /// AnimatorのfadeInトリガーを使ってBGMのフェードインを開始します。
    /// </summary>
    public void FadeInBGM()
    {
      // Animator側のfadeInトリガーで音量演出を始める。
      Animator animator = GetComponent<Animator>();

      if (animator != null)
      {
        animator.SetTrigger("fadeIn");
      }
      // Animatorがない場合は、フェード演出なしでそのままになります。
    }

    /// <summary>
    /// BGMのフェードアウトを開始します。
    /// </summary>
    public void FadeOutBGM()
    {
      // フェードアウトは時間待ちがあるのでコルーチンで行う。
      StartCoroutine(FadeOut());
    }

    /// <summary>
    /// AnimatorにfadeOutを送ってから、演出時間ぶん待機します。
    /// </summary>
    private IEnumerator FadeOut()
    {
      // Animator側のfadeOutトリガーを呼び、演出時間だけ待つ。
      Animator animator = GetComponent<Animator>();

      if (animator != null)
      {
        animator.SetTrigger("fadeOut");
      }

      // Animatorの遷移時間に合わせて2秒待つ。
      yield return new WaitForSeconds(2f);
    }
  }
}
