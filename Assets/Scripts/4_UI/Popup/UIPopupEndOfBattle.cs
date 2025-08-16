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

        titleTxt.text = $"�÷��� �� ����: {score}";
        if(score > 1000)
        {
            resultTxt.text =
                $"���: {Enum.GetName(typeof(GradeSystem.MemoryGrade), Managers.Battle.eval.grade)}\n"+
                $"R: {(int)(Managers.Battle.RGB.R * 255)}, G: {(int)(Managers.Battle.RGB.G)}, B: {(int)(Managers.Battle.RGB.B)}\n" +
                $"�߾��� ���� ���׷��̵� Ȯ��: {ps[(int)Managers.Battle.eval.grade]}\n" +
                "����� �߾ﺸ���ҿ��� Ȯ���ϼ���";
        }
        else
        {
            resultTxt.text = "��ﱸ�� ����� ����";
            gameObject.FindChild<Image>("BallBG").gameObject.SetActive(false);
        }
    }
    public void GoToMainBtn()
    {
        SceneManager.LoadScene("MainScene");
    }
}