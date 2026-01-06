using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerManager : MonoBehaviour
{
    [SerializeField] TileController tilePrefab;
    [SerializeField] private int amount;

    [SerializeField] List<TileController> listTile = new List<TileController>(); 

    public static TowerManager Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public TileController GetTile(Vector2Int coordinate)
    {
        return listTile.Find(x => x.coordinate == coordinate);
    }

    [ContextMenu(nameof(Create))]
    public void Create()
    {
        Create(amount);
    }
    private void Create(int firstStepCubeAmount)
    {
        listTile = new List<TileController>();
        var parent = new GameObject()
        {
            transform = { name = "Parent" }
        };

        Vector3 position = Vector3.zero;
        Vector2Int coordinate = Vector2Int.zero;
        for (int step = firstStepCubeAmount,height=0; step > 0; step--,height++)
        {
            for (int count = 0; count < step; count++)
            {
              var tile = Instantiate(tilePrefab,position,Quaternion.identity,parent.transform);

                tile.coordinate = coordinate;
                tile.transform.name = $"Tile[{ coordinate.x},{coordinate.y}]";
                listTile.Add(tile);


                coordinate.x += 2;
                


                position.x++;
                position.z++;
            }

            coordinate.y++;
            coordinate.x = (height + 1);

            position.y++;

            position.z = (height+1);
            position.x = 0;
        }
    }

    public bool HasUnMark()
    {
        foreach (var tile in listTile)
        {
            if(!tile.sr.enabled)
                return true;
        }
        return false;
    }
}
