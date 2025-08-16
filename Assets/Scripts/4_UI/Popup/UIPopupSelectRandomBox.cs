using UnityEngine;
public class UIPopupSelectRandomBox : UIPopup
{
    public RandomBox box;
    UISlotRandomBox[] uiSlots = { null, null, null };
    public override void Init()
    {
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
        TableRandomBox[] tableData = Managers.Table.GetTableRandomBox(3);
        for (int i = 0; i < uiSlots.Length; i++)
        {
            uiSlots[i].table = tableData[i];
            uiSlots[i].Init();
        }
    }
}
