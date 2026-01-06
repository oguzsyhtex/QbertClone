using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private bool IsPressLeft => Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow);
    private bool IsPressRight => Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow);

    private bool IsPressUp => Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);

    private TileController _current;


    private void Start()
    {
        var tile = TowerManager.Instance.GetTile(Vector2Int.zero);
        Move(tile);
    }

    private void Update()
    {
        if (IsPressLeft)
        {
            var tile = _current.GetNeighbour(IsPressUp ? Direction.UpLeft : Direction.DownLeft);
            Move(tile);
        }

        if (IsPressRight)
        {
            var tile = _current.GetNeighbour(IsPressUp ? Direction.UpRight : Direction.DownRight);
            Move(tile);
        }

    }

    public void Move(TileController tileController)
    {
        if (!tileController) return;
        transform.position = tileController.snapPoint.position;
        tileController.sr.enabled = true;
        _current = tileController;

        var finish=TowerManager.Instance.HasUnMark();
        if (finish) Debug.Log("GameEnd");
    }


}
