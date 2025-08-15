using System.Collections;
using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    [SerializeField] private ColorBall colorBallPrefab;
    private Transform spawnTr;

    float[] factor = {.05f , .05f, .95f};

    SpriteRenderer mapRenderer;
    WaitForSeconds spawnInterval = new(1f);
    public void Init(SpriteRenderer mapRenderer)
    {
        Managers.Battle.battleBallSpawner = this;
        Managers.Pool.Init();
        Managers.Pool.CreatePool(colorBallPrefab.gameObject, 10);
        spawnTr = new GameObject("ActiveBallParent").transform;
        this.mapRenderer = mapRenderer;
        if(colorBallPrefab != null && spawnTr != null)
            StartCoroutine(SpawnBalls());
    }

    IEnumerator SpawnBalls()
    {
        while(Managers.Battle.isPlaying)
        {
            while(spawnTr.childCount < Managers.Battle.maxBallCount)
            {
                Debug.Log($"ballCount: {spawnTr.childCount}, maxCount:{Managers.Battle.maxBallCount}");
                Collider2D[] overlaps;
                Vector2 pos;
                do
                {
                    pos = new Vector2
                    {
                        x = Random.Range(-mapRenderer.bounds.size.x / 2, mapRenderer.bounds.size.x / 2),
                        y = Random.Range(-mapRenderer.bounds.size.y / 2, mapRenderer.bounds.size.y / 2)
                    };
                    float size = Random.Range(1, 6);
                    overlaps = Physics2D.OverlapCircleAll(
                        pos, size / Mathf.Sqrt(2f), 
                        LayerMask.GetMask(nameof(Layers.Building)) + 
                        LayerMask.GetMask(nameof(Layers.Ball)) +
                        LayerMask.GetMask(nameof(Layers.Boundary))
                        );
                }
                while (overlaps.Length != 0);
                Poolable p = Managers.Pool.Pop(colorBallPrefab.gameObject, spawnTr, pos);

                float rand = Random.Range(0f, 1f);
                BallType bType = BallType.None;

                if (rand < factor[0])
                    bType = BallType.Black;
                else if (rand < factor[0] + factor[1])
                    bType = BallType.RGB;
                else if (rand < factor[0] + factor[1] + factor[2])
                    bType = BallType.Mix;

                Color c;
                switch(bType)
                {
                    case BallType.Black:
                        c = Color.black;
                        break;
                    case BallType.RGB:
                        rand = Random.Range(0f, 1f);
                        if(rand < 0.33f)
                            c = Color.red;
                        else if (rand < 0.66f)
                            c = Color.green;
                        else
                            c = Color.blue;
                        break;
                    case BallType.Mix:
                        Vector3 val = new Vector3
                        (
                            Random.Range(0,255) / 255f,
                            Random.Range(0,255) / 255f,
                            Random.Range(0,255) / 255f
                        );
                        float calibFactor = 1f / val.magnitude;
                        val *= calibFactor;
                        c = new Color(val.x,val.y,val.z);
                        break;
                    default:
                        Debug.LogError("Unknown BallType");
                        yield break;
                }
                p.gameObject.GetComponent<ColorBall>().Init(c, Random.Range(1,5));
            }
            yield return spawnInterval;
        }
    }
    public void UseRandomItemOnBallSpawner(RandomBoxEffectColorBall effect)
    {
        switch(effect)
        {
            case RandomBoxEffectColorBall.Spawn50BlackBallOfSize3:
                break;
            case RandomBoxEffectColorBall.Spawn30BlackBallOfSize5:
                break;
            case RandomBoxEffectColorBall.Spawn50PRedBallOfSize3:
                break;
            case RandomBoxEffectColorBall.Spawn30PRedBallOfSize5:
                break;
            case RandomBoxEffectColorBall.Spawn50PBlueBallOfSize3:
                break;
            case RandomBoxEffectColorBall.Spawn30PBlueBallOfSize5:
                break;
            case RandomBoxEffectColorBall.Spawn50PGreenBallOfSize3:
                break;
            case RandomBoxEffectColorBall.Spawn30PGreenBallOfSize5:
                break;
            case RandomBoxEffectColorBall.IncreaseMaxBall30:
                break;
            case RandomBoxEffectColorBall.IncreaseMaxBall50:
                break;
            case RandomBoxEffectColorBall.ReGenerateHalfBalls:
                break;
        }
    }
}
