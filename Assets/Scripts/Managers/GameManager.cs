using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

   /* private int playerHealth;
    private int playerXP;
    private int difficulty = 5;*/

    public OptionsManager OptionsManager { get; private set; }
    public AudioManager AudioManager { get; private set; }
    public DeckManager DeckManager { get; private set; }
    public PlayerManager PlayerManager { get; private set; }
    public Map MapManager { get; private set; }
    public TutorialManager TutorialManager { get; private set; }


    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeManagers();
            gameObject.AddComponent<PauseMenu>();
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (MapManager == null)
            return;

        bool isMapScene = scene.name == "Map";
        MapManager.gameObject.SetActive(isMapScene);

        if (isMapScene)
            MapManager.FindCamera();
    }

    public void ResetRun()
    {
        Time.timeScale = 1f;
        PlayerPrefs.DeleteKey("treasureRoom");
        PlayerPrefs.DeleteKey("finalBossBattle");
        PlayerPrefs.Save();
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        Instance = null;
        Destroy(gameObject);
        SceneManager.LoadScene(1, LoadSceneMode.Single);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        Instance = null;
        Destroy(gameObject);
        SceneManager.LoadScene(0, LoadSceneMode.Single);
    }

    private void InitializeManagers()
    {
        OptionsManager = GetComponentInChildren<OptionsManager>();
        AudioManager = GetComponentInChildren<AudioManager>();
        DeckManager = GetComponentInChildren<DeckManager>();
        PlayerManager = GetComponentInChildren<PlayerManager>();
        MapManager = GetComponentInChildren<Map>();
        TutorialManager = GetComponentInChildren<TutorialManager>();

        if(OptionsManager == null)
        {
            GameObject prefab = Resources.Load<GameObject>("Prefabs/OptionsManager");
            if(prefab == null)
            {
                Debug.Log($"OptionsManager prefab not found");
            }
            else
            {
                Instantiate(prefab, transform.position, Quaternion.identity, transform);
                OptionsManager = GetComponentInChildren<OptionsManager>();
            }
        }
        if (AudioManager == null)
        {
            GameObject prefab = Resources.Load<GameObject>("Prefabs/AudioManager");
            if (prefab == null)
            {
                Debug.Log($"AudioManager prefab not found");
            }
            else
            {
                Instantiate(prefab, transform.position, Quaternion.identity, transform);
                AudioManager = GetComponentInChildren<AudioManager>();
            }
        }
        if (DeckManager == null)
        {
            GameObject prefab = Resources.Load<GameObject>("Prefabs/DeckManager");
            if (prefab == null)
            {
                Debug.Log($"DeckManager prefab not found");
            }
            else
            {
                Instantiate(prefab, transform.position, Quaternion.identity, transform);
                DeckManager = GetComponentInChildren<DeckManager>();
            }
        }

        if (PlayerManager == null)
        {
            GameObject prefab = Resources.Load<GameObject>("Prefabs/PlayerManager");
            if (prefab == null)
            {
                Debug.Log($"PlayerManager prefab not found");
            }
            else
            {
                Instantiate(prefab, transform.position, Quaternion.identity, transform);
                PlayerManager = GetComponentInChildren<PlayerManager>();
            }
        }
        if (MapManager == null)
        {
            GameObject prefab = Resources.Load<GameObject>("Prefabs/MapManager");
            if (prefab == null)
            {
                Debug.Log($"MapManager prefab not found");
            }
            else
            {
                Instantiate(prefab, transform.position, Quaternion.identity, transform);
                MapManager = GetComponentInChildren<Map>();
            }
        }
        if (TutorialManager == null)
        {
            GameObject prefab = Resources.Load<GameObject>("Prefabs/TutorialManager");
            if (prefab == null)
            {
                Debug.Log($"TutorialManager prefab not found");
            }
            else
            {
                Instantiate(prefab, transform.position, Quaternion.identity, transform);
                TutorialManager = GetComponentInChildren<TutorialManager>();
            }
        }
    }

    /* public int PlayerHealth
    {
        get { return playerHealth; }
        set { playerHealth = value; }
    }

    public int PlayerXP
    {
        get { return playerXP; }
        set { playerXP = value; }
    } 

    public int Difficulty
    {
        get { return difficulty; }
        set { difficulty = value; }
    } */    
}
