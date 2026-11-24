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

        for (int i = 0;i < cardCount; i++)
        {
            float rotationAngle = (fanSpread * (i - (cardCount - 1) / 2f));
            cardsInHand[i].transform.localRotation = Quaternion.Euler(0f,0f,rotationAngle);
            float horizontalOffset = (cardSpacing * (i - (cardCount - 1) / 2f));
            float normalizedPosition = (2f * i / (cardCount - 1) - 1f); //Normalize card position between -1 and 1
            float verticalOffset = verticalSpacing * (1 - normalizedPosition * normalizedPosition);

            //set card positions
            cardsInHand[i].transform.localPosition = new Vector3(horizontalOffset, verticalOffset, 0f);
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
        for (int i = 0; i < cardsInHand.Count; i++)
        {
            cardsInHand[i].GetComponent<CardDisplay>().UpdateCardDisplay();
            cardsInHand[i].SetActive(true);
        }
    }

    public void UnlockHand()
    {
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
        foreach (Enemy enemy in battleManager.enemies)
        {
            enemy.AdvanceTurn();
        }
        battleManager.ClearTemporaryArmor();
        CheckWin();

        StartCoroutine(UnlockWhenJunkSpawningIsComplete());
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
            cardsInHand[i].GetComponent<CardDisplay>().UpdateCardDisplay();
            cardsInHand[i].SetActive(true);
        }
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

}
