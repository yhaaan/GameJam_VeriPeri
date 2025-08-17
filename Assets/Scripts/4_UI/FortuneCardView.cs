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
        if (data != null)
        {
            // 제목은 전체 색상 적용
            var hex = string.IsNullOrEmpty(data.colorHex) ? "#FFFFFF" : data.colorHex;
            if (titleText) titleText.text = $"<color={hex}>{data.title}</color>";

            // 설명은 앞부분(첫 마침표까지)은 기본색, 그 이후(뒤쪽 부분)만 색상 적용
            if (descText)
            {
                string desc = data.description ?? string.Empty;
                int dot = desc.IndexOf('。') >= 0 ? desc.IndexOf('。') : desc.IndexOf('.');
                if (dot >= 0 && dot + 1 < desc.Length)
                {
                    string head = desc.Substring(0, dot + 1);
                    string tail = desc.Substring(dot + 1).TrimStart();
                    descText.text = head + "\n" + $"<color={hex}>{tail}</color>";
                }
                else
                {
                    // 분리 불가 시 전체 색상 적용으로 폴백
                    descText.text = $"<color={hex}>{desc}</color>";
                }
            }
        }
        else
        {
            if (titleText) titleText.text = string.Empty;
            if (descText) descText.text = string.Empty;
        }
        if (selectButton)
        {
            selectButton.onClick.RemoveAllListeners();
            selectButton.onClick.AddListener(() => _onSelected?.Invoke(_data));
            selectButton.onClick.AddListener(() => FortuneEffectApplier.Instance.ApplyFromContext());
            selectButton.onClick.AddListener(() => Managers.Sound.PlaySFX(nameof(SFX.SelectCard)));
        }
    }
}
