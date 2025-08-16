using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 하나의 운세 카드를 표시하는 UI 뷰.
/// </summary>
public class FortuneCardView : MonoBehaviour
{
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descText;
    public Button selectButton;

    private FortuneData _data;
    private System.Action<FortuneData> _onSelected;

    public void Bind(FortuneData data, System.Action<FortuneData> onSelected)
    {
        _data = data;
        _onSelected = onSelected;
        if (titleText) titleText.text = data != null ? data.title : "";
        if (descText) descText.text = data != null ? data.description : "";
        if (selectButton)
        {
            selectButton.onClick.RemoveAllListeners();
            selectButton.onClick.AddListener(() => _onSelected?.Invoke(_data));
        }
    }
}
