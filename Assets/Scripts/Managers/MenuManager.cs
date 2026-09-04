using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using MergeMage;

public class MenuManager : MonoBehaviour
{
    public List<Deck> allClasses = new List<Deck>();
    public GameObject NewRunButton;
    public GameObject characterSelect;
    public int selectedCharacter = 0;
    public Text classText;
    public Text classDesc;
    // Start is called before the first frame update
    void Start()
    {
        Deck[] decks = Resources.LoadAll<Deck>("Decks");
        allClasses.AddRange(decks);
    }

    public void NextCharacter()
    {
        selectedCharacter = (selectedCharacter + 1) % allClasses.Count;
        classText.text = allClasses[selectedCharacter].deckName;
        classDesc.text = allClasses[selectedCharacter].deckDescription;
    }

    public void PreviousCharacter()
    {
        selectedCharacter--;
        if(selectedCharacter < 0)
        {
            selectedCharacter += allClasses.Count;
        }
        classText.text = allClasses[selectedCharacter].deckName;
        classDesc.text = allClasses[selectedCharacter].deckDescription;
    }

    public void StartGame()
    {
        PlayerPrefs.SetInt("selectedCharacter", selectedCharacter);
        SceneManager.LoadScene(1, LoadSceneMode.Single);
    }

    public void CharacterSelect()
    {
        NewRunButton.SetActive(false);
        characterSelect.SetActive(true);
    }
}
