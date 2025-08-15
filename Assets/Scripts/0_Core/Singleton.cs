using UnityEngine;

public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T _instance;
    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<T>();
                if (_instance == null)
                {
                    Debug.LogWarning($"[Singleton] {typeof(T).Name} 인스턴스를 찾을 수 없습니다.");
                }
            }
            return _instance;
        }
    }

    public static bool HasInstance => _instance != null;

    [Header("Singleton Options")]
    [SerializeField] private bool dontDestroyOnLoad = true;

    protected virtual void Awake()
    {
        if (_instance != null && _instance != this)
        {
            // 중복 제거
            Debug.LogWarning($"[Singleton] {typeof(T).Name} 중복 인스턴스가 발견되어 제거합니다.");
            Destroy(gameObject);
            return;
        }
        _instance = this as T;
        if (dontDestroyOnLoad)
            DontDestroyOnLoad(gameObject);
        OnAwake();
    }

    /// <summary>
    /// 파생 클래스에서 Awake 시 추가 초기화를 위해 사용하세요. base.Awake() 이후 호출됩니다.
    /// </summary>
    protected virtual void OnAwake() {}
}