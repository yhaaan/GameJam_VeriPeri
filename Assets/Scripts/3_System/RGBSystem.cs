using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// RGB 진행도 시스템.
/// - 구슬을 주울 때 색상 타입별로 해당 채널(R/G/B)을 255를 향해 일정 비율(fillRatio)로 증가시킵니다.
/// - 목표: (1) 255,255,255 달성(화이트) (2) 255,0,0 또는 0,255,0 또는 0,0,255 달성(완벽한 단색)
/// </summary>
public partial class RGBSystem : MonoBehaviour
{
    [Header("RGB Settings")]
    [Range(0.001f, 1f)] public float fillRatio = 1f / 100f; // 예: 1/100 (남은 거리의 1%)
    [Tooltip("R/G/B 채널 획득 배수(운세 적용용). 1이 기본, 3이면 3배 더 채워짐.")]
    public float redGainMul = 1f;
    public float greenGainMul = 1f;
    public float blueGainMul = 1f;

    public float R { get; private set; } // 0f ~ 255f
    public float G { get; private set; }
    public float B { get; private set; }

    /// <summary>
    /// RGB 값이 변경될 때 호출됩니다. (r,g,b)
    /// </summary>
    public event Action<float, float, float> OnRGBChanged; // r,g,b
    /// <summary>
    /// 255,255,255에 도달했을 때 호출됩니다.
    /// </summary>
    public event Action OnReachedWhite; // 255,255,255
    /// <summary>
    /// 완벽한 단색(예: Red=255,0,0)에 도달했을 때 호출됩니다.
    /// </summary>
    public event Action<ColorType> OnReachedPerfectColor; // e.g., Red (255,0,0)

    private bool _whiteReached;
    private bool _perfectReached;
    private readonly Stack<Vector3> _history = new Stack<Vector3>(); // RGB 기록 스택(직전 기록 되돌리기)

    void Start()
    {
        redGainMul = FortuneEffectApplier.Instance.RedGainMultiplier;
        greenGainMul = FortuneEffectApplier.Instance.GreenGainMultiplier;
        blueGainMul = FortuneEffectApplier.Instance.BlueGainMultiplier;
    }

    /// <summary>
    /// 특정 색 타입과 강도(0~255)를 입력받아 해당 채널을 255를 향해 증가시킵니다.
    /// 강도가 높을수록 더 많이 증가합니다.
    /// </summary>
//    public void AddColor(ColorType type, int intensity)
//    {
//        // intensity is 0..255; add a fraction of the remaining distance to 255
//        float intensityFactor = Mathf.Clamp01(intensity / 255f);
//        switch (type)
//        {
//            case ColorType.Red:
//                PushHistory();
//                R = AddTowards255(R, intensityFactor, redGainMul);
//                break;
//            case ColorType.Green:
//                PushHistory();
//                G = AddTowards255(G, intensityFactor, greenGainMul);
//                break;
//            case ColorType.Blue:
//                PushHistory();
//                B = AddTowards255(B, intensityFactor, blueGainMul);
//                break;
//            case ColorType.Black:
//                // 블랙 오브: 직전 RGB 기록 하나를 되돌립니다(스택 pop). 점수는 유지.
//                if (_history.Count > 0)
//                {
//                    var prev = _history.Pop();
//                    SetRGB(prev.x, prev.y, prev.z);
//                    EvaluateGoals();
//                }
//                return; // 되돌린 뒤 종료
//            case ColorType.Mix:
//                // 혼합 타입: R/G/B 모두 증가(필요 시 조정). 기록은 한 번만 push.
//                PushHistory();
//                R = AddTowards255(R, intensityFactor, redGainMul);
//                G = AddTowards255(G, intensityFactor, greenGainMul);
//                B = AddTowards255(B, intensityFactor, blueGainMul);
//                break;
//        }
//
//        OnRGBChanged?.Invoke(R, G, B);
//        EvaluateGoals();
//    }

    /// <summary>
    /// 오브의 실제 RGB 값을 받아 각 채널을 독립적으로 255를 향해 증가시킵니다.
    /// - (0,0,0)인 경우: 블랙 오브로 간주하여 직전 기록을 되돌립니다.
    /// - 그 외: 한 번 히스토리 푸시 후, r/g/b 각각의 강도(0~255)에 비례하여 해당 채널을 증가.
    /// </summary>

