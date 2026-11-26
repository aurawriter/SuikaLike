using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    public const float X_DIST = 30;
    public const float Y_DIST = 25;
    const float PLACEMENT_RANDOMNESS = 5;
    public const int FLOORS = 20;
    public const int MAP_WIDTH = 7;
    [SerializeField] private bool playtesterMode;
    [SerializeField] private int playtesterFloors = 8;
    const float PATHS = 6;
    const float MONSTER_ROOM_WEIGHT = 10.0f;
    const float SHOP_ROOM_WEIGHT = 2.5f;
    const float CAMPFIRE_ROOM_WEIGHT = 4.0f;

    [System.NonSerialized] public Dictionary<Room.Type, double> randomRoomTypeWeights = new Dictionary<Room.Type, double>()
    {
        {Room.Type.MONSTER, 0.0},
        {Room.Type.CAMPFIRE, 0.0},
        {Room.Type.SHOP, 0.0}
    };

    public double totalWeight = 0;
    [System.NonSerialized] public List<List<Room>> mapData;
    public int ActiveFloors => playtesterMode ? Mathf.Max(3, playtesterFloors) : FLOORS;

    // Start is called before the first frame update
    

    public List<List<Room>> GenerateMap()
    {
        mapData = GenerateInitialGrid();
        List<int> startingPoints = GetRandomStartingPoints();
       
        foreach (int j in startingPoints)
        {
            int currentJ = j;
            for(int i = 0; i < ActiveFloors - 1; i++)
            {
                currentJ = SetupConnection(i, currentJ);
            }
        }
        
        SetupBossRoom();
        SetupRandomRoomWeights();
        SetupRoomTypes();
        //Debug Code:
        /*int x = 0;
        foreach (List<Room> floor in mapData)
        {
            Debug.Log("floor" + x);
            var usedRooms = floor.FindAll(room => room.nextRooms.Count > 0);
            foreach (Room room in usedRooms)
            {
                Debug.Log(room);
            }
            x++;
        }*/
        return mapData;
    }

    private List<List<Room>> GenerateInitialGrid()
    {
        List<List<Room>> result = new List<List<Room>>();
        for (int i = 0; i < ActiveFloors; i++)
        {
            List<Room> adjacentRooms = new List<Room>();
            for (int j = 0; j < MAP_WIDTH; j++)
            {
                Room currentRoom = new Room();
                Vector2 offset = new Vector2(Random.Range(0f, 1f), Random.Range(0f, 1f)) * PLACEMENT_RANDOMNESS;
                currentRoom.position = new Vector2(j * X_DIST, i * -Y_DIST) + offset;
                currentRoom.row = i;
                currentRoom.column = j;
                currentRoom.nextRooms = new List<Room>();

                //Boss room has a non-random Y
                if(i == ActiveFloors - 1)
                {
                    currentRoom.position.y = i * -Y_DIST;
                }
                adjacentRooms.Add(currentRoom);
            }
            result.Add(adjacentRooms);
            
        }
        //Debug.Log("Initial Grid Generated");
        return result;
    }
    public List<int> GetRandomStartingPoints()
    {
        List<int> yCoordinates = new List<int>();
        int uniquePoints = 0;

        while (uniquePoints < 2)
        {
            uniquePoints = 0;
            yCoordinates = new List<int>();
            for (int i = 0; i < PATHS; i++)
            {
                int startingPoint = (int)Random.Range(0, MAP_WIDTH);
                if(!yCoordinates.Contains(startingPoint))
                {
                    uniquePoints += 1;
                }
                yCoordinates.Add(startingPoint);
            }
        }

        Debug.Log("Starting Points Gotten");
        return yCoordinates;
    }

    public int SetupConnection(int i,int j)
    {
        Room nextRoom = null;
        Room currentRoom = mapData[i][j];
        while (nextRoom == null || WouldCrossExistingPath(i, j, nextRoom))
        {
            int randomJ = Mathf.Clamp(Random.Range(j - 1, j + 2), 0, MAP_WIDTH - 1);
            nextRoom = mapData[i + 1][randomJ];
        }
        currentRoom.nextRooms.Add(nextRoom);

        //Debug.Log("Connection Set Up for Room" + j + "on floor" + i );
        return nextRoom.column;
    }
    


    public bool WouldCrossExistingPath(int i, int j, Room room)
    {

        Room leftNeighbor = null;
        Room rightNeighbor = null;

        //if j===0, there's no left neighbor
        if(j > 0)
        {
            leftNeighbor = mapData[i][j - 1];
        }
        //if j=== MAP_WIDTH THere's no right neighbor
        if(j < MAP_WIDTH - 1)
        {
            rightNeighbor = mapData[i][j + 1];
        }
        //can't cross in right dir if right neighbor goes to left
        if(rightNeighbor != null && room.column > j)
        {
            foreach (Room nextRoom in rightNeighbor.nextRooms)
            {
                if (nextRoom.column < room.column)
                    {
                    return true;
                    }
            }
        }
        //can't cross in left dir if left neighbor goes to right
        if (leftNeighbor != null && room.column < j)
        {
            foreach (Room nextRoom in leftNeighbor.nextRooms)
            {
                if (nextRoom.column > room.column)
                    {
                    return true;
                    }
            }
        }
        return false;
    }
    public void SetupBossRoom()
    {
        int middle = (int)Mathf.Floor(MAP_WIDTH * 0.5f);
        Room bossRoom = mapData[ActiveFloors - 1][middle];

        for(int j = 0; j < MAP_WIDTH;j++)
        {
            Room currentRoom = mapData[ActiveFloors - 2][j];
            if(currentRoom.nextRooms!=null)
            {
                currentRoom.nextRooms = new List<Room>();
                currentRoom.nextRooms.Add(bossRoom);
            }
        }
       // Debug.Log("Boss room set up");
        bossRoom.roomType = Room.Type.BOSS;
    }
    public void SetupRandomRoomWeights()
    {
        randomRoomTypeWeights[Room.Type.MONSTER] = MONSTER_ROOM_WEIGHT;
        randomRoomTypeWeights[Room.Type.CAMPFIRE] = MONSTER_ROOM_WEIGHT + CAMPFIRE_ROOM_WEIGHT;
        randomRoomTypeWeights[Room.Type.SHOP] = MONSTER_ROOM_WEIGHT + CAMPFIRE_ROOM_WEIGHT + SHOP_ROOM_WEIGHT;

        totalWeight = randomRoomTypeWeights[Room.Type.SHOP];
       // Debug.Log("Weights set up");
    }
   
    public void SetupRoomTypes()
    { 
        //first floor is always a battle
        foreach (Room room in mapData[0])
        {
            if (room.nextRooms.Count > 0)
            {
                room.roomType = Room.Type.MONSTER;
            }
        }

        SetTreasureFloor(1);
        SetTreasureFloor(Mathf.Clamp(ActiveFloors / 2, 2, ActiveFloors - 2));

        int campfireParentFloor = Mathf.Max(0, ActiveFloors - 3);
        foreach (Room room in mapData[campfireParentFloor])
        {
            if(room.nextRooms.Count > 0)
            {
                foreach(Room campfireRoom in room.nextRooms)
                {
                    if (campfireRoom.nextRooms.Count > 0)
                        campfireRoom.roomType = Room.Type.CAMPFIRE;
                }
            }
        }

        foreach (List<Room> currentFloor in mapData)
        {
            foreach(Room room in currentFloor)
            {
                foreach(Room nextRoom in room.nextRooms)
                {
                    if (nextRoom.roomType == Room.Type.NOT_ASSIGNED)
                        SetRoomRandomly(nextRoom);
                }
            }
        }
        
      //  Debug.Log("All Rooms Setup!");
    }

    private void SetTreasureFloor(int floor)
    {
        if (floor < 0 || floor >= mapData.Count)
            return;

        foreach (Room room in mapData[floor])
        {
            if (room.nextRooms.Count > 0)
                room.roomType = Room.Type.TREASURE;
        }
    }

    public void SetRoomRandomly(Room roomToSet)
    {
        bool campfireBelow4 = true;
        bool consecutiveCampfire = true;
        bool consecutiveShop = true;
        bool campfireOn13 = true;

        Room.Type typeCandidate = Room.Type.NOT_ASSIGNED;

        while(campfireBelow4 || consecutiveCampfire || consecutiveShop || campfireOn13)
        {
            typeCandidate = GetRandomRoomTypeByWeight();

            bool isCampfire = typeCandidate == Room.Type.CAMPFIRE;
            bool hasCampfireParent = RoomHasParentOfType(roomToSet, Room.Type.CAMPFIRE);
            bool isShop = typeCandidate == Room.Type.SHOP;
            bool hasShopParent = RoomHasParentOfType(roomToSet, Room.Type.SHOP);

            campfireBelow4 = isCampfire && roomToSet.row < 3;
            consecutiveCampfire = isCampfire && hasCampfireParent;
            consecutiveShop = isShop && hasShopParent;
            campfireOn13 = isCampfire && roomToSet.row == ActiveFloors - 3;
        }
        roomToSet.roomType = typeCandidate;
    }

    public bool RoomHasParentOfType(Room room, Room.Type type)
    {
        List<Room> parents = new List<Room>();
        // left parent
        if (room.column > 0 && room.row > 0)
        {
            Room parentCandidate = mapData[room.row - 1][room.column - 1];
            if(parentCandidate.nextRooms.Contains(room))
            {
                parents.Add(parentCandidate);
            }
        }
        // parent below
        if (room.row > 0)
        {
            Room parentCandidate = mapData[room.row - 1][room.column];
            if (parentCandidate.nextRooms.Contains(room))
            {
                parents.Add(parentCandidate);
            }
        }
        // right parent
        if (room.column < MAP_WIDTH - 1 && room.row > 0)
        {
            Room parentCandidate = mapData[room.row - 1][room.column + 1];
            if (parentCandidate.nextRooms.Contains(room))
            {
                parents.Add(parentCandidate);
            }
        }

        foreach(Room parent in parents)
        {
            if(parent.roomType == type)
            {
                return true;
            }
        }
        return false;
    }

    public Room.Type GetRandomRoomTypeByWeight()
    {
        float roll = Random.Range(0.0f, (float)totalWeight);
        foreach (Room.Type type in randomRoomTypeWeights.Keys)
        {
            if(randomRoomTypeWeights[type]> roll)
            {
                return type;
            }
        }
        return Room.Type.MONSTER;
    }
}
