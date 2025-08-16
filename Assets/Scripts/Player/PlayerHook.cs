using UnityEngine;
using System.Collections.Generic;
using System.Linq; // 리스트 관리를 위해 추가

public class PlayerHook : MonoBehaviour
{
    [Header("Hook Settings")]
    public int maxHooks = 1; // 동시에 존재할 수 있는 최대 갈고리 개수
    public float maxDistance = 7f;
    [SerializeField]
    private float travelTime = 0.4f;
    
    [SerializeField]
    private float stuckDuration = 3f;

    private GameObject hookPrefab;
    private GameObject prefabBox;
    
    private BattleManager bm;
    // 하나의 GameObject 대신, 여러 개를 담을 수 있는 리스트로 변경
    [SerializeField]
    private List<GameObject> activeHooks = new List<GameObject>();
    public List<GameObject> ActiveHooks => activeHooks;

    private void Start()
    {
        bm = Managers.Battle;
        hookPrefab = Resources.Load<GameObject>("Prefabs/battle/Hook");
        prefabBox = GameObject.Find("PrefabBox");
        if (prefabBox == null)
            prefabBox = new GameObject("PrefabBox");
        // Player에 있던 LineRenderer는 이제 필요 없습니다.
    }

    private void Update()
    {

        if (Input.GetKeyDown(KeyCode.K))
        {
            bm.battlePlayerData.GiveBuff(RandomBoxEffectPlayer.SkillDamage);
        }
        if (Input.GetKeyDown(KeyCode.L))
        {
            bm.battlePlayerData.GiveBuff(RandomBoxEffectPlayer.NumberOfUSB);
        }
        
        
        // 매 프레임 파괴된(null이 된) 갈고리를 리스트에서 자동으로 제거
        activeHooks.RemoveAll(hook => hook == null);

        if (Input.GetMouseButtonDown(0))
        {
            FireHook();
        }
        // DrawLine() 호출은 여기서 삭제합니다.
    }

    private void FireHook()
    {
        // 현재 활성화된 갈고리 수가 최대 개수보다 적을 때만 발사 가능
        if (activeHooks.Count < bm.battlePlayerData.skillUsbCount)
        {
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 direction = (mousePosition - (Vector2)transform.position).normalized;
            Vector2 targetPosition = (Vector2)transform.position + direction * bm.battlePlayerData.skillRange;

            // --- 추가된 각도 계산 로직 ---
            // 1. 발사 방향(direction)으로부터 각도를 계산합니다 (단위: 디그리).
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        
            // 2. 스프라이트가 위(↑)를 향하므로 90도를 빼서 방향을 보정합니다.
            Quaternion rotation = Quaternion.Euler(0, 0, angle - 90f);
            // -------------------------

            // 3. Instantiate 시 계산된 회전값(rotation)을 적용합니다.
            GameObject newHook = Instantiate(hookPrefab, transform.position, rotation);

            // 생성된 Hook에 필요한 정보를 전달
            newHook.GetComponent<Hook>().Fire(transform, targetPosition, travelTime, stuckDuration);
            // Hook의 부모를 prefabBox로 설정하여 관리
            newHook.transform.SetParent(prefabBox.transform);
        
            // 활성화된 갈고리 리스트에 새로 생성된 갈고리를 추가
            activeHooks.Add(newHook);
            Managers.Sound.PlaySFX(nameof(SFX.ThrowUSB));
        }
    }
}