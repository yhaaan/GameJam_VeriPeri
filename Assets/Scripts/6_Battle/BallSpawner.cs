using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    [SerializeField] private ColorBall colorBallPrefab;
    private Transform spawnTr;

    // temp
    float[] factor = {.05f , .05f, .95f};

    static List<float[]> colorFactors = new List<float[]>();
    static List<float[]> sizeFactors = new List<float[]>();
    SpriteRenderer mapRenderer;
    WaitForSeconds spawnInterval = new(1f);
    public void Init(SpriteRenderer mapRenderer)
    {
        Managers.Battle.battleBallSpawner = this;
        Managers.Pool.Init();
        Managers.Pool.CreatePool(colorBallPrefab.gameObject, 10);
        spawnTr = new GameObject("ActiveBallParent").transform;
        this.mapRenderer = mapRenderer;

        if(colorFactors.Count == 0)
        {
            colorFactors.Add(new float[]{.05f, .05f, .9f });
            colorFactors.Add(new float[]{.10f, .10f, .8f });
            colorFactors.Add(new float[]{.10f, .20f, .7f });
            colorFactors.Add(new float[]{.20f, .20f, .6f });
            colorFactors.Add(new float[]{.30f, .30f, .4f });

            sizeFactors.Add(new float[] {.5f,.3f,.2f,.0f,.0f });
            sizeFactors.Add(new float[] {.2f,.3f,.4f,.1f,.0f });
            sizeFactors.Add(new float[] {.1f,.2f,.4f,.2f,.1f });
            sizeFactors.Add(new float[] {.0f,.1f,.2f,.4f,.3f });
            sizeFactors.Add(new float[] {.0f,.0f,.1f,.4f,.5f });
        }
        if(colorBallPrefab != null && spawnTr != null)
            StartCoroutine(SpawnBalls());
    }

    IEnumerator SpawnBalls()
    {
        while(Managers.Battle.isPlaying && spawnTr.gameObject.activeSelf)
        {
            while(spawnTr.childCount < Managers.Battle.maxBallCount)
            {
                Debug.Log(spawnTr.childCount);
                if (!spawnTr.gameObject.activeSelf) yield break;
                // calculate index for determination of size and color
                int size = 0;
                int Idx = 0;
                if (Managers.Battle.Score.ExperienceScore > 1001)
                    Idx = 4;
                else if (Managers.Battle.Score.ExperienceScore > 801)
                    Idx = 3;
                else if (Managers.Battle.Score.ExperienceScore > 501)
                    Idx = 2;
                else if (Managers.Battle.Score.ExperienceScore > 201)
                    Idx = 1;
                else
                    Idx = 0;

                // Determine size
                float sizeRand = Random.Range(0f, 1f);
                if (sizeRand < sizeFactors[Idx][0])
                    size = 1;
                else if (sizeRand < sizeFactors[Idx][0] + sizeFactors[Idx][1])
                    size = 2;
                else if (sizeRand < sizeFactors[Idx][0] + sizeFactors[Idx][1]+ sizeFactors[Idx][2])
                    size = 3;
                else if (sizeRand < sizeFactors[Idx][0] + sizeFactors[Idx][1]+ sizeFactors[Idx][2]+ sizeFactors[Idx][3])
                    size = 4;
                else if (sizeRand < sizeFactors[Idx][0] + sizeFactors[Idx][1]+ sizeFactors[Idx][2]+ sizeFactors[Idx][3]+ sizeFactors[Idx][4])
                    size = 5;

                Collider2D[] overlaps;
                Vector2 pos;
                do
                {
                    pos = new Vector2
                    {
                        x = Random.Range(-mapRenderer.bounds.size.x / 2, mapRenderer.bounds.size.x / 2),
                        y = Random.Range(-mapRenderer.bounds.size.y / 2, mapRenderer.bounds.size.y / 2)
                    };
                    //float size = Random.Range(1, 6);
                    overlaps = Physics2D.OverlapCircleAll(
                        pos, size / Mathf.Sqrt(2f), 
                        LayerMask.GetMask(nameof(Layers.Building)) + 
                        LayerMask.GetMask(nameof(Layers.Ball)) +
                        LayerMask.GetMask(nameof(Layers.Boundary))
                        );
                }
                while (overlaps.Length != 0);
                Poolable p = Managers.Pool.Pop(colorBallPrefab.gameObject, spawnTr, pos);

                // Determine color of ball
                float rand = Random.Range(0f, 1f);
                ColorType bType;

                if (rand < colorFactors[Idx][0])
                    bType = ColorType.Black;
                else if (rand < colorFactors[Idx][0] + colorFactors[Idx][1])
                {
                    float rand2 = Random.Range(0f, 1f);
                    bType = rand2 < .33f ? ColorType.Red : rand2 < .66f ? ColorType.Blue : ColorType.Green;
                }
                else if (rand < colorFactors[Idx][0] + colorFactors[Idx][1] + colorFactors[Idx][2])
                    bType = ColorType.Mix;
                else
                    bType = ColorType.Mix;

                    Color c;
                switch(bType)
                {
                    case ColorType.Black:
                        c = Color.black;
                        break;
                    case ColorType.Red:
                        c = Color.red;
                        break;
                    case ColorType.Blue:
                        c = Color.blue;
                        break;
                    case ColorType.Green:
                        c = Color.green;
                        break;
//                    case ColorType.RGB:
//                        rand = Random.Range(0f, 1f);
//                        if(rand < 0.33f)
//                            c = Color.red;
//                        else if (rand < 0.66f)
//                            c = Color.green;
//                        else
//                            c = Color.blue;
//                        break;
                    case ColorType.Mix:
                        Vector3 val = new Vector3
                        (
                            Random.Range(0,255) / 255f,
                            Random.Range(0,255) / 255f,
                            Random.Range(0,255) / 255f
                        );
                        // case of radial calibration, which means mixed ball is more valuable than pure color
//                        float calibFactor = 1f / val.magnitude;

                        // case of linear calibration, which means all balls has same value
                        float calibFactor = 1f / (val.x + val.y + val.z);
                        val *= calibFactor;
                        c = new Color(val.x,val.y,val.z);
                        break;
                    default:
                        Debug.LogError("Unknown BallType");
                        yield break;
                }

                ColorBall ball = p.gameObject.GetOrAddComponent<ColorBall>();
                ball.cType = bType;
                ball.Init(c, size);
            }
            yield return spawnInterval;
        }
    }
    void SpawnBall(int fixedSize, ColorType fixedType, int num)
    {
        for(int i=0; i<num; i++)
        {
            Collider2D[] overlaps;
            Vector2 pos;
            do
            {
                pos = new Vector2
                {
                    x = Random.Range(-mapRenderer.bounds.size.x / 2, mapRenderer.bounds.size.x / 2),
                    y = Random.Range(-mapRenderer.bounds.size.y / 2, mapRenderer.bounds.size.y / 2)
                };
                //float size = Random.Range(1, 6);
                overlaps = Physics2D.OverlapCircleAll(
                    pos, fixedSize * Mathf.Sqrt(2f), 
                    LayerMask.GetMask(nameof(Layers.Building)) + 
                    LayerMask.GetMask(nameof(Layers.Ball)) +
                    LayerMask.GetMask(nameof(Layers.Boundary))
                    );
            }
            while (overlaps.Length != 0);
            Poolable p = Managers.Pool.Pop(colorBallPrefab.gameObject, spawnTr, pos);
            ColorBall ball = p.gameObject.GetOrAddComponent<ColorBall>();
            ball.cType = fixedType;
            Color c;
            switch(fixedType)
            {
                case ColorType.Black:
                    c = Color.black;
                    break;
                case ColorType.Red:
                    c = Color.red;
                    break;
                case ColorType.Blue:
                    c = Color.blue;
                    break;
                case ColorType.Green:
                    c = Color.green;
                    break;
    //                    case ColorType.RGB:
    //                        rand = Random.Range(0f, 1f);
    //                        if(rand < 0.33f)
    //                            c = Color.red;
    //                        else if (rand < 0.66f)
    //                            c = Color.green;
    //                        else
    //                            c = Color.blue;
    //                        break;
                case ColorType.Mix:
                    Vector3 val = new Vector3
                    (
                        Random.Range(0,255) / 255f,
                        Random.Range(0,255) / 255f,
                        Random.Range(0,255) / 255f
                    );
                    // case of radial calibration, which means mixed ball is more valuable than pure color
    //                        float calibFactor = 1f / val.magnitude;

                    // case of linear calibration, which means all balls has same value
                    float calibFactor = 1f / (val.x + val.y + val.z);
                    val *= calibFactor;
                    c = new Color(val.x,val.y,val.z);
                    break;
                default:
                    c = Color.clear;
                    break;
            }
            ball.Init(c, fixedSize);

        }
    }
    public void UseRandomItemOnBallSpawner(RandomBoxEffectColorBall effect)
    {
        switch(effect)
        {
            case RandomBoxEffectColorBall.Spawn50BlackBallOfSize3:
                SpawnBall(3, ColorType.Black, 50);
                break;
            case RandomBoxEffectColorBall.Spawn30BlackBallOfSize5:
                SpawnBall(5, ColorType.Black, 30);
                break;
            case RandomBoxEffectColorBall.Spawn50PRedBallOfSize3:
                SpawnBall(3, ColorType.Red, 50);
                break;
            case RandomBoxEffectColorBall.Spawn30PRedBallOfSize5:
                SpawnBall(5, ColorType.Red, 30);
                break;
            case RandomBoxEffectColorBall.Spawn50PBlueBallOfSize3:
                SpawnBall(3, ColorType.Blue, 50);
                break;
            case RandomBoxEffectColorBall.Spawn30PBlueBallOfSize5:
                SpawnBall(5, ColorType.Blue, 30);
                break;
            case RandomBoxEffectColorBall.Spawn50PGreenBallOfSize3:
                SpawnBall(3, ColorType.Green, 50);
                break;
            case RandomBoxEffectColorBall.Spawn30PGreenBallOfSize5:
                SpawnBall(5, ColorType.Green, 30);
                break;
            case RandomBoxEffectColorBall.IncreaseMaxBall30:
                Managers.Battle.maxBallCount += 30;
                break;
            case RandomBoxEffectColorBall.IncreaseMaxBall50:
                Managers.Battle.maxBallCount += 50;
                break;
            case RandomBoxEffectColorBall.ReGenerateHalfBalls:
                int count = spawnTr.childCount;
                for(int i=0; i<count*0.5; i++)
                    Managers.Pool.Push(spawnTr.GetChild(0).gameObject);
                break;
        }
    }
}
