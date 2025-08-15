using System.Collections;
using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    [SerializeField] private ColorBall colorBallPrefab;
    [SerializeField] private Transform spawnTr;
    [SerializeField] private int ballCount = 10;

    float[] factor = {.05f , .05f, .95f};

    WaitForSeconds spawnInterval = new(1f);
    public void Init()
    {
        Managers.Pool.CreatePool(colorBallPrefab.gameObject, ballCount);
        if(colorBallPrefab != null && spawnTr != null)
            StartCoroutine(SpawnBalls());
    }

    IEnumerator SpawnBalls()
    {
        while(Managers.Battle.isPlaying)
        {
            Vector2 camPos = new Vector2(
                Random.Range(0f, Screen.width),
                Random.Range(0f, Screen.height)
            );
            Vector2 pos =Camera.main.ScreenToWorldPoint(camPos);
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
                    Debug.Log(val);
                    float calibFactor = 1f / val.magnitude;
                    val *= calibFactor;
                    c = new Color(val.x,val.y,val.z);
                    break;
                default:
                    Debug.LogError("Unknown BallType");
                    yield break;
            }
            p.gameObject.GetComponent<ColorBall>().Init(c, Random.Range(1,5));
            yield return spawnInterval;
        }
    }
}
