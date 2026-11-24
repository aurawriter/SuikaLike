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
        UpdateHandVisuals();
        if (newCard.activeSelf)
        {
            Vector3 targetScale = newCard.transform.localScale;
            newCard.transform.localScale = Vector3.zero;

            StartCoroutine(AnimateCardIntoHand(newCard, targetScale)
            );
        }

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

        if(cardCount == 1)
        {

            cardsInHand[0].transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
            cardsInHand[0].transform.localPosition = new Vector3(0f, 0f, 0f);
            return;

        }

        for (int i = 0; i < cardCount; i++)
        {
            float rotationAngle = fanSpread * (i - (cardCount - 1) / 2f);

            cardsInHand[i].transform.localRotation = Quaternion.Euler(0f, 0f, rotationAngle);

            float horizontalOffset = cardSpacing * (i - (cardCount - 1) / 2f);

            float normalizedPosition = 2f * i / (cardCount - 1) - 1f;

            float verticalOffset = verticalSpacing * (1 - normalizedPosition * normalizedPosition);

            cardsInHand[i].transform.localPosition = new Vector3(horizontalOffset,verticalOffset,0f);
        }
    }

    public void LockHand()
    {
        locked = true;
        for(int i = 0;i< cardsInHand.Count; i++)
        {
            cardsInHand[i].SetActive(false);
        }
        StartCoroutine("CardCooldown");
    }
    
    public void LockHandNoAuto()
    {
        tutorialLocked = true;
        for(int i = 0;i< cardsInHand.Count; i++)
        {
            cardsInHand[i].SetActive(false);
        }
    }
    public void UnlockHandTutorial()
    {
        tutorialLocked = false;
        StartCoroutine(RevealHandWithAnimation());
    }

    public void UnlockHand()
    {
        if (turnResolutionInProgress)
            return;

        if (FindObjectOfType<TutorialManager>().combatTutorialStep == 2)
        {
            FindObjectOfType<TutorialManager>().NextCombatTutorialStep();
        }

        ConditionHandler.Burn(battleManager.playerManager);
        battleManager.DoCardEffect(battleManager.enemies);

        if (battleManager.battleEnded)
            return;

        if (CheckWin())
            return;

        BeginEnemyTurn();
    }

    private IEnumerator UnlockWhenJunkSpawningIsComplete()
    {
        JunkSpawner junkSpawner = FindObjectOfType<JunkSpawner>();

        while (junkSpawner != null && junkSpawner.HasPendingSpawns)
        {
            yield return null;
        }

        for (int i = 0; i < cardsInHand.Count; i++)
        {
            GameObject card = cardsInHand[i];

            card.GetComponent<CardDisplay>().UpdateCardDisplay();

            card.SetActive(true);
        }

        // Reapply the fan positions after activating the cards.
        UpdateHandVisuals();

        for (int i = 0; i < cardsInHand.Count; i++)
        {
            GameObject card = cardsInHand[i];

            Vector3 targetScale =card.GetComponent<CardMovement>().OriginalScale;

            card.transform.localScale = Vector3.zero;

            StartCoroutine(AnimateCardIntoHand(card, targetScale));
        }

        // Reapply positions once more after the animation starts.
        UpdateHandVisuals();

        locked = false;
    }

    public IEnumerator CardCooldown()
    {
        yield return new WaitForSeconds(3);
        UnlockHand();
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
    private IEnumerator AnimateCardIntoHand(GameObject card,Vector3 targetScale)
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

            card.transform.localScale = Vector3.Lerp(Vector3.zero,targetScale,easedProgress);

            yield return null;
        }

        if (card != null)
        {
            card.transform.localScale = targetScale;
            UpdateHandVisuals();
        }
    }
    private IEnumerator RevealHandWithAnimation()
    {
        for (int i = 0; i < cardsInHand.Count; i++)
        {
            GameObject card = cardsInHand[i];

            card.GetComponent<CardDisplay>().UpdateCardDisplay();
            card.SetActive(true);
        }

        UpdateHandVisuals();

        for (int i = 0; i < cardsInHand.Count; i++)
        {
            GameObject card = cardsInHand[i];
            Vector3 targetScale = card.GetComponent<CardMovement>().OriginalScale;

            card.transform.localScale = Vector3.zero;
            StartCoroutine(AnimateCardIntoHand(card, targetScale));
        }

        yield return new WaitForSeconds(0.18f);

        UpdateHandVisuals();
    }
    public void LockHandAfterDraw()
    {
        locked = true;

        for (int i = 0; i < cardsInHand.Count; i++)
        {
            cardsInHand[i].SetActive(false);
        }
    }
    public void BeginEnemyTurn()
    {
        battleManager.ShowTurnStatus("ENEMY TURN",new Color(1f, 0.4f, 0.3f),1f);
        if (turnResolutionInProgress)
            return;

        turnResolutionInProgress = true;
        StartCoroutine(ResolveEnemyTurns());
    }

    private IEnumerator ResolveEnemyTurns()
    {
        if (battleManager.battleEnded)
        {
            turnResolutionInProgress = false;
            yield break;
        }

        for (int i = 0; i < battleManager.enemies.Length; i++)
        {
            if (battleManager.battleEnded)
                break;

            Enemy enemy = battleManager.enemies[i];

            if (enemy != null && !enemy.isDead)
            {
                enemy.AdvanceTurn();
                yield return new WaitForSeconds(0.3f);
            }
        }

        if (!battleManager.battleEnded)
        {
            battleManager.ClearTemporaryArmor();
            CheckWin();

            if (!battleManager.battleEnded)
                yield return StartCoroutine(UnlockWhenJunkSpawningIsComplete());
        }

        turnResolutionInProgress = false;
        if (!battleManager.battleEnded)
        {
            battleManager.ShowTurnStatus("YOUR TURN",Color.white,1.2f);
        }
    }
}
