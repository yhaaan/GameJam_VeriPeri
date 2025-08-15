using System;
using TMPro;
using UnityEngine;

public class UISlotRandomBox : UISlot
{
    [SerializeField] TextMeshProUGUI titleTxt;
    [SerializeField] TextMeshProUGUI descTxt;

    public TableRandomBox table;
    public override void Init()
    {
        if(table == null)
        {
            Debug.LogWarning("There's no table data on UISlotRandomBox");
            return;
        }
        titleTxt.text = string.Format("적용 대상: {0}", Enum.GetName(typeof(RandomBoxTarget),table.target));
        descTxt.text = table.description;
//        string description = table.effectPlayer == RandomBoxEffectPlayer.None ?
//            Enum.GetName(typeof(RandomBoxEffectColorBall), table.effectBall) :
//            Enum.GetName(typeof(RandomBoxEffectPlayer), table.effectPlayer);
//        descTxt.text = description;
        Debug.Log("Init");
    }

    public void OnBtnClick()
    {
        Debug.Log("ButtonClicked");
    }
}