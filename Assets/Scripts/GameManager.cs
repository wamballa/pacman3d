using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

// https://gameinternals.com/understanding-pac-man-ghost-behavior#:~:text=The%20purpose%20of%20the%20game%20is%20very%20simple,four%20ghosts%20that%20pursue%20Pac-Man%20through%20the%20maze.

public class GameManager : MonoBehaviour
{

    public AudioSource audio;
    public AudioClip gameStartMusic;
    public AudioClip scatter;
    public AudioClip backgroundMusic;

    [Header("Round Polish")]
    public TMP_Text countdownText;
    public float startCountdownSeconds = 3f;
    public float deathPauseSeconds = 1.25f;

    // Reference variables
    public Ghost pinky;
    public Ghost blinky;
    public Ghost inky;
    public Ghost clyde;

    [Header("Ghost Release Timing")]
    public float blinkyReleaseDelay = 0f;
    public float pinkyReleaseDelay = 3f;
    public float inkyReleaseDelay = 7f;
    public float clydeReleaseDelay = 12f;

    Coroutine ghostReleaseRoutine;
    // Targets
    [HideInInspector] public Vector3 pinkyTargetPos;
    [HideInInspector] public Vector3 inkyTargetPos;
    bool hasPinkyTarget;
    bool hasInkyTarget;

    float timer;
    float timerDelay;

    List<int> timers = new List<int>();
    int timerIndex = 0;
    bool timerRunning = false;

    float ghostScaredTimer;
    float ghostScaredDelayer = 10f;

    bool areGhostsScared = false;
    bool areGhostsChasing = true;

    // Player hit stuff
    public PlayerController playerController;
    int lives = 3;
    public GameObject[] lifeImage;
    bool playerWasHit;
    bool roundIsStarting;
    bool deathPauseActive;

    public void PlayerHit()
    {
        if (playerWasHit) return;

        playerWasHit = true;
        deathPauseActive = true;
        lives--;
        if (lives > 0)
        {
            // remove lives
            lifeImage[lives].SetActive(false);

            StartCoroutine(ResetPlayer());
        }
        else
        {
            StartCoroutine(GotoMenuScene());
        }

    }
    IEnumerator ResetPlayer()
    {
        yield return new WaitForSeconds(deathPauseSeconds);
        deathPauseActive = false;
        playerController.ResetPlayer();
        StartCoroutine(StartRound());
    }
    public bool PlayerWasHit()
    {
        return playerWasHit;
    }
    public bool IsRoundMovementPaused()
    {
        return playerWasHit || roundIsStarting || deathPauseActive;
    }
    IEnumerator GotoMenuScene()
    {
        yield return new WaitForSeconds(deathPauseSeconds);
        SceneManager.LoadScene(0);
    }
    public void SetGhostsScared()
    {
        areGhostsScared = true;
        ghostScaredTimer = Time.time + ghostScaredDelayer;
        audio.clip = scatter;
        audio.loop = true;
        audio.Play();
        SetScatterMode("scared", false);
    }
    public bool GetGhostsScared()
    {
        return areGhostsScared;
    }

    // Start is called before the first frame update
    void Start()
    {
        timers.Add(7);
        timers.Add(20);
        timers.Add(7);
        timers.Add(20);
        timers.Add(5);
        timers.Add(20);
        timers.Add(5);
        timers.Add(20);
        timers.Add(5);

        //timers.Add(1);
        //timers.Add(1);
        //timers.Add(1);
        //timers.Add(1);
        //timers.Add(1);
        //timers.Add(1);
        //timers.Add(1);
        //timers.Add(1);
        //timers.Add(1);

        StartCoroutine(StartRound());
    }

    // Update is called once per frame
    void Update()
    {
        if (IsRoundMovementPaused()) return;

        if (!areGhostsScared)
        {
            // Timers
            if (timerIndex < timers.Count - 1)
            {
                if (!timerRunning)
                {
                    timerDelay = timers[timerIndex];
                    timer = Time.time + timerDelay;
                    timerRunning = true;
                }
                else
                {
                    if (timer < Time.time)
                    {
                        timerIndex++;
                        print(timerIndex);
                        areGhostsChasing = !areGhostsChasing;
                        SetScatterMode("normal", areGhostsChasing);
                        timerRunning = false;
                    }
                }
            }
        }
        else
        {
            if (ghostScaredTimer < Time.time)
            {
                areGhostsScared = false;
                audio.loop = false;
                SetScatterMode("normal", true);
            }
        }

    }

