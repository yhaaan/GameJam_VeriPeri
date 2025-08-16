using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class UIPopupEndOfBattle : UIPopup
{
    [SerializeField] TextMeshProUGUI titleTxt;
    [SerializeField] Image ballIcon;
    [SerializeField] TextMeshProUGUI resultTxt;
    public override void Init()
    {
        int score = Managers.Battle.Score.ExperienceScore +
            Managers.Battle.eval.EvaluateNow();
        int[] ps = { 10, 30, 60, 80, 100 };

        titleTxt.text = $"플레이 총 점수: {score}";
        if(score > 1000)
        {
            resultTxt.text =
                $"등급: {Enum.GetName(typeof(MemoryGrade), Managers.Battle.eval.grade)}\n"+
                $"R: {(int)(Managers.Battle.RGB.R * 255)}, G: {(int)(Managers.Battle.RGB.G)}, B: {(int)(Managers.Battle.RGB.B)}\n" +
                $"추억의 구슬 업그레이드 확률: {ps[(int)Managers.Battle.eval.grade]}\n" +
                "결과는 추억보관소에서 확인하세요";
        }
        else
        {
            resultTxt.text = "기억구슬 만들기 실패";
            gameObject.FindChild<Image>("BallBG").gameObject.SetActive(false);
        }
    }
    public void GoToMainBtn()
    {
        SceneManager.LoadScene("MainScene");
    }
}