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
    void Awake()
    {
        PlayerManager player = FindObjectOfType<PlayerManager>();
        player.FindHealthBar();
        healthRestored = (int)Mathf.Floor(player.playerHealth * .2f);
        Debug.Log("HP:" + healthRestored);
        healthText.text = "Restore " + healthRestored + " HP";
    }

    public void Rest()
    {
        FindObjectOfType<PlayerManager>().HealHealth(healthRestored);
        restButton.SetActive(false);
    }
}
