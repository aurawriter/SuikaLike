using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Room
{
    public enum Type { NOT_ASSIGNED, MONSTER, TREASURE, CAMPFIRE, SHOP, BOSS };

    public Type roomType;
    public int row;
    public int column;
    public Vector2 position;
    public List<Room> nextRooms;
    public bool selected = false;
   
    public override string ToString()
    {
        return roomType.ToString().Substring(0);
    }
}
