using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerCollisionWithGhost : MonoBehaviour
{
    public AudioSource audio;
    public AudioClip eatGhost;
    public AudioClip playerDie;
    // Start is called before the first frame update
    public EatPill eatPill;

    GameManager gameManager;

    private void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        if (gameManager == null) print("ERROR: no game manager");
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Ghost")
        {
            //if (eatPill.IsScattering())
            if (gameManager.GetGhostsScared())
            {
                audio.PlayOneShot(eatGhost, .6f);
                Ghost ghostScript = other.GetComponent<Ghost>();
                if (ghostScript != null)
                {
                    ghostScript.Reset();
                    gameObject.GetComponent<EatPill>().UpdateScore(100, other.transform.position);
                }
            }
            else
            {
                if (gameManager.PlayerWasHit() == false)
                {
                    audio.PlayOneShot(playerDie, .6f);
                    gameManager.PlayerHit();
                    //end game and return to menu
                    //StartCoroutine(GotoMenuScene());
                }
            }
        }
    }
    IEnumerator GotoMenuScene()
    {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(0);
    }
}