    public void AddColorRGB(int r, int g, int b)
    {
        r = Mathf.Clamp(r, 0, 255);
        g = Mathf.Clamp(g, 0, 255);
        b = Mathf.Clamp(b, 0, 255);

        if (r == 0 && g == 0 && b == 0)
        {
            // Black: undo last
            if (_history.Count > 0)
            {
                var prev = _history.Pop();
//                SetRGB(prev.x, prev.y, prev.z);
                EvaluateGoals();
            }
            return;
        }

    PushHistory();
//    if (r > 0) R = AddTowards255(R, r / 255f, redGainMul);
//    if (g > 0) G = AddTowards255(G, g / 255f, greenGainMul);
//    if (b > 0) B = AddTowards255(B, b / 255f, blueGainMul);
//
//        OnRGBChanged?.Invoke(R, G, B);
        EvaluateGoals();
    }
    public void AddColor(Color c, int size)
    {
        float factor = 0;
        switch(size)
        {
            case 1: factor = .4f/50; break;
            case 2: factor = .8f/50; break;
            case 3: factor =  1f/50; break;
            case 4: factor =  2f/50; break;
            case 5: factor =  5f/50; break;
        }
        float dR = c.r * 255 * factor * redGainMul;
        float dG = c.g * 255 * factor * greenGainMul;
        float dB = c.b * 255 * factor * blueGainMul;
        PushHistory();
        R = Mathf.Clamp(R+ dR,0,255);
        G = Mathf.Clamp(G+ dG,0,255);
        B = Mathf.Clamp(B+ dB,0,255);
        OnRGBChanged?.Invoke(dR, dG, dB);
        EvaluateGoals();
    }
    /// <summary>
    /// RGB를 직접 설정합니다. (0~255로 클램프)
    /// </summary>
    public void SetRGB(int r, int g, int b)
    {
        R = Mathf.Clamp(r, 0, 255);
        G = Mathf.Clamp(g, 0, 255);
        B = Mathf.Clamp(b, 0, 255);
        OnRGBChanged?.Invoke(R, G, B);
    }

    /// <summary>
    /// 현재 RGB 값을 히스토리에 저장(되돌리기용).
    /// </summary>
    private void PushHistory()
    {
        _history.Push(new Vector3(R, G, B));
    }

    /// <summary>
    /// 현재 값 기준으로 목표 달성 상태를 재평가하고 이벤트를 필요한 경우만 발행합니다.
    /// </summary>
    private void EvaluateGoals()
    {
        bool wasWhite = _whiteReached;
        bool wasPerfect = _perfectReached;

        _whiteReached = (R >= 255 && G >= 255 && B >= 255);
        _perfectReached = false;
        ColorType perfectType = ColorType.Red;
        if (R >= 255 && G == 0 && B == 0) { _perfectReached = true; perfectType = ColorType.Red; }
        else if (G >= 255 && R == 0 && B == 0) { _perfectReached = true; perfectType = ColorType.Green; }
        else if (B >= 255 && R == 0 && G == 0) { _perfectReached = true; perfectType = ColorType.Blue; }

        if (_whiteReached && !wasWhite)
            OnReachedWhite?.Invoke();
        if (_perfectReached && !wasPerfect)
            OnReachedPerfectColor?.Invoke(perfectType);
    }
}

/// <summary>
/// 색상 타입을 정의합니다.
/// R: 빨강, G: 초록, B: 파랑, Black: 검정, Mix: 혼합
/// </summary>
public enum ColorType
{
    Red,
    Green,
    Blue,
    Black,
    Mix
}
//
//// 내부 헬퍼
//public partial class RGBSystem : MonoBehaviour
//{
//    /// <summary>
//    /// 현재 값에서 255까지 남은 거리의 일부(필 비율 × 강도 계수)를 더합니다.
//    /// 최소 1씩 증가하여 정체를 방지합니다.
//    /// </summary>
//    private int AddTowards255(float current, float intensityFactor, float gainMul)
//    {
//        int remaining = 255 - current;
//        if (remaining <= 0)
//            return 255;
//
//        float factor = fillRatio * gainMul * Mathf.Clamp01(intensityFactor);
//        int delta = Mathf.Max(1, Mathf.RoundToInt(remaining * factor));
//        return Mathf.Min(255, current + delta);
//    }
//}
