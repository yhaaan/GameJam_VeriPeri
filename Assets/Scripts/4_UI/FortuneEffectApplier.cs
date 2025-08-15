using UnityEngine;

/// <summary>
/// 선택된 운세를 게임 시작 시 시스템에 적용합니다.
/// </summary>
public class FortuneEffectApplier : MonoBehaviour
{
    private void Start()
    {
        var ctx = GameContext.HasInstance ? GameContext.Instance : null;
        var data = ctx != null ? ctx.selectedFortune : null;
        if (data == null) return;

        float scale = data.scale;

        switch (data.type)
        {
            case FortuneDataType.RandomBoxCountMultiplier:
                foreach (var spawner in FindObjectsOfType<BallSpawner>())
                {
                    // TODO: 2배로 증가
                    // StartCoroutine(spawner.SpawnBalls());
                }
                break;
            case FortuneDataType.RGBRedGainMultiplier:
                foreach (var rgb in FindObjectsOfType<RGBSystem>()) rgb.redGainMul = Mathf.Max(0f, scale);
                break;
            case FortuneDataType.RGBGreenGainMultiplier:
                foreach (var rgb in FindObjectsOfType<RGBSystem>()) rgb.greenGainMul = Mathf.Max(0f, scale);
                break;
            case FortuneDataType.RGBBlueGainMultiplier:
                foreach (var rgb in FindObjectsOfType<RGBSystem>()) rgb.blueGainMul = Mathf.Max(0f, scale);
                break;
            case FortuneDataType.BlackScoreMultiplier:
                foreach (var score in FindObjectsOfType<ScoreSystem>()) score.blackScoreMul = Mathf.Max(0f, scale);
                break;
            case FortuneDataType.PlayerAllBaseStatsPlus:
                int plus = Mathf.RoundToInt(scale);
                foreach (var stats in FindObjectsOfType<PlayerStats>()) stats.ApplyAllBasePlus(plus);
                break;
            case FortuneDataType.InitialUSBCount:
                USBInventory.Ensure().SetInitial(Mathf.RoundToInt(scale));
                break;
            case FortuneDataType.MaxOrbsPlus:
                int add = Mathf.RoundToInt(scale);
                // foreach (var spawner in FindObjectsOfType<BallSpawner>()) spawner.maxOrbs += add;
                break;
            case FortuneDataType.RGBAllGainMultiplier:
                foreach (var rgb in FindObjectsOfType<RGBSystem>())
                {
                    rgb.redGainMul = Mathf.Max(0f, scale);
                    rgb.greenGainMul = Mathf.Max(0f, scale);
                    rgb.blueGainMul = Mathf.Max(0f, scale);
                }
                break;
            case FortuneDataType.OneTimeRGBResetUnlock:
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
