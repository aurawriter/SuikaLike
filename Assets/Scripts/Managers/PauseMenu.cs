using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    private bool isOpen;

    private void Update()
    {
        if (SceneManager.GetActiveScene().name == "MainMenu")
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            isOpen = !isOpen;
            Time.timeScale = isOpen ? 0f : 1f;
        }
    }

    private void OnGUI()
    {
        if (!isOpen)
            return;

        float width = 360f;
        float height = 250f;
        Rect window = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
        GUI.ModalWindow(9876, window, DrawWindow, "PAUSED");
    }

    private void DrawWindow(int windowId)
    {
        GUILayout.Space(20f);

        if (GUILayout.Button("Resume", GUILayout.Height(45f)))
            Close();

        if (GUILayout.Button("Restart Run", GUILayout.Height(45f)))
            RestartRun();

        if (GUILayout.Button("Return to Main Menu", GUILayout.Height(45f)))
            ReturnToMainMenu();

        GUI.DragWindow();
    }

    private void Close()
    {
        isOpen = false;
        Time.timeScale = 1f;
    }

    private void RestartRun()
    {
        Time.timeScale = 1f;
        GameManager.Instance?.ResetRun();
    }

    private void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        GameManager.Instance?.ReturnToMainMenu();
    }
}
