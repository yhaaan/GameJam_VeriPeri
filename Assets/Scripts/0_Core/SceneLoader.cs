using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 간단한 씬 로더 유틸리티. 로드할 씬 이름을 직접 지정하거나, 사전 정의된 씬 이름을 사용합니다.
/// </summary>
public class SceneLoader : Singleton<SceneLoader>
{
    [Header("Scene Names")]
    public string mainSceneName = "Main";
    public string fortuneSceneName = "Fortune"; // 중간 선택 씬
    public string gameSceneName = "GameScene";

    public void LoadMain() => Load(mainSceneName);
    public void LoadFortune() => Load(fortuneSceneName);
    public void LoadGame() => Load(gameSceneName);

    // Additive variants
    public void LoadMainAdditive(bool unloadPrev = true) => LoadAdditive(mainSceneName, unloadPrev);
    public void LoadFortuneAdditive(bool unloadPrev = true) => LoadAdditive(fortuneSceneName, unloadPrev);
    public void LoadGameAdditive(bool unloadPrev = true) => LoadAdditive(gameSceneName, unloadPrev);

    public void Load(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return;
        SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
    }

    public void Load(SceneType sceneType)
    {
        var sceneName = sceneType.ToString();

        if (string.IsNullOrEmpty(sceneName)) return;
        SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
    }

    /// <summary>
    /// 씬을 Additive로 로드하고, 로드 완료 후 활성 씬을 전환합니다.
    /// 필요 시 이전 활성 씬을 언로드합니다.
    /// </summary>
    public void LoadAdditive(string sceneName, bool unloadPrev = true)
    {
        if (string.IsNullOrEmpty(sceneName)) return;

        var prev = SceneManager.GetActiveScene();
        SceneManager.sceneLoaded += OnLoaded;
        SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);

        void OnLoaded(Scene s, LoadSceneMode mode)
        {
            if (s.name != sceneName) return;
            // 활성 씬 전환
            SceneManager.SetActiveScene(s);

            // 이전 씬 언로드 옵션
            if (unloadPrev && prev.IsValid())
            {
                // prev와 s가 같다면 언로드하지 않음
                if (prev != s)
                {
                    SceneManager.UnloadSceneAsync(prev);
                }
            }

            SceneManager.sceneLoaded -= OnLoaded;
        }
    }

    public void LoadAdditive(SceneType sceneType, bool unloadPrev = true)
    {
        var sceneName = sceneType.ToString();
        Debug.Log($"Loading additive scene: {sceneName} (unloadPrev: {unloadPrev})");
        if (string.IsNullOrEmpty(sceneName)) return;

        LoadAdditive(sceneName, unloadPrev);
    }
}
