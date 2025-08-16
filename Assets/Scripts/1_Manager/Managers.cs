using System.Data;
using System.Resources;
using UnityEditor.Build.Content;
using UnityEngine;

public class Managers : MonoBehaviour
{
    static Managers instance = null;
    static Managers Instance => Init();

    DataManager data = new ();
    SoundManager sound = new ();
    UIManager ui = new ();
    PoolManager pool = new ();
    TableManager table = new();
    ResourceManager resource = new();
    BattleManager battle = new();
    EffectManager effect = new();
    //GameManager game = new();
    public static DataManager Data => Instance?.data;
    public static SoundManager Sound => Instance?.sound;
    public static UIManager UI => Instance?.ui;
    public static PoolManager Pool => Instance?.pool;
    public static TableManager Table => Instance?.table;
    public static ResourceManager Resource => Instance?.resource;
    public static BattleManager Battle => Instance?.battle;
    public static EffectManager Effect => Instance?.effect;
    //public static GameManager Game => Instance?.game;

    static Managers Init()
    {
        if (instance != null) return instance;

        GameObject go = new GameObject("@Managers");
        instance = go.AddComponent<Managers>();
        DontDestroyOnLoad(go);

        // Initialization of each manager
        Sound.Init();
        Table.Init();
        Effect.Init();

        return instance;
    }
}
