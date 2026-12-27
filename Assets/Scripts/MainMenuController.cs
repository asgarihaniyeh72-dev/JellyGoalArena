using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Optional Panels (Assign later)")]
    public GameObject customizePanel;
    public GameObject settingsPanel;

    [Header("Optional Scene Names")]
    public string gameSceneName = "GameScene";

    public void OnPlayClicked()
    {
        Debug.Log("[MainMenu] Play clicked -> Defaulting to Single Player setup.");
        PlayerPrefs.SetString("GameMode", "SinglePlayer");
        PlayerPrefs.Save();
        LoadGameSceneIfExists();
    }

    public void OnSinglePlayerClicked()
    {
        Debug.Log("[MainMenu] Single Player selected.");
        PlayerPrefs.SetString("GameMode", "SinglePlayer");
        PlayerPrefs.Save();
        LoadGameSceneIfExists();
    }

    public void OnTwoPlayerClicked()
    {
        Debug.Log("[MainMenu] Two Player selected.");
        PlayerPrefs.SetString("GameMode", "TwoPlayer");
        PlayerPrefs.Save();
        LoadGameSceneIfExists();
    }

    public void OnCustomizeClicked()
    {
        Debug.Log("[MainMenu] Customize clicked.");
        if (customizePanel != null)
        {
            customizePanel.SetActive(true);
            if (settingsPanel != null) settingsPanel.SetActive(false);
        }
    }

    public void OnSettingsClicked()
    {
        Debug.Log("[MainMenu] Settings clicked.");
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
            if (customizePanel != null) customizePanel.SetActive(false);
        }
    }

    public void ClosePanels()
    {
        if (customizePanel != null) customizePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    public void OnQuitClicked()
    {
        Debug.Log("[MainMenu] Quit clicked.");
        Application.Quit();
    }

    private void LoadGameSceneIfExists()
    {
        if (Application.CanStreamedLevelBeLoaded(gameSceneName))
        {
            SceneManager.LoadScene(gameSceneName);
        }
        else
        {
            Debug.LogWarning($"[MainMenu] Scene '{gameSceneName}' is not in Build Settings yet. Staying in MainMenuScene.");
        }
    }
}