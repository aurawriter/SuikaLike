using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MapRoom : MonoBehaviour
{
    public List<Sprite> icons = new List<Sprite>();


    public bool available = false;
    [System.NonSerialized] public Room room;
    public Animator animationPlayer;
    public SpriteRenderer sprite2D;
    public SpriteRenderer selectCircle;
    public SpriteRenderer background;
    private bool selectionInProgress;


    public string environment;

    /*public void Awake()
    {
        roomType = room.ToString();
    }*/

    public void SetAvailable(bool newValue)
    {
        available = newValue;

        Debug.Log("availablity is now" + available);
        if (available && animationPlayer != null)
        {
            animationPlayer.SetTrigger("Highlighted");
        }
        else if (room != null && room.selected && animationPlayer != null)
        {
            animationPlayer.SetTrigger("Reset");
        }
    }

    public void SetRoom (Room newData)
    {
        room = newData;
        gameObject.transform.position = room.position;
        if (sprite2D != null && icons != null && (int)room.roomType < icons.Count)
            sprite2D.sprite = icons[(int)room.roomType];
        if (sprite2D != null && sprite2D.sprite == null && background != null)
        {
            background.gameObject.SetActive(false);
        }
    }
    public void ShowSelected()
    {
        if (selectCircle == null)
            return;

        Color newColor = selectCircle.color;
        newColor.a = 1f;
        selectCircle.color = newColor;
    }

    public void OnInputEvent()
    {
        Debug.Log("Received Click on Maproom");
        if (!available || selectionInProgress)
        {
            return;
        }

        selectionInProgress = true;
        available = false;
        Debug.Log("It's available, play the animation");
        if (room == null)
            return;

        room.selected = true;
        ShowSelected();
        if (animationPlayer != null)
            animationPlayer.SetTrigger("Selected");
        StartCoroutine(PlaySelectionAnimation());
    }

    private IEnumerator PlaySelectionAnimation()
    {
        yield return new WaitForSeconds(0.5f);
        OnMapRoomSelected();
    }

    public void OnMapRoomSelected()
    {
        Map mapManager = FindAnyObjectByType<Map>(FindObjectsInactive.Include);
        if (mapManager != null)
        {
            mapManager.OnMapRoomSelected(room);
            mapManager.HideMap();
        }

        switch (room.roomType.ToString())
        {
            case "MONSTER":
                SceneManager.LoadScene(environment + "Monster");
                break;
            case "TREASURE":
                PlayerPrefs.SetInt("treasureRoom", 1);
                PlayerPrefs.Save();
                SceneManager.LoadScene(environment + "Camp");
                break;
            case "CAMPFIRE":
                SceneManager.LoadScene(environment + "Camp");
                break;
            case "SHOP":
                SceneManager.LoadScene(environment + "Shop");
                break;
            case "BOSS":
                PlayerPrefs.SetInt("finalBossBattle", 1);
                PlayerPrefs.Save();
                SceneManager.LoadScene(environment + "Monster");
                break;
        }
    }

}
