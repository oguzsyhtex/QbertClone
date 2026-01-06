using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.WSA;

public enum Direction
{
    UpLeft,UpRight,DownLeft,DownRight
}

public class TileController : MonoBehaviour
{
    public Vector2Int coordinate;
    public Transform snapPoint;
    public SpriteRenderer sr;

    public TileController GetNeighbour(Direction direction)
    {
        var targetCoordinate = coordinate;
        

        switch (direction)
        {
            case Direction.UpLeft:
                targetCoordinate.x--;
                targetCoordinate.y++;
                break;
            case Direction.UpRight:
                targetCoordinate.x++;
                targetCoordinate.y++;
                break;
            case Direction.DownLeft:
                targetCoordinate.x--;
                targetCoordinate.y--;
                break;
            case Direction.DownRight:
                targetCoordinate.x++;
                targetCoordinate.y--;
                break;
            
        }
        return TowerManager.Instance.GetTile(targetCoordinate);
    }
}