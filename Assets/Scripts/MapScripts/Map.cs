using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Map : MonoBehaviour
{
    const int SCROLL_SPEED = 30;
    public MapRoom MapRoomPrefab;
    public LineRenderer MapLine;

    public MapGenerator mapGenerator;
    public GameObject lines;
    public GameObject rooms;
    public GameObject visuals;

    public Camera mainCamera;

    [System.NonSerialized] public List<List<Room>> mapData;
    public int floorsClimbed;
    [System.NonSerialized] public Room lastRoom;
    public float cameraEdgeY;

    public string environment;
    // Start is called before the first frame update
    void Start()
    {
       mainCamera = FindAnyObjectByType<Camera>();
       GenerateNewMap();
       cameraEdgeY = MapGenerator.Y_DIST * (mapData.Count - 1);
       UnlockFloor(0);
        
    }

    public void FindCamera()
    {
        mainCamera = FindAnyObjectByType<Camera>();
    }
    // Update is called once per frame
    void Update()
    {
        if (mainCamera == null)
        {
            mainCamera = FindAnyObjectByType<Camera>();

            if (mainCamera == null)
                return;
        }

        mainCamera.transform.Translate(Vector3.up * Input.GetAxis("Mouse ScrollWheel") * SCROLL_SPEED);
        var clampedYPos = Mathf.Clamp(mainCamera.transform.position.y, -cameraEdgeY, 0);
        Vector3 newPos = new Vector3(mainCamera.transform.position.x, clampedYPos,mainCamera.transform.position.z);
        mainCamera.transform.position = newPos;
        if(Input.GetKeyDown(KeyCode.Space))
        {
            GenerateNewMap();
            UnlockFloor(0);
        }
        
    }

    public void GenerateNewMap()
    {
        floorsClimbed = 0;
        mapData = mapGenerator.GenerateMap();
        CreateMap();
    }

    public void CreateMap()
    {
        foreach (List<Room> currentFloor in mapData)
        {
            foreach (Room room in currentFloor)
            {
                if (room.nextRooms.Count > 0)
                {
                    SpawnRoom(room);
                }
            }
        }
        //Boss Room has no next room but we do need to spawn it
        int middle = (int)Mathf.Floor(MapGenerator.MAP_WIDTH * 0.5f);
        SpawnRoom(mapData[mapData.Count - 1][middle]);
        int mapWidthPixels = (int)MapGenerator.X_DIST * (MapGenerator.MAP_WIDTH - 1);
        Vector2 centerPosition = mainCamera.ScreenToWorldPoint(new Vector2(Screen.width / 2f, Screen.height / 2f));
        float newPositionX = centerPosition.x - (mapWidthPixels / 2f);
        float newPositionY = centerPosition.y / 2;
        //visuals.transform.position = new Vector2(newPositionX, newPositionY);
    }

    public void UnlockFloor(int whichFloor)
    {
        foreach (MapRoom mapRoom in GetChildren(rooms))
        {
            if (mapRoom.room.row == whichFloor)
            {
                mapRoom.SetAvailable(true);
            }
        }
    }
    public void UnlockFloor()
    {
        foreach (MapRoom mapRoom in GetChildren(rooms))
        {
            if (mapRoom.room.row == floorsClimbed)
            {
                mapRoom.SetAvailable(true);
            }
        }
    }

    public void UnlockNextRooms()
    {
        foreach (MapRoom mapRoom in GetChildren(rooms))
        {
            if (lastRoom.nextRooms.Contains(mapRoom.room))
            {
                mapRoom.SetAvailable(true);
            }
        }
    }
    public void ShowMap()
    {
        SceneManager.LoadScene("Map",LoadSceneMode.Additive);
        mainCamera.enabled = true;
    }
    public void HideMap()
    {
        gameObject.SetActive(false);

        bool mapIsActiveScene = SceneManager.GetActiveScene().name == "Map";
        if (mainCamera != null && !mapIsActiveScene)
            mainCamera.enabled = false;

        Scene mapScene = SceneManager.GetSceneByName("Map");
        if (mapScene.IsValid() && mapScene.isLoaded && SceneManager.sceneCount > 1 && SceneManager.GetActiveScene() != mapScene)
            SceneManager.UnloadSceneAsync(mapScene);
    }
    public void SpawnRoom(Room room)
    {
        MapRoom newMapRoom = Instantiate(MapRoomPrefab);
        newMapRoom.gameObject.transform.SetParent(rooms.transform);
        newMapRoom.SetRoom(room);
        newMapRoom.environment = environment;
        //Something about connecting callback functions new_map_room.selected.connect(_on_map_room_selected);
        ConnectLines(room);
        if (room.selected & room.row < floorsClimbed)
        {
            newMapRoom.ShowSelected();
        }
    }

    public void ConnectLines(Room roomToConnect)
    {
        if (roomToConnect.nextRooms.Count == 0 || roomToConnect.roomType == Room.Type.NOT_ASSIGNED)
        {
            return;
        }
        foreach (Room next in roomToConnect.nextRooms)
        {
            
            LineRenderer newMapLine = Instantiate(MapLine);
            newMapLine.SetPosition(0, roomToConnect.position);
            newMapLine.SetPosition(1, next.position);
            newMapLine.gameObject.transform.SetParent(lines.transform);
        }
    }
    public void OnMapRoomSelected(Room roomSelected)
    {
        foreach (MapRoom roommap in GetChildren(rooms))
        {
            roommap.available = false;
        }

        lastRoom = roomSelected;
        floorsClimbed = roomSelected.row + 1;

        foreach (MapRoom roommap in GetChildren(rooms))
        {
            if (roomSelected.nextRooms.Contains(roommap.room))
                roommap.SetAvailable(true);
        }
    }

    public List<MapRoom> GetChildren(GameObject parent)
    {
        List<MapRoom> children = new List<MapRoom>();
        foreach(Transform childTransform in parent.transform)
        {
            children.Add(childTransform.gameObject.GetComponent<MapRoom>());
        }
        return children;
    }
}
