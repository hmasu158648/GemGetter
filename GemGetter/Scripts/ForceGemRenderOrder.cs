namespace GemCorrecter
{
  using UnityEngine;

  [ExecuteAlways]
  /// <summary>
  /// 宝石まわりの描画順を強制的にそろえるクラスです。
  /// 本体・外側の光・パーティクルが重なったときに、見た目の順番が崩れないようにします。
  /// </summary>
  public class ForceGemRenderOrder : MonoBehaviour
  {
    /// <summary>
    /// 全Rendererに設定する Sorting Layer 名です。
    /// </summary>
    [Header("Sorting")]
    [Tooltip("描画に使う Sorting Layer 名です。")]
    [SerializeField] private string sortingLayerName = "Default";

    /// <summary>
    /// 宝石本体の Sorting Order です。
    /// 値が大きいほど手前に描画されます。
    /// </summary>
    [Tooltip("宝石本体の描画順です。")]
    [SerializeField] private int bodySortingOrder = 20;

    /// <summary>
    /// 外側の光（GemOuterGlow）の Sorting Order です。
    /// </summary>
    [Tooltip("外側の光（GemOuterGlow）の描画順です。")]
    [SerializeField] private int glowSortingOrder = 25;

    /// <summary>
    /// パーティクル用の Sorting Order です。
    /// </summary>
    [Tooltip("パーティクルの描画順です。")]
    [SerializeField] private int particleSortingOrder = 30;

    /// <summary>
    /// 宝石本体マテリアルに設定する Render Queue です。
    /// </summary>
    [Header("Render Queue")]
    [Tooltip("宝石本体の Render Queue です。")]
    [SerializeField] private int bodyRenderQueue = 3100;

    /// <summary>
    /// 外側の光（GemOuterGlow）マテリアルに設定する Render Queue です。
    /// </summary>
    [Tooltip("外側の光（GemOuterGlow）の Render Queue です。")]
    [SerializeField] private int glowRenderQueue = 3110;

    /// <summary>
    /// パーティクルのマテリアルに設定する Render Queue です。
    /// </summary>
    [Tooltip("パーティクルの Render Queue です。")]
    [SerializeField] private int particleRenderQueue = 3120;

    /// <summary>
    /// 有効化されたときに描画順を反映します。
    /// </summary>
    private void OnEnable()
    {
      Apply();
    }

    /// <summary>
    /// Inspector の値が変わったときに描画順を再反映します。
    /// </summary>
    private void OnValidate()
    {
      Apply();
    }

    /// <summary>
    /// 再生開始時に描画順を反映します。
    /// </summary>
    private void Start()
    {
      Apply();
    }

    /// <summary>
    /// 子オブジェクトを含む全Rendererへ描画順設定を適用します。
    /// </summary>
    [ContextMenu("Apply Render Order")]
    private void Apply()
    {
      // 非アクティブオブジェクトも含めてRendererを取得する。
      Renderer[] renderers = GetComponentsInChildren<Renderer>(true);

      foreach (Renderer renderer in renderers)
      {
        // まず共通のSorting Layerを設定する。
        renderer.sortingLayerName = sortingLayerName;

        // パーティクルかどうかで適用ルールを分ける。
        bool isParticleRenderer = renderer is ParticleSystemRenderer;

        if (isParticleRenderer)
        {
          // パーティクル専用の順番とRender Queueを設定する。
          renderer.sortingOrder = particleSortingOrder;
          ApplyMaterialRenderQueue(renderer, particleRenderQueue);
          continue;
        }

        // 通常Rendererは、マテリアル名で「外側の光」か「本体」かを判定する。
        foreach (Material material in renderer.sharedMaterials)
        {
          // 空スロットは処理しない。
          if (material == null) continue;

          if (material.shader.name.Contains("GemOuterGlow"))
          {
            // 外側の光は専用の順番を使う。
            renderer.sortingOrder = glowSortingOrder;
            material.renderQueue = glowRenderQueue;
          }
          else
          {
            // それ以外は本体用の順番を使う。
            renderer.sortingOrder = bodySortingOrder;
            material.renderQueue = bodyRenderQueue;
          }
        }
      }
    }

    /// <summary>
    /// 指定したRendererの全マテリアルに同じ Render Queue を設定します。
    /// </summary>
    /// <param name="renderer">設定対象のRendererです。</param>
    /// <param name="renderQueue">設定したい Render Queue 値です。</param>
    private void ApplyMaterialRenderQueue(Renderer renderer, int renderQueue)
    {
      foreach (Material material in renderer.sharedMaterials)
      {
        // 空スロットは処理しない。
        if (material == null) continue;

        material.renderQueue = renderQueue;
      }
    }
  }
}
