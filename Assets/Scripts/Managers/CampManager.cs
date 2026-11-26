using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CampManager : MonoBehaviour
{
    public TextMeshProUGUI healthText;
    public int healthRestored;
    public GameObject restButton;
    [SerializeField] private TreasureManager treasureManager;
    void Awake()
    {
        GameObject mapManager = GameObject.FindWithTag("MapManager");
        if (mapManager != null)
            mapManager.SetActive(false);

        bool isTreasureRoom = PlayerPrefs.GetInt("treasureRoom", 0) == 1;

        if (treasureManager == null)
            treasureManager = GetComponent<TreasureManager>();

        if (isTreasureRoom)
        {
            if (restButton != null)
                restButton.SetActive(false);
            if (healthText != null)
                healthText.gameObject.SetActive(false);

            if (treasureManager != null)
                treasureManager.ShowTreasure();
        }
        else if (treasureManager != null)
        {
            treasureManager.enabled = false;
        }

        PlayerManager player = FindAnyObjectByType<PlayerManager>();
        if (player == null)
            return;

        player.FindHealthBar();
        player.FindGoldCounter();
        healthRestored = (int)Mathf.Floor(player.playerHealth * .2f);
        Debug.Log("HP:" + healthRestored);
        if (healthText != null)
            healthText.text = "Restore " + healthRestored + " HP";
    }

    public void Rest()
    {
        FindAnyObjectByType<PlayerManager>().HealHealth(healthRestored);
        restButton.SetActive(false);
    }
}
