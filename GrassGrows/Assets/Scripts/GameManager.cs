
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public PlayerController player;
    public BoardGrid board;

    public Animator fader;

    [Header("Timer")]
    public TextMeshProUGUI timerText;

    [Header("Sunset")]
    public float sunsetTime = 360f;
    public float sunsetFadeDuration = 6f;

    public Light2D lightAsunset;
    public Color lightAsunsetColor = new Color(1f, 0.75f, 0.5f);

    public Light2D lightBsunset;
    public Color lightBsunsetColor = new Color(1f, 0.85f, 0.65f);

    public bool Issunset { get; private set; }

    [Header("Midnight")]
    public float midnightTime = 720f;
    public float midnightFadeDuration = 6f;

    public ParticleSystem leaves;
    public ParticleSystem rain;

    public Light2D lightA;
    public Color lightAMidnightColor = new Color(0.25f, 0.3f, 0.7f);

    public Light2D lightB;
    public Color lightBMidnightColor = new Color(0.4f, 0.2f, 0.6f);

    public EnemySpawner spawner;

    public bool IsMidnight { get; private set; }

    [Header("Game Over")]
    public CanvasGroup gameOverCanvasGroup;
    public TextMeshProUGUI gameOverText;

    [Header("Game Over Timing")]
    public float initialDelay = 1f;
    public float canvasFadeDuration = 1f;
    public float textFadeDelay = 1f;
    public float textFadeDuration = 1f;

    private float elapsedTime;
    private bool timerRunning = false;
    private bool isGameOver = false;

    private Coroutine sunsetFadeCoroutine;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        StartTimer();

        if (gameOverCanvasGroup != null)
            gameOverCanvasGroup.alpha = 0f;
    }

    private void Start()
    {
        if (fader != null)
            fader.SetTrigger("FadeEnd");
    }

    private void Update()
    {
        if (timerRunning)
        {
            elapsedTime += Time.deltaTime;

            int minutes = Mathf.FloorToInt(elapsedTime / 60f);
            int seconds = Mathf.FloorToInt(elapsedTime % 60f);

            if (!Issunset && elapsedTime >= sunsetTime)
                Startsunset();

            if (!IsMidnight && elapsedTime >= midnightTime)
                StartMidnight();

            if (timerText != null)
                timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }

        if (Input.GetKeyDown(KeyCode.M))
        {
            StartMidnight();
        }
        if (Input.GetKeyDown(KeyCode.N))
        {
            Startsunset();
        }
    }

    private void Startsunset()
    {
        if (Issunset || IsMidnight)
            return;

        Issunset = true;

        elapsedTime = sunsetTime;

        PauseTimer();

        if (MusicManager.Instance != null)
            MusicManager.Instance.PlaySunsetMusic(6.5f, 0.0f);

        sunsetFadeCoroutine = StartCoroutine(FadesunsetLights());
    }

    private IEnumerator FadesunsetLights()
    {
        Color startA = lightA ? lightA.color : Color.white;
        Color startB = lightB ? lightB.color : Color.white;

        float duration = Mathf.Max(0.01f, sunsetFadeDuration);

        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            float p = Mathf.Clamp01(t / duration);

            if (lightA)
                lightA.color = Color.Lerp(startA, lightAsunsetColor, p);

            if (lightB)
                lightB.color = Color.Lerp(startB, lightBsunsetColor, p);

            yield return null;
        }

        if (lightA)
            lightA.color = lightAsunsetColor;

        if (lightB)
            lightB.color = lightBsunsetColor;

        sunsetFadeCoroutine = null;

        timerRunning = true;
    }

    private void StartMidnight()
    {
        if (IsMidnight)
            return;

        IsMidnight = true;

        // Stop an ongoing sunset transition if midnight is triggered manually.
        if (sunsetFadeCoroutine != null)
        {
            StopCoroutine(sunsetFadeCoroutine);
            sunsetFadeCoroutine = null;
        }

        elapsedTime = midnightTime;

        if (spawner)
            spawner.elapsed = midnightTime;

        PauseTimer();

        if (MusicManager.Instance != null)
            MusicManager.Instance.PlayMidnightMusic(6.5f, 0.0f);

        StartCoroutine(FadeLights());
    }

    private IEnumerator FadeLights()
    {
        Color startA = lightA ? lightA.color : Color.white;
        Color startB = lightB ? lightB.color : Color.white;

        float duration = Mathf.Max(0.01f, midnightFadeDuration);

        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            float p = Mathf.Clamp01(t / duration);

            if (lightA)
                lightA.color = Color.Lerp(startA, lightAMidnightColor, p);

            if (lightB)
                lightB.color = Color.Lerp(startB, lightBMidnightColor, p);

            yield return null;
        }

        if (rain)
            rain.Play();

        if (leaves)
        {
            var main = leaves.main;
            main.startSpeed = 7f;

            var emission = leaves.emission;
            emission.rateOverTime = 8f;
        }

        if (lightA)
            lightA.color = lightAMidnightColor;

        if (lightB)
            lightB.color = lightBMidnightColor;

        timerRunning = true;

        if (spawner)
            spawner.OnMidnight();
    }

    public void GameOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;
        StopTimer();

        if (MusicManager.Instance != null)
            MusicManager.Instance.PlayGameOverMusic(1, 0);

        StartCoroutine(GameOverSequence());
    }

    private IEnumerator GameOverSequence()
    {
        if (gameOverCanvasGroup != null)
            gameOverCanvasGroup.alpha = 0f;

        if (gameOverText != null)
        {
            Color color = gameOverText.color;
            color.a = 0f;
            gameOverText.color = color;
        }

        Coroutine canvasFader = null;

        yield return new WaitForSeconds(1f);

        if (gameOverCanvasGroup != null)
        {
            canvasFader = StartCoroutine(
                FadeCanvasGroup(
                    gameOverCanvasGroup,
                    0f,
                    1f,
                    initialDelay * 1.4f
                )
            );
        }

        yield return new WaitForSeconds(initialDelay);

        if (canvasFader != null)
            StopCoroutine(canvasFader);

        if (gameOverCanvasGroup != null)
            gameOverCanvasGroup.alpha = 1f;

        if (gameOverText != null)
        {
            Color color = gameOverText.color;
            color.a = 1f;
            gameOverText.color = color;
        }

        yield return new WaitForSeconds(textFadeDelay);

        if (gameOverText != null)
        {
            yield return StartCoroutine(
                FadeText(gameOverText, 1f, 0f, textFadeDuration)
            );
        }

        SceneManager.LoadScene(0);
    }

    private IEnumerator FadeCanvasGroup(
        CanvasGroup group,
        float startAlpha,
        float targetAlpha,
        float duration)
    {
        float timer = 0f;
        group.alpha = startAlpha;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            float progress = duration > 0f
                ? Mathf.Clamp01(timer / duration)
                : 1f;

            group.alpha = Mathf.Lerp(startAlpha, targetAlpha, progress);

            yield return null;
        }

        group.alpha = targetAlpha;
    }

    private IEnumerator FadeText(
        TextMeshProUGUI text,
        float startAlpha,
        float targetAlpha,
        float duration)
    {
        float timer = 0f;
        Color color = text.color;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            float progress = duration > 0f
                ? Mathf.Clamp01(timer / duration)
                : 1f;

            color.a = Mathf.Lerp(startAlpha, targetAlpha, progress);
            text.color = color;

            yield return null;
        }

        color.a = targetAlpha;
        text.color = color;
    }

    public void StartTimer()
    {
        elapsedTime = 0f;
        timerRunning = true;
    }

    public void StopTimer()
    {
        timerRunning = false;
    }

    public void PauseTimer()
    {
        timerRunning = false;
    }

    public void ResetTimer()
    {
        elapsedTime = 0f;

        if (timerText != null)
            timerText.text = "00:00";
    }
}
