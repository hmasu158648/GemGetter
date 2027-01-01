namespace GemCorrecter
{
  using System.Collections;
  using System.Collections.Generic;
  using UnityEngine;
  using UnityEngine.UI;
  using DG.Tweening;

  /// <summary>
  /// 遊び方画面のページを切り替えるためのボタンスクリプトです。
  /// </summary>
  /// <remarks>
  /// 「宝石とモンスターの説明ページ」と「アイテムの説明ページ」を切り替えるときに、
  /// ページ本体と左右ボタンの見た目を一緒に更新します。
  /// </remarks>
  public class HowToPageButton : MonoBehaviour
  {

    // 1ページ目の説明を表示するキャンバスです。
    [SerializeField] GameObject gemAndMonsterDescCanvas;
    // 2ページ目の説明を表示するキャンバスです。
    [SerializeField] GameObject itemDescCanvas;
    // 次のページへ進む右ボタンです。
    [SerializeField] GameObject buttonRight;
    // 前のページへ戻る左ボタンです。
    [SerializeField] GameObject buttonLeft;

    /// <summary>
    /// 1ページ目から2ページ目へ切り替えます。
    /// </summary>
    public void GotoItemDescPage()
    {
      // 2ページ目では左ボタンが必要なので、表示して大きさを戻します。
      buttonLeft.SetActive(true); // 左ボタンをアクティブにする
      buttonLeft.transform.DOScale(1f, 0.5f); // 左ボタンの拡大

      // 2ページ目の説明を見えるようにします。
      itemDescCanvas.SetActive(true); // アイテムメニューの表示

      // 右ボタンは不要になるので、縮めてから非表示にします。
      buttonRight.transform.DOScale(0, 0.5f).OnComplete(() =>
      {
        buttonRight.SetActive(false); // 右ボタンの非アクティブ化
      }); // 右ボタンの縮小

      // 1ページ目の説明は切り替えと同時に隠します。
      gemAndMonsterDescCanvas.SetActive(false); // 宝石とモンスターの説明を非表示にする
    }

    /// <summary>
    /// 2ページ目から1ページ目へ戻します。
    /// </summary>
    public void GotoGemAndMonsterDescPage()
    {
      // 1ページ目では左ボタンは不要なので、縮めてから隠します。
      buttonLeft.transform.DOScale(0, 0.5f).OnComplete(() =>
      {
        buttonLeft.SetActive(false); // 左ボタンの非アクティブ化
      }); // 左ボタンの縮小

      // 2ページ目の説明を閉じます。
      itemDescCanvas.SetActive(false); // アイテムメニューの非アクティブ化

      // 1ページ目を再表示し、次へ進む右ボタンも戻します。
      gemAndMonsterDescCanvas.SetActive(true); // 宝石とモンスターの説明を表示する
      buttonRight.SetActive(true); // 右ボタンをアクティブにする
      buttonRight.transform.DOScale(1f, 0.5f); // 右ボタンの拡大
    }


  }
}
