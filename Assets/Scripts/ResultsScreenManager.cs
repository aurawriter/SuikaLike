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
        PlayerManager playerManager = FindAnyObjectByType<PlayerManager>();
        BattleManager battleManager = FindAnyObjectByType<BattleManager>();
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
        Destroy(FindAnyObjectByType<GameManager>().gameObject);
    }
    public void SpellsButton()
    {
        spellsScreen.SetActive(true);
        spellRewardButton.SetActive(false);
    }
}
