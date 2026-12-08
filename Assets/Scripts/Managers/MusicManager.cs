using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
public class MusicManager : MonoBehaviour
{
    private enum MusicType
    {
        Battle,
        Calm,
        Map,
        Menu
    }
    [Header("Scene Names")]
    [SerializeField] private string[] battleScenes;
    [SerializeField] private string[] calmScenes;
    [SerializeField] private string[] mapScenes;
    [SerializeField] private string[] menuScenes;
    [Header("Crossfade Settings")]
    [SerializeField] private float crossfadeDuration = 2f;
    [SerializeField] private float targetVolume = 1f;

    [SerializeField] private AudioSource sourceA;
    [SerializeField] private AudioSource sourceB;
    private AudioSource activeSource;

    private MusicType currentMusicType;
    private AudioClip currentClip;
    private Coroutine fadeCoroutine;
    private void Awake()
    {
        activeSource = sourceA;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    private void Start()
    {
        ChangeMusicForScene(SceneManager.GetActiveScene().name);
    }
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ChangeMusicForScene(scene.name);
    }
    private void ChangeMusicForScene(string sceneName)
    {
        MusicType newMusicType = GetMusicType(sceneName);

        if (newMusicType == currentMusicType && (sourceA.isPlaying || sourceB.isPlaying))
            return;
        currentMusicType = newMusicType;
        string folderPath = $"Music/{newMusicType}";
        AudioClip[] clips = Resources.LoadAll<AudioClip>(folderPath);

        if(clips.Length == 0)
        {
            Debug.LogWarning($"No audio clips found in folder: {folderPath}");
            return;
        }
        AudioClip nextClip = GetRandomClip(clips);
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(CrossfadeTo(nextClip));
    }
    private MusicType GetMusicType(string sceneName)
    {
        if (ContainsScene(battleScenes, sceneName))
            return MusicType.Battle;
        if (ContainsScene(calmScenes, sceneName))
            return MusicType.Calm;
        if (ContainsScene(mapScenes, sceneName))
            return MusicType.Map;
        if (ContainsScene(menuScenes, sceneName))
            return MusicType.Menu;
        return MusicType.Calm; // Default to Calm   
    }
    private bool ContainsScene(string[] scenes, string sceneName)
    {
        foreach (string scene in scenes)
        {
            if (scene == sceneName)
                return true;
        }
        return false;
    }
    private AudioClip GetRandomClip(AudioClip[] clips)
    {
        if (clips.Length == 1)
            return clips[0];
        AudioClip selectedClip;
        do
        {
            selectedClip = clips[Random.Range(0, clips.Length)];
        }
        while (selectedClip == currentClip);
        return selectedClip;
    }
    private IEnumerator CrossfadeTo(AudioClip newClip)
    {
        AudioSource incomingSource = (activeSource == sourceA) ? sourceB : sourceA;

        AudioSource outgoingSource = activeSource;

        incomingSource.clip = newClip; 
        incomingSource.volume = 0f;
        incomingSource.Play();

        float elapsedTime = 0f;

        while (elapsedTime< crossfadeDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;

            float percentage = elapsedTime / crossfadeDuration;

            incomingSource.volume = Mathf.Lerp(0f, targetVolume, percentage);
            outgoingSource.volume = Mathf.Lerp(targetVolume, 0f, percentage);

            yield return null;
        }
        incomingSource.volume = targetVolume;
        outgoingSource.volume = 0f;
        outgoingSource.Stop();

        activeSource = incomingSource;
        currentClip = newClip;
    }

}
