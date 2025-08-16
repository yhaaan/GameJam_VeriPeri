using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 오늘의 운세 데이터베이스. 10개 내외의 FortuneData를 참조합니다.
/// </summary>
public class FortuneDatabase
{
    public List<FortuneData> items = new List<FortuneData>();

    public FortuneDatabase()
    {
        items = BuildDefaultCatalog();
    }

    public static List<FortuneData> BuildDefaultCatalog()
    {
        return new List<FortuneData>
        {
            // Lucky Patch v2.0 — 시스템 RNG 부스터 적용. 랜덤 박스 드롭률 200% 증가.
            new FortuneData { title = "Lucky Patch v2.0", description = "시스템 RNG 부스터 적용. 랜덤 박스 드롭률 200% 증가.", type = FortuneDataType.RandomBoxCountMultiplier, scale = 2f, colorHex = "#FFDF7D" },
            // Red Protocol — R(Value) 채굴 알고리즘 가속. 획득 R값 ×3.
            new FortuneData { title = "Red Protocol", description = "R(Value) 채굴 알고리즘 가속. 획득 R값 ×3.", type = FortuneDataType.RGBRedGainMultiplier, scale = 3f, colorHex = "#FF5D5D" },
            // Green Kernel — G(Value) 메모리 증폭. 획득 G값 ×3.
            new FortuneData { title = "Green Kernel", description = "G(Value) 메모리 증폭. 획득 G값 ×3.", type = FortuneDataType.RGBGreenGainMultiplier, scale = 3f, colorHex = "#65D75A" },
            // Blue Screen Wednesday — B(Value) 렌더링 최적화. 획득 B값 ×3.
            new FortuneData { title = "Blue Screen Wednesday", description = "B(Value) 렌더링 최적화. 획득 B값 ×3.", type = FortuneDataType.RGBBlueGainMultiplier, scale = 3f, colorHex = "#6DB9FF" },
            // Black Encryption — 암호화 구슬(Black Sphere) 처리 속도 향상. 검은 구슬 점수 ×2.
            new FortuneData { title = "Black Encryption", description = "암호화 구슬(Black Sphere) 처리 속도 향상. 검은 구슬 점수 ×2.", type = FortuneDataType.BlackScoreMultiplier, scale = 2f, colorHex = "#000000" },
            // Hardening Patch — 보안 업데이트 완료. 플레이어 기본 스탯 전부 +1.
            new FortuneData { title = "Hardening Patch", description = "보안 업데이트 완료. 플레이어 기본 스탯 전부 +1.", type = FortuneDataType.PlayerAllBaseStatsPlus, scale = 1f, colorHex = "#FF9B65" },
            // USB Bootloader — 부팅 시 외부 장치 인식 완료. 시작 USB 개수 = 3.
            new FortuneData { title = "USB Bootloader", description = "부팅 시 외부 장치 인식 완료. 시작 USB 개수 = 3.", type = FortuneDataType.InitialUSBCount, scale = 3f, colorHex = "#E565FF" },
            // Thread.Spawn(Marble, +100) — 멀티스레드 실행. 최대 구슬 생성량 +100.
            new FortuneData { title = "Thread.Spawn(Marble, +100)", description = "멀티스레드 실행. 최대 구슬 생성량 +100.", type = FortuneDataType.MaxOrbsPlus, scale = 100f, colorHex = "#FF6DC7" },
            // Double Command — RGB 데이터 전송 최적화. 획득 R,G,B 값 ×2.
            new FortuneData { title = "Double Command", description = "RGB 데이터 전송 최적화. 획득 R,G,B 값 ×2.", type = FortuneDataType.RGBAllGainMultiplier, scale = 2f, colorHex = "#7B46FF" },
            // // System Restore Point — 긴급 복구 모듈 활성화. 게임 중 1회 RGB 값 초기화 가능 (점수 유지).
            // new FortuneData { title = "System Restore Point", description = "긴급 복구 모듈 활성화. 게임 중 1회 RGB 값 초기화 가능 (점수 유지).", type = FortuneDataType.OneTimeRGBResetUnlock, scale = 1f, colorHex = "#2CFF84" },
        };
    }
}
