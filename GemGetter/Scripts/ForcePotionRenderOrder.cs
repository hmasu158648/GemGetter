namespace GemCorrecter
{
  using UnityEngine;

  /// <summary>
  /// ポーションモデルのパーツ名に合わせて、描画順と Render Queue をそろえる補助コンポーネントです。
  /// </summary>
  /// <remarks>
  /// 半透明のガラス・液体・発光パーツが重なったときの前後関係を安定させるため、
  /// Edit Mode でも自動適用されるようにしています。
  /// </remarks>
  [ExecuteAlways]
  public class ForcePotionRenderOrder : MonoBehaviour
  {
    [Header("Sorting")]
    [Tooltip("すべての Renderer にそろえて設定する Sorting Layer 名です。")]
    [SerializeField] private string sortingLayerName = "Default";
    [Tooltip("同じ Sorting Layer 内で、どの順番で描くかを決める値です。")]
    [SerializeField] private int sortingOrder = 80;

    [Header("Render Queue")]
    [Tooltip("本体パーツに使う基本の Render Queue です。")]
    [SerializeField] private int bodyRenderQueue = 3300;
    [Tooltip("液体パーツを本体より少し前に描くための Render Queue です。")]
    [SerializeField] private int liquidRenderQueue = 3350;
    [Tooltip("ガラスを液体よりさらに前に描くための Render Queue です。")]
    [SerializeField] private int glassRenderQueue = 3400;
    [Tooltip("発光やリングなどのエフェクトを一番前に近い順で描くための Render Queue です。")]
    [SerializeField] private int effectRenderQueue = 3450;

    [Header("Debug")]
    [Tooltip("オンにすると、どのマテリアルへどの Queue を設定したかを Console に出します。")]
    [SerializeField] private bool logAppliedMaterials = false;

    /// <summary>
    /// コンポーネントが有効になったときに、描画順の設定を反映します。
    /// </summary>
    private void OnEnable()
    {
      Apply();
    }

    /// <summary>
    /// Inspector の値が変わったときに、すぐ見た目へ反映します。
    /// </summary>
    private void OnValidate()
    {
      Apply();
    }

    /// <summary>
    /// 再生開始時にも、念のため描画順の設定を反映します。
    /// </summary>
    private void Start()
    {
      Apply();
    }

    /// <summary>
    /// 子オブジェクトも含めた Renderer を集めて、Sorting と Render Queue をまとめて設定します。
    /// </summary>
    private void Apply()
    {
      Renderer[] renderers = GetComponentsInChildren<Renderer>(true);

      foreach (Renderer renderer in renderers)
      {
        // まずは Renderer 自体の描画レイヤーと順番をそろえます。
        renderer.sortingLayerName = sortingLayerName;
        renderer.sortingOrder = sortingOrder;

        Material[] materials = renderer.sharedMaterials;

        foreach (Material material in materials)
        {
          if (material == null) continue;

          // 名前や Shader の種類から、この素材に合う描画順を決めます。
          int queue = GetRenderQueue(material, renderer);
          material.renderQueue = queue;

          if (logAppliedMaterials)
          {
            Debug.Log($"{renderer.name} / {material.name} / Queue: {queue}", this);
          }
        }
      }
    }

    /// <summary>
    /// マテリアル名や Renderer 名を見て、どの Render Queue を使うかを決めます。
    /// </summary>
    /// <param name="material">描画順を決めたいマテリアルです。</param>
    /// <param name="renderer">そのマテリアルを使っている Renderer です。</param>
    /// <returns>この素材に設定する Render Queue の値です。</returns>
    private int GetRenderQueue(Material material, Renderer renderer)
    {
      string materialName = material.name.ToLower();
      string rendererName = renderer.name.ToLower();

      // ガラス部分
      if (materialName.Contains("glass") ||
          rendererName.Contains("glass") ||
          materialName.Contains("bottle") ||
          rendererName.Contains("bottle"))
      {
        return glassRenderQueue;
      }

      // 液体部分
      if (materialName.Contains("liquid") ||
          rendererName.Contains("liquid") ||
          materialName.Contains("red") ||
          materialName.Contains("green") ||
          materialName.Contains("potion") ||
          rendererName.Contains("identifychannel"))
      {
        return liquidRenderQueue;
      }

      // 光・リング・チャンネル・ダスト系
      if (materialName.Contains("ring") ||
          rendererName.Contains("ring") ||
          materialName.Contains("dust") ||
          rendererName.Contains("dust") ||
          materialName.Contains("channel") ||
          rendererName.Contains("channel") ||
          material.shader.name.ToLower().Contains("particle") ||
          material.shader.name.ToLower().Contains("additive"))
      {
        return effectRenderQueue;
      }

      // コルク、キャップ、本体など
      if (materialName.Contains("cork") ||
          rendererName.Contains("cork") ||
          materialName.Contains("cap") ||
          rendererName.Contains("cap"))
      {
        return bodyRenderQueue;
      }

      return bodyRenderQueue;
    }

    [ContextMenu("Apply Render Order")]
    /// <summary>
    /// Inspector のメニューから手動で描画順をかけ直したいときに使います。
    /// </summary>
    private void ApplyFromContextMenu()
    {
      Apply();
    }
  }
}
