using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultsScreenManager : MonoBehaviour
{
    public int goldReward;
    public GameObject goldRewardButton;
    public GameObject spellRewardButton;
    public GameObject spellsScreen;

    public void GoldRewardButton()
    {
        PlayerManager playerManager = FindObjectOfType<PlayerManager>();
        BattleManager battleManager = FindObjectOfType<BattleManager>();
        playerManager.AddGold(battleManager.totalGoldReward);
        goldReward = battleManager.totalGoldReward;
        goldRewardButton.SetActive(false);
    }

    public void ContinueButton()
    {
        SceneManager.LoadScene(1);
    }
    public void QuitButton()
    {
        SceneManager.LoadScene(0);
        Destroy(FindObjectOfType<GameManager>().gameObject);
    }
    public void SpellsButton()
    {
        spellsScreen.SetActive(true);
        spellRewardButton.SetActive(false);
    }
}
