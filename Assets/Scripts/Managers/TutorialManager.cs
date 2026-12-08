using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    private enum CombatTutorialStep
    {
        Health,
        Card,
        CardDrop,
        Merge,
        Casting,
        Enemy,
        Win,
        Complete
    }

    [Header("Map Tutorial")]
    [SerializeField] private GameObject mapTutorial;

    [Header("Combat Tutorial")]
    [SerializeField] private GameObject healthPanel;
    [SerializeField] private GameObject cardPanel;
    [SerializeField] private GameObject cardDropPanel;
    [SerializeField] private GameObject mergePanel;
    [SerializeField] private GameObject castingPanel;
    [SerializeField] private GameObject enemyPanel;
    [SerializeField] private GameObject winPanel;
    
    public bool combatTutorialDone = false;
    public int combatTutorialStep = 0;

    private CombatTutorialStep currentStep;
    private GameObject drawButton;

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
             return;
        }

        if (scene.name != "ForestMonster")
        {
            if (mapTutorial != null)
                mapTutorial.SetActive(false);
            return;
        }

        if (mapTutorial != null)
            mapTutorial.SetActive(false);

        if (combatTutorialDone)
        {
            return;
        }

        StartCombatTutorial();
    }

    private void StartCombatTutorial()
    {
        HideAllCombatPanels();

        drawButton = GameObject.FindWithTag("DrawButton");

        if (drawButton != null)
        {
            Button button = drawButton.GetComponent<Button>();

            if (button != null)
                button.interactable = false;
        }

        HandManager handManager = FindAnyObjectByType<HandManager>();

        if (handManager != null)
            handManager.LockHandNoAuto();

        ShowCombatStep(CombatTutorialStep.Health);
    }

    private void ShowCombatStep(CombatTutorialStep step)
    {
        currentStep = step;
        combatTutorialStep = (int)step;

        HideAllCombatPanels();

        GameObject panel = GetPanelForStep(step);

        if (panel != null)
            panel.SetActive(true);

        bool requiresClick =
            step == CombatTutorialStep.Health ||
            step == CombatTutorialStep.Card ||
            step == CombatTutorialStep.Merge ||
            step == CombatTutorialStep.Casting ||
            step == CombatTutorialStep.Enemy ||
            step == CombatTutorialStep.Win;

    }

    private GameObject GetPanelForStep(CombatTutorialStep step)
    {
        switch (step)
        {
            case CombatTutorialStep.Health:
                return healthPanel;

            case CombatTutorialStep.Card:
                return cardPanel;

            case CombatTutorialStep.CardDrop:
                return cardDropPanel;

            case CombatTutorialStep.Merge:
                return mergePanel;

            case CombatTutorialStep.Casting:
                return castingPanel;

            case CombatTutorialStep.Enemy:
                return enemyPanel;

            case CombatTutorialStep.Win:
                return winPanel;

            default:
                return null;
        }
    }

    private void HideAllCombatPanels()
    {
        if (healthPanel != null)
            healthPanel.SetActive(false);

        if (cardPanel != null)
            cardPanel.SetActive(false);

        if (cardDropPanel != null)
            cardDropPanel.SetActive(false);

        if (mergePanel != null)
            mergePanel.SetActive(false);

        if (castingPanel != null)
            castingPanel.SetActive(false);

        if (enemyPanel != null)
            enemyPanel.SetActive(false);

        if (winPanel != null)
            winPanel.SetActive(false);
    }

    public void ContinueCombatTutorial()
    {
        switch (currentStep)
        {
            case CombatTutorialStep.Health:
                UnlockCardsForTutorial();
                SetDrawButtonInteractable(true);
                ShowCombatStep(CombatTutorialStep.Card);
                break;

            case CombatTutorialStep.Card:
                ShowCombatStep(CombatTutorialStep.CardDrop);
                break;

            case CombatTutorialStep.Win:
                CompleteCombatTutorial();
                break;
        }
    }

    private void UnlockCardsForTutorial()
    {
        HandManager handManager = FindAnyObjectByType<HandManager>();

        if (handManager != null)
            handManager.UnlockHandTutorial();
    }

    private void CompleteCombatTutorial()
    {
        HideAllCombatPanels();

        SetDrawButtonInteractable(true);

        combatTutorialDone = true;
        currentStep = CombatTutorialStep.Complete;
        combatTutorialStep = (int)currentStep;
    }
    public void NotifyCardDropped()
    {
        if (currentStep == CombatTutorialStep.CardDrop)
            ShowCombatStep(CombatTutorialStep.Merge);
    }

    public void NotifyMergeOccurred()
    {
        if (currentStep == CombatTutorialStep.Merge)
            ShowCombatStep(CombatTutorialStep.Casting);
    }

    public void NotifySpellCast()
    {
        if (currentStep == CombatTutorialStep.Casting)
            ShowCombatStep(CombatTutorialStep.Enemy);
    }

    public void NotifyEnemyAttacked()
    {
        if (currentStep == CombatTutorialStep.Enemy)
            ShowCombatStep(CombatTutorialStep.Win);
    }
    private void SetDrawButtonInteractable(bool interactable)
    {
        if (drawButton == null)
            return;

        Button button = drawButton.GetComponent<Button>();

        if (button != null)
            button.interactable = interactable;
    }
}