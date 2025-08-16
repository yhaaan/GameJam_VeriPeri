using System.Collections;
using UnityEngine;

public class MapCreator : MonoBehaviour
{
    [SerializeField] GameObject[] buildings;
    Transform buildingsParentTr;

    public void Init()
    {
        buildingsParentTr = new GameObject("BuildingParentGO").transform;
        SpawnBuildings();
    }
    void SpawnBuildings()
    {
        for(int i = 0; i < 30; i++)
        {
            GameObject bulidingPref = buildings[Random.Range(0,buildings.Length)];
            Vector2 size = gameObject.FindChild<SpriteRenderer>("BG").bounds.size;
//            Vector2 size = GetComponent<Renderer>().bounds.size;
            Vector2 pos = new Vector2(Random.Range(-size.x / 2, size.x / 2), Random.Range(-size.y / 2, size.y / 2));
            Vector2 bulidingPrefSize = bulidingPref.FindChild<SpriteRenderer>("Area").bounds.size;

            Collider2D[] overlapBuildings = Physics2D.OverlapBoxAll(
                pos, bulidingPrefSize, 0f,
                LayerMask.GetMask(nameof(Layers.Building)) +
                LayerMask.GetMask(nameof(Layers.Boundary)));
            while(overlapBuildings.Length != 0)
            {
                pos = new Vector3(Random.Range(-size.x / 2, size.x / 2),0, Random.Range(-size.y / 2, size.y / 2));
                overlapBuildings = Physics2D.OverlapBoxAll(pos, bulidingPrefSize, 0f);
            }
            //            Instantiate(bulidingPref, pos, Quaternion.Euler(-90f,0f,0f), bulidingPrefsParentTr);
            GameObject buildingGO = Instantiate(bulidingPref, buildingsParentTr);
            buildingGO.transform.position = pos;
        }
    }
}
