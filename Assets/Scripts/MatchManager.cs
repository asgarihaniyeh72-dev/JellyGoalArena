using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MatchManager : MonoBehaviour
{
    [Header("Texts Inside HudPanel")]
    [SerializeField] private TMP_Text p1ScoreText;
    [SerializeField] private TMP_Text p2ScoreText;
    [SerializeField] private TMP_Text timerText;

    [Header("BtnPause")]
    [SerializeField] private Image btnPauseImage;
    [SerializeField] private Sprite pauseSprite;
    [SerializeField] private Sprite resumeSprite;

    [Header("Banners & Effect")]
    [SerializeField] private GameObject goalBanner;
    [SerializeField] private GameObject loseBanner;
    [SerializeField] private GameObject goalBurstEffect;
    [SerializeField] private float goalResetDelay = 1.5f;

    [Header("Match Settings")]
    [SerializeField] private float matchDuration = 90f;
    [SerializeField] private string lobbySceneName = "LobbyScene";

    [Header("Reset Positions After Goal")]
    [SerializeField] private Transform ballTransform;
    [SerializeField] private Transform player1Transform;
    [SerializeField] private Transform player2Transform;
    [SerializeField] private bool useCustomSpawnPositions = false;
    [SerializeField] private Vector3 ballSpawnPos = Vector3.zero;
    [SerializeField] private Vector3 p1SpawnPos = new Vector3(-4f, -1f, 0f);
    [SerializeField] private Vector3 p2SpawnPos = new Vector3(4f, -1f, 0f);

    private Vector3 ballStartPos;
    private Vector3 p1StartPos;
    private Vector3 p2StartPos;

    private int p1Score;
    private int p2Score;
    private float remainingTime;
    private bool isPaused;
    private bool isMatchEnded;
    private bool isGoalCelebrating;
    private Coroutine goalRoutine;

    private void Start()
    {
        Time.timeScale = 1f;
        remainingTime = matchDuration;

        if (ballTransform != null)
            ballStartPos = useCustomSpawnPositions ? ballSpawnPos : ballTransform.position;
        if (player1Transform != null)
            p1StartPos = useCustomSpawnPositions ? p1SpawnPos : player1Transform.position;
        if (player2Transform != null)
            p2StartPos = useCustomSpawnPositions ? p2SpawnPos : player2Transform.position;

        if (goalBanner != null) goalBanner.SetActive(false);
        if (loseBanner != null) loseBanner.SetActive(false);
        if (goalBurstEffect != null) goalBurstEffect.SetActive(false);

        UpdateScoreUI();
        UpdateTimerUI();
        UpdatePauseIcon();
    }

    private void Update()
    {
        if (isMatchEnded || isPaused || isGoalCelebrating) return;

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            EndMatch();
        }

        UpdateTimerUI();
    }

    public void TogglePause()
    {
        if (isMatchEnded) return;

        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        UpdatePauseIcon();
    }

    private void UpdatePauseIcon()
    {
        if (btnPauseImage == null) return;
        btnPauseImage.sprite = isPaused && resumeSprite != null ? resumeSprite : pauseSprite;
    }

    public void AddPlayer1Goal()
    {
        if (isMatchEnded || isGoalCelebrating) return;
        p1Score++;
        UpdateScoreUI();
        StartGoalSequence();
    }

    public void AddPlayer2Goal()
    {
        if (isMatchEnded || isGoalCelebrating) return;
        p2Score++;
        UpdateScoreUI();
        StartGoalSequence();
    }

    private void StartGoalSequence()
    {
        if (goalRoutine != null) StopCoroutine(goalRoutine);
        goalRoutine = StartCoroutine(GoalSequenceRoutine());
    }

    private IEnumerator GoalSequenceRoutine()
    {
        isGoalCelebrating = true;

        if (goalBanner != null) goalBanner.SetActive(true);
        if (goalBurstEffect != null) goalBurstEffect.SetActive(true);

        // توقف موقت فیزیک در زمان نمایش بنر گل
        SetBodiesSimulated(false);

        yield return new WaitForSecondsRealtime(goalResetDelay);

    

    // برگرداندن توپ به وسط و بازیکن‌ها به جای شروع
        ResetPositions();

        if (goalBanner != null) goalBanner.SetActive(false);
        if (goalBurstEffect != null) goalBurstEffect.SetActive(false);

        SetBodiesSimulated(true);
        isGoalCelebrating = false;
    }

    private void SetBodiesSimulated(bool simulated)
    {
        SetBodyState(ballTransform, simulated);
        SetBodyState(player1Transform, simulated);
        SetBodyState(player2Transform, simulated);
    }

    private void SetBodyState(Transform target, bool simulated)
    {
        if (target == null) return;
        Rigidbody2D rb = target.GetComponent<Rigidbody2D>();
        if (rb == null) return;

#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector2.zero;
#else
        rb.velocity = Vector2.zero;
#endif
        rb.angularVelocity = 0f;
        rb.simulated = simulated;
    }

    private void ResetPositions()
    {
        ResetObject(ballTransform, ballStartPos);
        ResetObject(player1Transform, p1StartPos);
        ResetObject(player2Transform, p2StartPos);
    }

    private void ResetObject(Transform target, Vector3 startPos)
    {
        if (target == null) return;

        target.position = startPos;

        Rigidbody2D rb = target.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector2.zero;
#else
            rb.velocity = Vector2.zero;
#endif
            rb.angularVelocity = 0f;
        }
    }

    private void EndMatch()
    {
        isMatchEnded = true;
        isPaused = false;
        isGoalCelebrating = false;
        Time.timeScale = 0f;

        if (goalRoutine != null) StopCoroutine(goalRoutine);
        if (goalBurstEffect != null) goalBurstEffect.SetActive(false);

        bool p1Won = p1Score > p2Score;
        bool p1Lost = p2Score > p1Score;

        if (goalBanner != null) goalBanner.SetActive(p1Won);
        if (loseBanner != null) loseBanner.SetActive(p1Lost);
    }

    public void QuitToLobby()
    {
        Time.timeScale = 1f;
        isPaused = false;
        isGoalCelebrating = false;
        SceneManager.LoadScene(lobbySceneName);
    }

    private void UpdateScoreUI()
    {
        if (p1ScoreText != null) p1ScoreText.text = p1Score.ToString();
        if (p2ScoreText != null) p2ScoreText.text = p2Score.ToString();
    }

    private void UpdateTimerUI()
    {
        if (timerText == null) return;
        int totalSeconds = Mathf.CeilToInt(remainingTime);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        timerText.text = $"{minutes:00}:{seconds:00}";
    }
}