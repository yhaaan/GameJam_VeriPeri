using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 오늘의 운세 데이터베이스. 10개 내외의 FortuneData를 참조합니다.
/// </summary>
public class FortuneDatabase : MonoBehaviour
{
    public List<FortuneData> items = new List<FortuneData>();

    private void OnEnable()
    {
        items = BuildDefaultCatalog();
    }

    public static List<FortuneData> BuildDefaultCatalog()
    {
        return new List<FortuneData>
        {
            // 1 나는야 럭키가이~ 랜덤 박스 소환 2배!!
            new FortuneData { title = "나는야 럭키가이~", description = "랜덤 박스 소환 2배!!", type = FortuneDataType.RandomBoxCountMultiplier, scale = 2f },
            // 2 빠빠빨간맛~ 얻는 R값 3배!
            new FortuneData { title = "빠빠빨간맛~", description = "얻는 R값 3배!", type = FortuneDataType.RGBRedGainMultiplier, scale = 3f },
            // 3 초록인간의 초록한 하루 얻는 G값 3배!
            new FortuneData { title = "초록인간의 초록한 하루", description = "얻는 G값 3배!", type = FortuneDataType.RGBGreenGainMultiplier, scale = 3f },
            // 4 블루웬즈데이 얻는 B값 3배!
            new FortuneData { title = "블루웬즈데이", description = "얻는 B값 3배!", type = FortuneDataType.RGBBlueGainMultiplier, scale = 3f },
            // 5 내 심장의 색깔은 블랙 검은 구슬의 점수 2배 증가!
            new FortuneData { title = "내 심장의 색깔은 블랙", description = "검은 구슬의 점수 2배 증가!", type = FortuneDataType.BlackScoreMultiplier, scale = 2f },
            // 6 강인한 하루 플레이어의 모든 기본 수치 +1
            new FortuneData { title = "강인한 하루", description = "플레이어의 모든 기본 수치 +1", type = FortuneDataType.PlayerAllBaseStatsPlus, scale = 1f },
            // 7 USB 업데이트 처음 USB 수 3개로 시작
            new FortuneData { title = "USB 업데이트", description = "처음 USB 수 3개로 시작", type = FortuneDataType.InitialUSBCount, scale = 3f },
            // 8 구슬구슬구슬 최대 구슬 생성 +100
            new FortuneData { title = "구슬구슬구슬", description = "최대 구슬 생성 +100", type = FortuneDataType.MaxOrbsPlus, scale = 100f },
            // 9 묻고 떠블로 가! 얻는 R,G,B 값 2배!
            new FortuneData { title = "묻고 떠블로 가!", description = "얻는 R,G,B 값 2배!", type = FortuneDataType.RGBAllGainMultiplier, scale = 2f },
            // 10 고민하지 말고 ㄱ 게임 중 한 번 RGB 값 초기화 가능
            new FortuneData { title = "고민하지 말고 ㄱ", description = "게임 중 한 번 RGB 값 초기화 가능 (점수는 유지)", type = FortuneDataType.OneTimeRGBResetUnlock, scale = 1f },
        };
    }
}
