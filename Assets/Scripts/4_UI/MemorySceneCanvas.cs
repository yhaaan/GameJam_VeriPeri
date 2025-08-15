using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MemorySceneCanvas : MonoBehaviour
{
    public Button backButton;
    // Start is called before the first frame update
    void Start()
    {
        if (backButton)
        {
            backButton.onClick.RemoveAllListeners();
            backButton.onClick.AddListener(OnBackButtonClicked);
        }
    }

    private void OnBackButtonClicked()
    {
        SceneLoader.Instance.LoadAdditive(SceneType.MainScene);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
