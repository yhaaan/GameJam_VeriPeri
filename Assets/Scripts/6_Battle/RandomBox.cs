using UnityEngine;

public class RandomBox : MonoBehaviour
{
    public void Init()
    {
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            if (Managers.UI.FindPopup<UIPopupSelectRandomBox>() != null) return;
            Time.timeScale = 0f;
            UIPopupSelectRandomBox boxUI = Managers.UI.ShowPopupUI<UIPopupSelectRandomBox>();
            boxUI.box = this;
            boxUI.Init();

        }
    }
}
