using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattleSceneUI : UIScene
{
    [SerializeField] TextMeshProUGUI remainTimeTxt;
    [SerializeField] TextMeshProUGUI scoreTxt;
    [SerializeField] Image[] slider;

    float remainTime;
    WaitForSeconds wait1 = new (1f);
    public override void Init()
    {
        remainTime = 5 * 60; // 5 minutes in seconds
        slider[0].fillAmount = 0;
        slider[1].fillAmount = 0;
        slider[2].fillAmount = 0;
        Managers.Battle.RGB.OnRGBChanged += UpdateRGBGauge;
        StartCoroutine(UpdateTimeText());
    }

    private void UpdateRGBGauge(float r, float g, float b)
    {
        slider[0].fillAmount = Managers.Battle.RGB.R / 255f;
        slider[1].fillAmount = Managers.Battle.RGB.G / 255f;
        slider[2].fillAmount = Managers.Battle.RGB.B / 255f;
        Debug.Log(Managers.Battle.RGB.R + " " + Managers.Battle.RGB.G + " " + Managers.Battle.RGB.B);
    }

    private void Update()
    {
        if(Managers.Battle.isPlaying)
        {
            remainTime = Mathf.Max(remainTime - Time.deltaTime, 0f);
            remainTimeTxt.text = string.Format("{0:D2}:{1:D2}", (int)(remainTime / 60), (int)(remainTime % 60));
            if (remainTime == 0f)
                Managers.Battle.events[EventType.BattleEnd].ExecuteEvent();
        }
    }
    public void UpdateScoreTxt()
    {
        scoreTxt.text = Managers.Battle.Score.ExperienceScore.ToString();
    }
    IEnumerator UpdateTimeText()
    {
        while(Managers.Battle.isPlaying && remainTime >= 0)
        {
            remainTimeTxt.text = string.Format("{0:D2}:{1:D2}", (int)remainTime / 60, (int)remainTime % 60);
            yield return wait1;
        }
    }

    public void TestScoreAddBtn()
    {
        // instance kill enemy for test
        Transform ballParentTr = GameObject.Find("ActiveBallParent").transform;

        ColorBall testBall = ballParentTr.GetChild(1).GetComponent<ColorBall>();

        testBall.ApplyDamage(50);
    }
}