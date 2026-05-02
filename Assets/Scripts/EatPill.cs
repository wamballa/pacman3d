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
            audio.PlayOneShot(eatPill, 0.6f);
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
    public bool IsScattering()
    {
        return isScattering;
    }

}
