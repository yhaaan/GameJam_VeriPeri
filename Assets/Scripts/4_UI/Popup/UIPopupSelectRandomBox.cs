using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class UIPopupSelectRandomBox : UIPopup
{
    public RandomBox box;
    UISlotRandomBox[] uiSlots = { null, null, null };
    int rerollCount = 2;
    public override void Init()
    {
        rerollCount = 2;
        gameObject.FindChild<TextMeshProUGUI>("BtnTxt").text = $"새로고침 {rerollCount}/2";
        TableRandomBox[] tableData = Managers.Table.GetTableRandomBox(3);
        Transform cardParent = gameObject.FindChild<Transform>("CardParent");
        for(int i=-1; i<=1; i++)
        {
            UISlotRandomBox ui = Managers.UI.ShowSlotUI<UISlotRandomBox>(cardParent);
            ui.table = tableData[i + 1];
            uiSlots[i+1] = ui;
            ui.Init();
        }
    }

    private void OnDisable()
    {
        if(Time.timeScale == 0f)
            Time.timeScale = 1f;
    }
    public void Reroll()
    {
        if (rerollCount <= 0) return;
        rerollCount--;
        gameObject.FindChild<TextMeshProUGUI>("BtnTxt").text = $"새로고침 {rerollCount}/2";
        if (rerollCount == 0) gameObject.FindChild<Button>("RerollBtn").interactable = false;
        TableRandomBox[] tableData = Managers.Table.GetTableRandomBox(3);
        for (int i = 0; i < uiSlots.Length; i++)
        {
            uiSlots[i].table = tableData[i];
            uiSlots[i].Init();
        }
    }
}
