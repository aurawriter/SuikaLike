using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    [SerializeField] private GameObject mapTutorial;
    [SerializeField] private GameObject combatTutorial;
    [SerializeField] private TMP_Text combatTutorialText;
    public bool combatTutorialDone = false;
    private GameObject drawButton;
    public int combatTutorialStep = 1;
    private void Awake()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Map")
        {
            if (mapTutorial != null)
                mapTutorial.SetActive(true);
            Debug.Log("Map scene loaded. Starting tutorial...");
        }
        else if (scene.name == "ForestMonster")
        {
            if (mapTutorial != null)
                mapTutorial.SetActive(false);
            if(combatTutorialDone)
            {
                return;
            }
            if (combatTutorial != null)
                combatTutorial.SetActive(true);
            Debug.Log("ForestMonster scene loaded. Starting tutorial...");
            
            drawButton = GameObject.FindWithTag("DrawButton");
            if (drawButton != null)
            {
                Button button = drawButton.GetComponent<Button>();
                if (button != null)
                {
                    button.interactable = false;
                    button.onClick.RemoveListener(NextCombatTutorialStep);
                    button.onClick.AddListener(NextCombatTutorialStep);
                }
            }
            Debug.Log(drawButton);
            HandManager handManager = FindAnyObjectByType<HandManager>();
            if (handManager != null)
            {
                handManager.LockHandNoAuto();
            }
            else
            {
                Debug.LogWarning("HandManager not found in the scene.");
            }
        }
        else
        {
            if (mapTutorial != null)
                mapTutorial.SetActive(false);
            if (combatTutorial != null)
                combatTutorial.SetActive(false);
        }
    }

    public void NextCombatTutorialStep()
    {
        if (combatTutorial == null)
            return;

        if(combatTutorialStep ==1 )
        {
        HandManager handManager = FindAnyObjectByType<HandManager>();
        if (handManager != null)
            handManager.UnlockHandTutorial();

        if (drawButton != null)
        {
            Button button = drawButton.GetComponent<Button>();
            if (button != null)
                button.interactable = true;
        }

        if (combatTutorialText != null)
            combatTutorialText.text = 
        "On your turn, you may either drag a spell card from your hand " + 
        "to the white square above the Spellframe to drop it there, " + 
        "or you may click the book icon in the bottom left to draw a new card." + 
        "Do so now to continue!";
        }
        else if(combatTutorialStep == 2)
        {
        if (combatTutorialText != null)
            combatTutorialText.text = 
            "The counters above the enemies changed!" + 
            "Whenever you play a card or push the draw button," + 
            "Your enemies will get closer to their actions - the bottom one is their damage" + 
            "The one on the top is their special action - in the case of these slimes, its adding slimeballs to your Spellframe" +
            "The icon on the right above the enemy tells you how much damage they'll do." + 
            "This increases each time they attack." +
            "(Click this panel to continue.)";
        }
        else if(combatTutorialStep == 3)
        {
            if (combatTutorialText != null)
                combatTutorialText.text =
            "When two orbs of the same Spell Type and Level touch," +
            "they will merge into a single orb of the next level and cast the spell!" + 
            "If you merge multiple times in the same turn, your spells go Critical!" +
            "Critical spells have increased effects!" + 
            "(Click this panel to continue.)";
        }
        else if(combatTutorialStep == 4)
        {
            if (combatTutorialText != null)
                combatTutorialText.text = 
            "Be careful! If any orbs reach the red line at the top, you'll Overload!" +
            "Overloading will delete all your orbs and you'll take damage for each one!" + 
            "(Click this panel to continue.)";
        }
        else if(combatTutorialStep == 5)
        {
            if (combatTutorialText != null)
                combatTutorialText.text = 
            "That's all for now! Good luck on beating these enemies!" + 
            "(Click this panel to close the tutorial.)";
        }
        else
        {
            combatTutorial.SetActive(false);
            combatTutorialDone = true;
        }
        combatTutorialStep++;
    }

}
