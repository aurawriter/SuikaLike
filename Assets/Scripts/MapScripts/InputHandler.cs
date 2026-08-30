using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{

    private Camera mainCamera;
    
    private void Awake()
    {
        mainCamera = Camera.main;
    }

    public void FindCamera()
    {
        mainCamera = Camera.main;
    }

    public void OnClick(InputAction.CallbackContext context)
    {
        if (!context.started) return;
        var rayHit = Physics2D.GetRayIntersection(mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue()));
        if (!rayHit.collider) return;

        Debug.Log(rayHit.collider.gameObject.name);

        if(rayHit.collider.gameObject.tag == "mapRoom")
        {
            Debug.Log("It's a maproom!");
            MapRoom room = rayHit.collider.gameObject.GetComponent<MapRoom>();
            if (room!=null)
            {
                Debug.Log("Found the MapRoom Component!");
               room.OnInputEvent();
            }
        }
    }
}
