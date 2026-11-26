using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MergeMage;

public class GridManager : MonoBehaviour
{
    public int width = 5;
    public int height = 1;
    public GameObject gridCellPrefab;
    public List<GameObject> gridObjects = new List<GameObject>();
    [System.NonSerialized] public GameObject[,] gridCells;
        
    void Start()
    {
        CreateGrid();
    }

    void CreateGrid()
    {
        gridCells = new GameObject[width, height];
        Vector2 centerOffset = new Vector2(width / 2.0f - 0.5f, height / 2.0f - 0.5f);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2 gridPosition = new Vector2(x + (float)transform.position.x, y + (float)transform.position.y );
                Vector2 spawnPosition = gridPosition - centerOffset;

                GameObject gridCell = Instantiate(gridCellPrefab, spawnPosition, Quaternion.identity);

                gridCell.transform.SetParent(transform);

                gridCell.GetComponent<GridCell>().gridIndex = gridPosition;
                gridCells[x, y] = gridCell;
            }
        }
    }

    public bool AddObjectToGrid(GameObject obj,Vector2 gridPosition, Card card)
    {
        gridPosition.x -= transform.position.x;
        gridPosition.y -= transform.position.y;
        Debug.Log($"GridPosition X: " + gridPosition.x + "gridPosition Y: " + gridPosition.y);
        if (gridPosition.x >= 0 && gridPosition.x < width && gridPosition.y >= 0 && gridPosition.y < height)
        {
            Debug.Log($"Cell selected");
            GridCell cell = gridCells[(int)gridPosition.x, (int)gridPosition.y].GetComponent<GridCell>();

            /*if (cell.cellFull)
            {
                Debug.Log($"Cell is full!");
                return false;
            }
            else
            {*/
            Vector3 mousePosition = Input.mousePosition;
            UpdateSpell(obj, card);
            mousePosition = Camera.main.ScreenToWorldPoint(mousePosition);
                Debug.Log($"Spawning object at " + new Vector3(mousePosition.x, 6, 0));
                GameObject newObj = Instantiate(obj,new Vector3(mousePosition.x, 6, 0), Quaternion.identity);
                newObj.transform.SetParent(transform);
                gridObjects.Add(newObj);
                cell.objectInCell = newObj;
                cell.cellFull = true;
                return true;
            //}

        }
        else return false;

    }

    public void UpdateSpell(GameObject spell, Card cardData)
    {
        MergeWeapon weapon =
        spell.GetComponent<MergeWeapon>();

        if (weapon == null)
        {
            Debug.LogError(
                $"Spell prefab '{spell.name}' has no MergeWeapon component.",
                spell
            );

        return;
        }

        weapon.cardData = cardData;
        weapon.level = cardData.level;

        weapon.weaponType =
            new List<CardType>(cardData.cardType);

        weapon.transform.localScale =
            new Vector3(
                cardData.level,
                cardData.level,
                cardData.level
            );
    }
}
