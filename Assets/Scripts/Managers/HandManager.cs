using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MergeMage;

public class HandManager : MonoBehaviour
{
    public GameObject cardPrefab; //Assign card prefab in inspector
    public Transform handTransform; //Root of the hand position;
    public float fanSpread = 7.5f;

    public float cardSpacing = -100f;
    public float verticalSpacing = 100f;
    public int maxHandSize;
    public List<GameObject> cardsInHand = new List<GameObject>(); //Hold a list of the card objects in our hand

    public bool locked = false;
    public bool tutorialLocked = false;
    public BattleManager battleManager;
    private bool turnResolutionInProgress;

    public void Awake()
    {
        battleManager = FindAnyObjectByType<BattleManager>();
    }


    public void AddCardToHand(Card cardData)
    {
        Debug.Log("Add Card To Hand");
        if (cardsInHand.Count >= maxHandSize)
            return;

        //Instantiate the card
        Debug.Log("Attempting to instantiate the card");
        Debug.Log(cardPrefab);
        Debug.Log(handTransform.position);
        Debug.Log(Quaternion.identity);
        Debug.Log(handTransform);
        GameObject newCard = Instantiate(cardPrefab, handTransform.position, Quaternion.identity, handTransform);
        Debug.Log("New card made. Adding card to hand");
        cardsInHand.Add(newCard);

        //Set the CardData of the instantiated card
        Debug.Log("Setting the carddata of the card");
        newCard.GetComponent<CardDisplay>().cardData = cardData;
        newCard.GetComponent<CardDisplay>().UpdateCardDisplay();

        newCard.SetActive(!tutorialLocked && !locked);

        // Animate cards into the hand instead of having them appear instantly.
        Vector3 targetScale = newCard.transform.localScale;
        CardMovement cardMovement = newCard.GetComponent<CardMovement>();
        if (cardMovement != null)
            cardMovement.SetRestingScale(targetScale);
        newCard.transform.localScale = Vector3.zero;
        StartCoroutine(AnimateCardIntoHand(newCard, targetScale));


        UpdateHandVisuals();
    }

    private IEnumerator AnimateCardIntoHand(
        GameObject card,
        Vector3 targetScale)
    {
        const float animationDuration = 0.18f;
        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            if (card == null)
                yield break;

            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / animationDuration);
            float easedProgress = Mathf.SmoothStep(0f, 1f, progress);

            card.transform.localScale = Vector3.Lerp(
                Vector3.zero,
                targetScale,
                easedProgress
            );

