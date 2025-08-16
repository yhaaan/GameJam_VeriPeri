using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class UIPopupEndOfBattle : UIPopup
{
    [SerializeField] TextMeshProUGUI titleTxt;
    [SerializeField] Image ballIcon;
    [SerializeField] TextMeshProUGUI clearResultTxt;
    [SerializeField] TextMeshProUGUI failResultTxt;
    [SerializeField] GameObject ClearPanel;
    [SerializeField] GameObject FailPanel;
    public override void Init()
    {
        Time.timeScale = 0f;
        int score = Managers.Battle.Score.ExperienceScore +
            Managers.Battle.eval.EvaluateNow();
        int[] ps = { 10, 30, 60, 80, 100 };

        titleTxt.text = $"현재 점수: {score}";
        if(score > 1000)
        {
            ClearPanel.SetActive(true);
            FailPanel.SetActive(false);
            clearResultTxt.text =
                $"등급: {Enum.GetName(typeof(MemoryGrade), Managers.Battle.eval.grade)}\n"+
                $"R: {(int)(Managers.Battle.RGB.R)}, G: {(int)(Managers.Battle.RGB.G)}, B: {(int)(Managers.Battle.RGB.B)}\n" +
                $"추억 구슬 업그레이드 확률: {ps[(int)Managers.Battle.eval.grade]}\n" +
                "결과는 추억보관소에서 확인하세요";
            ballIcon.color = new Color(Managers.Battle.RGB.R / 255f,
                Managers.Battle.RGB.G / 255f,
                Managers.Battle.RGB.B / 255f);
        }
        else
        {
            ClearPanel.SetActive(false);
            FailPanel.SetActive(true);
            failResultTxt.text = "기억구슬 만들기 실패";
        }
    }
    public void GoToMainBtn()
    {
        Time.timeScale = 1f;
        Managers.Sound.PlayBGM("BGM", true);
        SceneManager.LoadScene("MainScene");
    }
}