    public void SetScatterMode(string mode, bool isChasing)
    {
        //if (pinky != null) pinky.ToggleGhostMode(mode);
        //if (inky != null) inky.ToggleGhostMode(mode);
        //if (blinky != null) blinky.ToggleGhostMode(mode);
        //if (clyde != null) clyde.ToggleGhostMode(mode);
        if (pinky != null) pinky.SetMode(mode, isChasing);
        if (inky != null) inky.SetMode(mode, isChasing);
        if (blinky != null) blinky.SetMode(mode, isChasing);
        if (clyde != null) clyde.SetMode(mode, isChasing);
    }

    void BeginGhostReleaseSchedule()
    {
        if (ghostReleaseRoutine != null)
        {
            StopCoroutine(ghostReleaseRoutine);
        }

        HoldGhostsAtHome();
        ghostReleaseRoutine = StartCoroutine(ReleaseGhostsFromHome());
    }

    IEnumerator StartRound()
    {
        roundIsStarting = true;
        playerWasHit = false;
        HoldGhostsAtHome();

        int countdown = Mathf.CeilToInt(Mathf.Max(0f, startCountdownSeconds));
        while (countdown > 0)
        {
            SetCountdownText(countdown.ToString());
            yield return new WaitForSeconds(1f);
            countdown--;
        }

        SetCountdownText("GO");
        audio.PlayOneShot(gameStartMusic, 0.6f);
        yield return new WaitForSeconds(0.5f);
        SetCountdownText("");

        roundIsStarting = false;
        BeginGhostReleaseSchedule();
    }

    void SetCountdownText(string message)
    {
        if (countdownText == null)
        {
            CreateCountdownText();
        }

        if (countdownText == null) return;

        countdownText.text = message;
        countdownText.gameObject.SetActive(!string.IsNullOrEmpty(message));
    }

    void CreateCountdownText()
    {
        GameObject canvasObject = new GameObject("RoundCountdownCanvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        canvasObject.AddComponent<CanvasScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject textObject = new GameObject("RoundCountdownText");
        textObject.transform.SetParent(canvasObject.transform, false);

        TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
        text.alignment = TextAlignmentOptions.Center;
        text.color = new Color(1f, 0.86f, 0.24f, 1f);
        text.fontSize = 96f;

        RectTransform rectTransform = text.rectTransform;
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = Vector2.zero;
        rectTransform.sizeDelta = new Vector2(320f, 140f);

        countdownText = text;
    }

    void HoldGhostsAtHome()
    {
        if (blinky != null) blinky.HoldAtHome();
        if (pinky != null) pinky.HoldAtHome();
        if (inky != null) inky.HoldAtHome();
        if (clyde != null) clyde.HoldAtHome();
    }

    IEnumerator ReleaseGhostsFromHome()
    {
        yield return ReleaseGhostAfterDelay(blinky, blinkyReleaseDelay);
        yield return ReleaseGhostAfterDelay(pinky, Mathf.Max(0f, pinkyReleaseDelay - blinkyReleaseDelay));
        yield return ReleaseGhostAfterDelay(inky, Mathf.Max(0f, inkyReleaseDelay - pinkyReleaseDelay));
        yield return ReleaseGhostAfterDelay(clyde, Mathf.Max(0f, clydeReleaseDelay - inkyReleaseDelay));
        ghostReleaseRoutine = null;
    }

    IEnumerator ReleaseGhostAfterDelay(Ghost ghost, float delay)
    {
        float clampedDelay = Mathf.Max(0f, delay);
        if (clampedDelay > 0f)
        {
            yield return new WaitForSeconds(clampedDelay);
        }

        if (ghost != null)
        {
            ghost.ReleaseFromHome();
        }
    }



    public void SetPinkyTarget(Vector3 targetPos)
    {
        pinkyTargetPos = targetPos;
        hasPinkyTarget = true;
        //print("pinky target = " + pinkyTarget);
    }
    public bool TryGetPinkyTarget(out Vector3 targetPos)
    {
        targetPos = pinkyTargetPos;
        return hasPinkyTarget;
    }
    public void SetInkyTarget(Vector3 targetPos)
    {
        inkyTargetPos = targetPos;
        hasInkyTarget = true;
        //print("inky target = " + inkyTarget);
    }
    public bool TryGetInkyTarget(out Vector3 targetPos)
    {
        targetPos = inkyTargetPos;
        return hasInkyTarget;
    }

}
