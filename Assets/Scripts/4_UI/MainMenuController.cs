using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 메인 씬의 시작 버튼을 눌렀을 때 운세 선택 씬으로 이동하는 컨트롤러.
/// </summary>
public class MainMenuController : MonoBehaviour
{
    public Button startButton;
    public Button memorySceneButton;
    public SceneLoader sceneLoader;

    private void Awake()
    {
        if (startButton)
        {
            startButton.onClick.RemoveAllListeners();
            startButton.onClick.AddListener(() =>
            {
                SceneLoader.Instance.LoadAdditive(SceneType.FortuneScene, unloadPrev: true);
            });
        }

        if (memorySceneButton)
        {
            memorySceneButton.onClick.RemoveAllListeners();
            memorySceneButton.onClick.AddListener(() =>
            {
                SceneLoader.Instance.LoadAdditive(SceneType.MemoryScene, unloadPrev: true);
            });
        }
    }
}
