using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapCameraPicker : MonoBehaviour
{
    public Map MapManager;
    // Start is called before the first frame update
    void Awake()
    {
        MapManager = GameObject.FindAnyObjectByType<Map>(FindObjectsInactive.Include);
        MapManager.gameObject.SetActive(true);
        MapManager.FindCamera();
        MapManager.UnlockNextRooms();
        GameObject.FindAnyObjectByType<InputHandler>(FindObjectsInactive.Include).FindCamera();
    }
}
