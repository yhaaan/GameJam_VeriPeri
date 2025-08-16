using System;
using TMPro;
using UnityEngine;

public class UISlotRandomBox : UISlot
{
    [SerializeField] TextMeshProUGUI titleTxt;
    [SerializeField] TextMeshProUGUI descTxt1;
    [SerializeField] TextMeshProUGUI descTxt2;

    public TableRandomBox table;
    GameObject boxPref;
    public override void Init()
    {
        boxPref = Resources.Load<GameObject>("Prefabs/Battle/RandomBox");
        if(table == null)
        {
            Debug.LogWarning("There's no table data on UISlotRandomBox");
            return;
        }
        titleTxt.text = string.Format("{0}", Enum.GetName(typeof(RandomBoxTarget),table.target));
        descTxt1.text = table.description;
        descTxt2.text = table.effectString;
//        string description = table.effectPlayer == RandomBoxEffectPlayer.None ?
//            Enum.GetName(typeof(RandomBoxEffectColorBall), table.effectBall) :
//            Enum.GetName(typeof(RandomBoxEffectPlayer), table.effectPlayer);
//        descTxt.text = description;
        Debug.Log("Init");
    }

    public void OnBtnClick()
    {
        if (table.target == RandomBoxTarget.Player)
            Managers.Battle.battlePlayerData.GiveBuff(table.effectPlayer);
        else if (table.target == RandomBoxTarget.ColorBall)
            Managers.Battle.battleBallSpawner.UseRandomItemOnBallSpawner(table.effectBall);
        else
            return;

        Managers.Sound.PlaySFX(nameof(SFX.SelectCard));
        Managers.Pool.Push(Managers.UI.FindPopup<UIPopupSelectRandomBox>().box.gameObject);
        Managers.UI.ClosePopupUI<UIPopupSelectRandomBox>();

    }
}