using System.Collections.Generic;
using UnityEngine;

public class TreasureManager : MonoBehaviour
{
    [SerializeField] private GameObject treasurePanel;
    [SerializeField] private Transform treasureCardContainer;
    [SerializeField] private TreasureCard treasureCardPrefab;

    private readonly List<DeckManager.TreasureBuff> options = new List<DeckManager.TreasureBuff>();
    private bool initialized;

    public void ShowTreasure()
    {
        if (initialized)
            return;

        initialized = true;
        options.Clear();

        List<DeckManager.TreasureBuff> pool = new List<DeckManager.TreasureBuff>
        {
            DeckManager.TreasureBuff.StartingArmor,
            DeckManager.TreasureBuff.MaxHealth,
            DeckManager.TreasureBuff.StartingHand,
            DeckManager.TreasureBuff.SpellDamage,
            DeckManager.TreasureBuff.BattleGold
        };

        while (options.Count < 3)
        {
            int index = Random.Range(0, pool.Count);
            options.Add(pool[index]);
            pool.RemoveAt(index);
        }

        if (treasurePanel != null)
            treasurePanel.SetActive(true);

        if (treasureCardContainer == null || treasureCardPrefab == null)
            return;

        foreach (DeckManager.TreasureBuff option in options)
        {
            TreasureCard card = Instantiate(treasureCardPrefab, treasureCardContainer);
            card.Setup(option, this, GetBuffName(option), GetBuffDescription(option));
        }
    }

    public void ChooseBuff(DeckManager.TreasureBuff buff)
    {
        DeckManager deckManager = GameManager.Instance != null ? GameManager.Instance.DeckManager : FindAnyObjectByType<DeckManager>();
        PlayerManager player = FindAnyObjectByType<PlayerManager>();
        deckManager?.ApplyTreasureBuff(buff, player);

        PlayerPrefs.SetInt("treasureRoom", 0);
        PlayerPrefs.Save();

        if (treasurePanel != null)
            treasurePanel.SetActive(false);
    }

    private string GetBuffName(DeckManager.TreasureBuff buff)
    {
        switch (buff)
        {
            case DeckManager.TreasureBuff.StartingArmor: return "Reinforced Spellbook";
            case DeckManager.TreasureBuff.MaxHealth: return "Vitality";
            case DeckManager.TreasureBuff.StartingHand: return "Expanded Grimoire";
            case DeckManager.TreasureBuff.SpellDamage: return "Arcane Focus";
            default: return "Hidden Purse";
        }
    }

    private string GetBuffDescription(DeckManager.TreasureBuff buff)
    {
        switch (buff)
        {
            case DeckManager.TreasureBuff.StartingArmor: return "Start each battle with 5 armor.";
            case DeckManager.TreasureBuff.MaxHealth: return "Increase maximum health by 20.";
            case DeckManager.TreasureBuff.StartingHand: return "Draw 1 additional starting card.";
            case DeckManager.TreasureBuff.SpellDamage: return "Deal 1 additional spell damage.";
            default: return "Gain 10 additional gold after battles.";
        }
    }
}
