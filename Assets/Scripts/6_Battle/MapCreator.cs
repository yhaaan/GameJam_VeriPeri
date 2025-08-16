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
        for(int i = 0; i < 10; i++)
        {
            GameObject building = buildings[Random.Range(0,buildings.Length)];
            Vector2 size = gameObject.FindChild<SpriteRenderer>("BG").bounds.size;
//            Vector2 size = GetComponent<Renderer>().bounds.size;
            Vector2 pos = new Vector2(Random.Range(-size.x / 2, size.x / 2), Random.Range(-size.y / 2, size.y / 2));
            Vector2 buildingSize = building.GetComponent<Renderer>().bounds.size;
            if(building.name.Contains("Hexa"))
            {
                buildingSize.x *= 2;
                buildingSize.y *= Mathf.Sqrt(3);
            }

            Collider2D[] overlapBuildings = Physics2D.OverlapBoxAll(
                pos, buildingSize, 0f,
                LayerMask.GetMask(nameof(Layers.Building)) +
                LayerMask.GetMask(nameof(Layers.Boundary)));
            while(overlapBuildings.Length != 0)
            {
                pos = new Vector2(Random.Range(-size.x / 2, size.x / 2), Random.Range(-size.y / 2, size.y / 2));
                overlapBuildings = Physics2D.OverlapBoxAll(pos, buildingSize, 0f);
            }
            Instantiate(building, pos, Quaternion.identity, buildingsParentTr);
        }
    }
}
