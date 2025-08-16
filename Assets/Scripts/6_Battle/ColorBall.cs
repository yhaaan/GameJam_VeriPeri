using JetBrains.Annotations;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ColorBall : MonoBehaviour
{
    [SerializeField] Image filledImage;
    public ColorType cType;
    public Color color { get; private set; }
    public int size { get; set; }

    float HP, maxHP;

//    bool OnHitCoroutineInProgress = false;
//    Coroutine ShowHPCoroutine;
//    static float coroutineElapsedTime = 0f;

    public void Init(Color c, int size)
    {
        filledImage.gameObject.SetActive(false);
        filledImage.color = new Color(1f, 1f, 1f, 100f / 255f);
        // Set the color of the ball
        color = c;
        GetComponent<SpriteRenderer>().color = color;
        this.size = size;
        transform.localScale = Mathf.Sqrt(size) * Vector3.one;

        // initialize HP
        // for temporary
        maxHP = 
            size == 1? 1:
            size == 2? 2:
            size == 3? 3:
            size == 4? 8:
            size == 5? 10:
            1; // Example: max HP is 10 times the size
        HP = maxHP;
    }
    private void OnEnable()
    {
        HP = maxHP;
        filledImage.gameObject.SetActive(false);
    }
    private void OnDisable()
    {
        filledImage.fillAmount = 1f;
        filledImage.gameObject.SetActive(false);
        StopAllCoroutines();
    }

    public float GetHP() => HP;
    public bool GetHPStatus()
        => HP <= 0 ? true : false;

    void CheckBallDeath()
    {
        if (HP > 0) return;
        if (transform.childCount > 0)
        {
            foreach (Hook hook in transform.GetComponentsInChildren<Hook>())
            {
                if (hook != null)
                {
                    hook.transform.SetParent(null);
                    hook.StartReturning();
                }
            }
            
        }
        (Managers.Battle.events[EventType.BattleKillEnemy] as BattleKillEnemy).deadBall = this;
        Managers.Battle.events[EventType.BattleKillEnemy].ExecuteEvent();
        // give score
    }

    public void ApplyDamage(float damage)
    {
        Debug.Log("Damaged! : "+ damage + " Hp: " + HP);
        Instantiate(Resources.Load<GameObject>("Prefabs/Battle/hit"), transform.position, Quaternion.identity);
        HP -= damage;
        if (!filledImage.gameObject.activeSelf)
            filledImage.gameObject.SetActive(true);
        filledImage.fillAmount = HP / maxHP;
        CheckBallDeath();
//        ShowHPCoroutine = StartCoroutine(ShowRemainHPGauge());
    }

//    IEnumerator ShowRemainHPGauge()
//    {
//        coroutineElapsedTime = 0f;
//        if(!OnHitCoroutineInProgress)
//        {
//            filledImage.gameObject.SetActive(true);
//            OnHitCoroutineInProgress = true;
//            float risingTime = 0;
//            float TargetAlpha = 100f/255f;
//            Color targetColor = new Color(1f,1f,1f,0f);
//            filledImage.color = targetColor;
//            while(risingTime < .2f)
//            {
//                targetColor.a = (.2f - risingTime) / .2f * 100f / 255f;
//                risingTime -= Time.deltaTime;
//                coroutineElapsedTime += Time.deltaTime;
//                yield return null;
//            }
//        }
//        else
//            coroutineElapsedTime = 0f;
//
//        while(coroutineElapsedTime <1f)
//        {
//            // when hte new 
//            if (coroutineElapsedTime == 0) yield break;
//
//            coroutineElapsedTime += Time.deltaTime;
//
//            if (coroutineElapsedTime < 0.6f)
//            {
//                filledImage.color = new Color(1f, 1f, 1f, 100f / 255f);
//                yield return null;
//            }
//            else
//            {
//                Color targetColor = new Color(1f, 1f, 1f, 0f);
//                targetColor.a = -250f / 255f * (1 - coroutineElapsedTime);
//                yield return null;
//            }
//        }
//        if(!OnHitCoroutineInProgress)
//            filledImage.gameObject.SetActive(false);
//        OnHitCoroutineInProgress = false;
//    }
}
