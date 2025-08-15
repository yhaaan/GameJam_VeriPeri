using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattleSceneUI : UIScene
{
    [SerializeField] TextMeshProUGUI remainTimeTxt;
    [SerializeField] TextMeshProUGUI scoreTxt;
    [SerializeField] Image[] slider;

    int remainTime;
    WaitForSeconds wait1 = new (1f);
    public override void Init()
    {
        remainTime = 5 * 60; // 5 minutes in seconds
        StartCoroutine(UpdateTimeText());
    }

    public void UpdateScoreTxt()
    {
        scoreTxt.text = Managers.Battle.ExpScore.ToString();
    }
    IEnumerator UpdateTimeText()
    {
        while(Managers.Battle.isPlaying && remainTime >= 0)
        {
            remainTimeTxt.text = string.Format("{0:D2}:{1:D2}", remainTime / 60, remainTime % 60);
            yield return wait1;
        }
    }
}