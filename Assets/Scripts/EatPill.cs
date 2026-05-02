using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class EatPill : MonoBehaviour
{
    public AudioClip eatPill;
    //public AudioClip scatter;
    public AudioSource audio;
    public float pelletPitchVariance = 0.08f;

    [Header("Score Popup")]
    public TMP_Text scorePopupPrefab;
    public Vector3 scorePopupOffset = new Vector3(0f, 36f, 0f);
    public float scorePopupDuration = 0.8f;

    public GameManager gameManager;

    float timer;
    float timerDelay = 12f;
    bool isScattering = false;

    int score;
    int remainingPills;
    public TMP_Text scoreText;

    private void Start()
    {
        score = 0;
        remainingPills =
            GameObject.FindGameObjectsWithTag("Pill").Length +
            GameObject.FindGameObjectsWithTag("PowerPill").Length;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Pill"))
        {
            score += 5;
            SetScoreText();
            PlayPelletPickup();
            Eat(other.gameObject);
        }
        if (other.CompareTag("PowerPill"))
        {
            score += 50;
            SetScoreText();
            gameManager.SetGhostsScared();
            Eat(other.gameObject);
        }
    }
    void SetScoreText()
    {
        scoreText.text = score.ToString();
    }
    void PlayPelletPickup()
    {
        if (audio == null || eatPill == null) return;

        float originalPitch = audio.pitch;
        audio.pitch = Random.Range(1f - pelletPitchVariance, 1f + pelletPitchVariance);
        audio.PlayOneShot(eatPill, 0.6f);
        audio.pitch = originalPitch;
    }
    void Eat(GameObject pill)
    {
        Destroy(pill);
        remainingPills--;
        if (remainingPills <= 0)
        {
            SceneManager.LoadScene(0);
        }
    }
    public void UpdateScore(int n)
    {
        score += n;
        SetScoreText();
    }
    public void UpdateScore(int n, Vector3 popupWorldPosition)
    {
        UpdateScore(n);
        ShowScorePopup(n, popupWorldPosition);
    }
    void ShowScorePopup(int amount, Vector3 worldPosition)
    {
        if (scoreText == null) return;

        TMP_Text popup = scorePopupPrefab != null
            ? Instantiate(scorePopupPrefab, scoreText.transform.parent)
            : Instantiate(scoreText, scoreText.transform.parent);

        popup.text = "+" + amount;
        popup.color = new Color(1f, 0.86f, 0.24f, 1f);
        popup.gameObject.SetActive(true);
        popup.rectTransform.position = GetPopupScreenPosition(worldPosition);
        StartCoroutine(AnimateScorePopup(popup));
    }
    Vector3 GetPopupScreenPosition(Vector3 worldPosition)
    {
        if (Camera.main != null)
        {
            return Camera.main.WorldToScreenPoint(worldPosition) + scorePopupOffset;
        }

        return scoreText.rectTransform.position + scorePopupOffset;
    }
    IEnumerator AnimateScorePopup(TMP_Text popup)
    {
        float elapsed = 0f;
        Vector3 startPosition = popup.rectTransform.position;
        Color startColor = popup.color;

        while (elapsed < scorePopupDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / scorePopupDuration);
            popup.rectTransform.position = startPosition + Vector3.up * Mathf.Lerp(0f, 24f, t);
            popup.color = new Color(startColor.r, startColor.g, startColor.b, 1f - t);
            yield return null;
        }

        Destroy(popup.gameObject);
    }
    public bool IsScattering()
    {
        return isScattering;
    }

}
