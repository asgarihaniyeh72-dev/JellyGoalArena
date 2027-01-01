using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene Names")]
    [SerializeField] private string lobbySceneName = "LobbyScene";

    [Header("Optional Panels")]
    [SerializeField] private GameObject creditsPanel;

    private void Start()
    {
        if (creditsPanel != null)
        {
            creditsPanel.SetActive(false);
        }
    }

    public void OnPlayClicked()
    {
        SceneManager.LoadScene(lobbySceneName);
    }

    public void OpenLobby()
    {
        SceneManager.LoadScene(lobbySceneName);
    }

    public void LoadSceneByName(string sceneName)
    {
        if (!string.IsNullOrWhiteSpace(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    public void ToggleCredits(bool isOpen)
    {
        if (creditsPanel != null)
        {
            creditsPanel.SetActive(isOpen);
        }
    }

    public void OnExitClicked()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}