using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LobbyController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject customizePanel;
    [SerializeField] private GameObject settingsPanel;

    [Header("Customize Previews & Sprites")]
    [SerializeField] private Image p1Preview;
    [SerializeField] private Image p2Preview;
    [SerializeField] private Image stadiumPreview;
    [SerializeField] private Sprite[] playerSkins;
    [SerializeField] private Sprite[] stadiumSprites;

    [Header("Settings")]
    [SerializeField] private Slider volumeSlider;

    [Header("Scene Names")]
    [SerializeField] private string gameSceneName = "GameScene";
    [SerializeField] private string mainMenuSceneName = "MainMenuScene";

    private void Start()
    {
        if (customizePanel != null) customizePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);

        AudioListener.volume = GameSessionData.MasterVolume;

        if (volumeSlider != null)
        {
            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = 1f;
            volumeSlider.value = GameSessionData.MasterVolume;
            volumeSlider.onValueChanged.RemoveAllListeners();
            volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        }

        RefreshPreviews();
    }

    public void StartSinglePlayer()
    {
        GameSessionData.SelectedMode = GameSessionData.GameMode.SinglePlayer;
        SceneManager.LoadScene(gameSceneName);
    }

    public void StartTwoPlayers()
    {
        GameSessionData.SelectedMode = GameSessionData.GameMode.TwoPlayers;
        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenCustomize()
    {
        if (customizePanel != null) customizePanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    public void OpenSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(true);
        if (customizePanel != null) customizePanel.SetActive(false);
    }

    public void ClosePanels()
    {
        if (customizePanel != null) customizePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    public void SetPlayer1Skin(int index)
    {
        GameSessionData.Player1SkinIndex = index;
        RefreshPreviews();
    }

    public void SetPlayer2Skin(int index)
    {
        GameSessionData.Player2SkinIndex = index;
        RefreshPreviews();
    }

    public void SetStadium(int index)
    {
        GameSessionData.StadiumIndex = index;
        RefreshPreviews();
    }

    public void OnVolumeChanged(float value)
    {
        GameSessionData.MasterVolume = value;
        AudioListener.volume = value;
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void RefreshPreviews()
    {
        if (p1Preview != null && playerSkins != null && playerSkins.Length > 0)
        {
            int i = Mathf.Clamp(GameSessionData.Player1SkinIndex, 0, playerSkins.Length - 1);
            p1Preview.sprite = playerSkins[i];
        }

        if (p2Preview != null && playerSkins != null && playerSkins.Length > 0)
        {
            int i = Mathf.Clamp(GameSessionData.Player2SkinIndex, 0, playerSkins.Length - 1);
            p2Preview.sprite = playerSkins[i];
        }

        if (stadiumPreview != null && stadiumSprites != null && stadiumSprites.Length > 0)
        {
            int i = Mathf.Clamp(GameSessionData.StadiumIndex, 0, stadiumSprites.Length - 1);
            stadiumPreview.sprite = stadiumSprites[i];
        }
    }
}