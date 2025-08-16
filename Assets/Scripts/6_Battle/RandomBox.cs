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
            Time.timeScale = 0f;
            Managers.UI.ShowPopupUI<UIPopupSelectRandomBox>().Init();
        }
    }
}
