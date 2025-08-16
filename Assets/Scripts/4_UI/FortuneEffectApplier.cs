using UnityEngine;

/// <summary>
/// 선택된 운세를 게임 시작 시 시스템에 적용하고, 적용된 수치를 싱글톤으로 제공.
/// </summary>
public class FortuneEffectApplier : Singleton<FortuneEffectApplier>
{
    // 다른 클래스에서 조회할 수 있는 적용값들
    public float RandomBoxCountMultiplier { get; private set; } = 1f;
    public float RedGainMultiplier { get; private set; } = 1f;
    public float GreenGainMultiplier { get; private set; } = 1f;
    public float BlueGainMultiplier { get; private set; } = 1f;
    public float BlackScoreMultiplier { get; private set; } = 1f;
    public int PlayerAllBaseStatsPlusValue { get; private set; } = 0;
    public int InitialUSBCount { get; private set; } = 1;
    public int MaxBallPlus { get; private set; } = 0;
    public bool OneTimeRGBResetUnlocked { get; private set; } = false;

    protected override void OnAwake()
    {
        // 기본값 보장
        ResetValues();
    }

    private void Start()
    {
        // 선택된 운세를 읽어 적용 및 저장
        ApplyFromContext();
    }

    private void ResetValues()
    {
        RandomBoxCountMultiplier = 1f;
        RedGainMultiplier = 1f;
        GreenGainMultiplier = 1f;
        BlueGainMultiplier = 1f;
        BlackScoreMultiplier = 1f;
        PlayerAllBaseStatsPlusValue = 0;
        InitialUSBCount = 0;
        MaxBallPlus = 0;
        OneTimeRGBResetUnlocked = false;
    }

    private void ApplyFromContext()
    {
        var ctx = GameContext.HasInstance ? GameContext.Instance : null;
        var data = ctx != null ? ctx.selectedFortune : null;
        if (data == null) return;

        float scale = data.scale;

        switch (data.type)
        {
            case FortuneDataType.RandomBoxCountMultiplier:
                RandomBoxCountMultiplier = Mathf.Max(0f, scale);
                break;
            case FortuneDataType.RGBRedGainMultiplier:
                RedGainMultiplier = Mathf.Max(0f, scale);
                foreach (var rgb in FindObjectsOfType<RGBSystem>()) rgb.redGainMul = RedGainMultiplier;
                break;
            case FortuneDataType.RGBGreenGainMultiplier:
                GreenGainMultiplier = Mathf.Max(0f, scale);
                foreach (var rgb in FindObjectsOfType<RGBSystem>()) rgb.greenGainMul = GreenGainMultiplier;
                break;
            case FortuneDataType.RGBBlueGainMultiplier:
                BlueGainMultiplier = Mathf.Max(0f, scale);
                foreach (var rgb in FindObjectsOfType<RGBSystem>()) rgb.blueGainMul = BlueGainMultiplier;
                break;
            case FortuneDataType.BlackScoreMultiplier:
                BlackScoreMultiplier = Mathf.Max(0f, scale);
                foreach (var score in FindObjectsOfType<ScoreSystem>()) score.blackScoreMul = BlackScoreMultiplier;
                break;
            case FortuneDataType.PlayerAllBaseStatsPlus:
                PlayerAllBaseStatsPlusValue = Mathf.RoundToInt(scale);
                foreach (var stats in FindObjectsOfType<PlayerStats>()) stats.ApplyAllBasePlus(PlayerAllBaseStatsPlusValue);
                break;
            case FortuneDataType.InitialUSBCount:
                InitialUSBCount = Mathf.RoundToInt(scale);
                USBInventory.Ensure().SetInitial(InitialUSBCount);
                break;
            case FortuneDataType.MaxOrbsPlus:
                MaxBallPlus = Mathf.RoundToInt(scale);
                break;
            case FortuneDataType.RGBAllGainMultiplier:
                RedGainMultiplier = Mathf.Max(0f, scale);
                GreenGainMultiplier = Mathf.Max(0f, scale);
                BlueGainMultiplier = Mathf.Max(0f, scale);
                foreach (var rgb in FindObjectsOfType<RGBSystem>())
                {
                    rgb.redGainMul = RedGainMultiplier;
                    rgb.greenGainMul = GreenGainMultiplier;
                    rgb.blueGainMul = BlueGainMultiplier;
                }
                break;
            case FortuneDataType.OneTimeRGBResetUnlock:
                OneTimeRGBResetUnlocked = true;
                OneTimeRGBReset.Enable();
                break;
        }
    }
}

/// <summary>
/// 간단한 플레이어 스탯(예시).
/// </summary>
public class PlayerStats : MonoBehaviour
{
    public int power;
    public int defense;
    public int speed;

    public void ApplyAllBasePlus(int add)
    {
        power += add;
        defense += add;
        speed += add;
    }
}

/// <summary>
/// 간단한 USB 인벤토리. 선택된 운세로 초기 개수를 세팅.
/// </summary>
public class USBInventory : MonoBehaviour
{
    public int count;

    private static USBInventory _inst;
    public static USBInventory Ensure()
    {
        if (_inst) return _inst;
        _inst = FindObjectOfType<USBInventory>();
        if (!_inst)
        {
            var go = new GameObject("USBInventory");
            _inst = go.AddComponent<USBInventory>();
            DontDestroyOnLoad(go);
        }
        return _inst;
    }

    public void SetInitial(int initial)
    {
        count = Mathf.Max(0, initial);
    }
}

/// <summary>
/// 게임 중 1회 RGB 초기화를 허용하는 헬퍼. 키 입력 등으로 호출할 수 있음.
/// </summary>
public static class OneTimeRGBReset
{
    private static bool _enabled;
    private static bool _used;

    public static void Enable()
    {
        _enabled = true;
        _used = false;
    }

    public static bool TryReset()
    {
        if (!_enabled || _used) return false;
        var rgb = Object.FindObjectOfType<RGBSystem>();
        if (!rgb) return false;
        // 점수는 유지, RGB만 초기화
        rgb.SetRGB(0, 0, 0);
        _used = true;
        return true;
    }
}
