using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class MapRoom : MonoBehaviour
{
    public List<Sprite> icons = new List<Sprite>();


    public bool available = false;
    public Room room;
    public Animator animationPlayer;
    public SpriteRenderer sprite2D;
    public SpriteRenderer selectCircle;
    public SpriteRenderer background;


    public string environment;

    /*public void Awake()
    {
        roomType = room.ToString();
    }*/

    public void SetAvailable(bool newValue)
    {
        available = newValue;

        Debug.Log("availablity is now" + available);
        if (available)
        {
            animationPlayer.SetTrigger("Highlighted");
        }
        else if (room.selected)
        {
            animationPlayer.SetTrigger("Reset");
        }
    }

    public void SetRoom (Room newData)
    {
        room = newData;
        gameObject.transform.position = room.position;
        sprite2D.sprite = icons[(int)room.roomType];
        if(sprite2D.sprite ==null)
        {
            background.gameObject.SetActive(false);
        }
    }
    public void ShowSelected()
    {
        Color newColor = selectCircle.color;
        newColor.a = 1f;
        selectCircle.color = newColor;
    }

    public void OnInputEvent()
    {
        Debug.Log("Received Click on Maproom");

        if (!available)
            return;

        available = false;
        room.selected = true;

        StartCoroutine(PlaySelectionAnimation());
    }
    private IEnumerator PlaySelectionAnimation()
    {
        Debug.Log("It's available, play the animation");

        animationPlayer.SetTrigger("Selected");

        // Adjust this to match the animation length.
        yield return new WaitForSeconds(3f);

        OnMapRoomSelected();
    }

    public void OnMapRoomSelected()
    {
        GameObject.FindObjectOfType<Map>().OnMapRoomSelected(room);
        switch (room.roomType.ToString())
        {
            case "MONSTER":
                SceneManager.LoadScene(environment + "Monster");
                break;
            case "TREASURE":
                break;
            case "CAMPFIRE":
                SceneManager.LoadScene(environment + "Camp");
                break;
            case "SHOP":
                SceneManager.LoadScene(environment + "Shop");
                break;
            case "BOSS":
                break;
        }
    }

}