            yield return null;
        }

        if (card != null)
            card.transform.localScale = targetScale;
    }

    void Update()
    {
        //UpdateHandVisuals();
    }

    public void BattleSetup(int setMaxHandSize)
    {
        maxHandSize = setMaxHandSize;
        Debug.Log("Hand size set to " + maxHandSize);
    }


    public void UpdateHandVisuals()
    {
        int cardCount = cardsInHand.Count;

        if (cardCount == 1)
        {

            cardsInHand[0].transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
            cardsInHand[0].transform.localPosition = new Vector3(0f, 0f, 0f);
            return;

        }

        for (int i = 0; i < cardCount; i++)
        {
            float rotationAngle = (fanSpread * (i - (cardCount - 1) / 2f));
            cardsInHand[i].transform.localRotation = Quaternion.Euler(0f, 0f, rotationAngle);
            float horizontalOffset = (cardSpacing * (i - (cardCount - 1) / 2f));
            float normalizedPosition = (2f * i / (cardCount - 1) - 1f); //Normalize card position between -1 and 1
            float verticalOffset = verticalSpacing * (1 - normalizedPosition * normalizedPosition);

            //set card positions
            cardsInHand[i].transform.localPosition = new Vector3(horizontalOffset, verticalOffset, 0f);
        }
    }

    public void LockHand()
    {
        if (locked)
            return;

        locked = true;
        for (int i = 0; i < cardsInHand.Count; i++)
        {
            cardsInHand[i].SetActive(false);
        }
        StartCoroutine("CardCooldown");
    }

    public void LockHandAfterDraw()
    {
        if (locked)
            return;

        locked = true;
        for (int i = 0; i < cardsInHand.Count; i++)
            cardsInHand[i].SetActive(false);
    }

    public void LockHandNoAuto()
    {
        tutorialLocked = true;
        for (int i = 0; i < cardsInHand.Count; i++)
        {
            cardsInHand[i].SetActive(false);
        }
    }
    public void UnlockHandTutorial()
    {
        tutorialLocked = false;
        for (int i = 0; i < cardsInHand.Count; i++)
        {
            GameObject card = cardsInHand[i];
            card.GetComponent<CardDisplay>().UpdateCardDisplay();
            card.SetActive(true);
            Vector3 targetScale = card.transform.localScale;
            CardMovement cardMovement = card.GetComponent<CardMovement>();
            if (cardMovement != null)
                cardMovement.SetRestingScale(targetScale);
            card.transform.localScale = Vector3.zero;
            StartCoroutine(AnimateCardIntoHand(card, targetScale));
        }
        battleManager.ShowTurnStatus("Your Turn", Color.white, 0.8f);
        UpdateHandVisuals();
    }

    public void UnlockHand()
    {
        BeginEnemyTurn();
    }

    public void BeginEnemyTurn()
    {
        if (turnResolutionInProgress || battleManager == null || battleManager.battleEnded)
            return;

        StartCoroutine(ResolveEnemyTurns());
    }

    private IEnumerator ResolveEnemyTurns()
    {
        turnResolutionInProgress = true;

        TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();
        if (tutorialManager != null && tutorialManager.combatTutorialStep == 2)
        {
            tutorialManager.NextCombatTutorialStep();
        }
        ConditionHandler.Burn(battleManager.playerManager);
        if (battleManager.battleEnded)
        {
            turnResolutionInProgress = false;
            yield break;
        }
        battleManager.DoCardEffect(battleManager.enemies);
        battleManager.ShowTurnStatus("Enemy Turn", Color.white, 0.65f);
        yield return new WaitForSeconds(0.1f);
        for (int i = 0; i < battleManager.enemies.Length; i++)
        {
            Enemy enemy = battleManager.enemies[i];
            if (enemy != null && !enemy.isDead)
            {
                enemy.AdvanceTurn();
                yield return new WaitForSeconds(0.3f);
            }
        }
        battleManager.ClearTemporaryArmor();
        bool won = CheckWin();

        if (!won && !battleManager.battleEnded)
            yield return StartCoroutine(UnlockWhenJunkSpawningIsComplete());

        turnResolutionInProgress = false;
    }

    private IEnumerator UnlockWhenJunkSpawningIsComplete()
    {
        JunkSpawner junkSpawner = FindAnyObjectByType<JunkSpawner>();
        while (junkSpawner != null && junkSpawner.HasPendingSpawns)
        {
            yield return null;
        }

        if (battleManager.battleEnded)
            yield break;

        battleManager.ShowTurnStatus("Your Turn", Color.white, 0.8f);

        for (int i = 0; i < cardsInHand.Count; i++)
        {
            cardsInHand[i].GetComponent<CardDisplay>().UpdateCardDisplay();
            cardsInHand[i].SetActive(true);
        }
        locked = false;
    }

    public IEnumerator CardCooldown()
    {
        yield return new WaitForSeconds(3);
        BeginEnemyTurn();
    }

    public void ResetCooldown()
    {
        StopCoroutine("CardCooldown");
        StartCoroutine("CardCooldown");
    }
    public bool CheckWin()
    {
        foreach (Enemy enemy in battleManager.enemies)
        {
            if (enemy.currentHealth > 0)
            {
                return false;
            }
        }
        battleManager.Win();
        return true;
    }

}
