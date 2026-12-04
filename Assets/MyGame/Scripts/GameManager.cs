using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject[] targets;
    public GameObject parentOfTargets;
    public GameObject winSprite; 
    public Text scoreText;
    public Text timerText;       

    private int score = 0;
    private float timeLeft = 30f; 
    private bool isGameOver = false;

    private void Start()
    {
       
        InvokeRepeating("Spawn", 1f, 1f);
    }

    private void Update()
    {
        if (isGameOver) return;

        
        if (timeLeft > 0f)
        {
            timeLeft -= Time.deltaTime;
            if (timeLeft < 0f) timeLeft = 0f;

            
            if (timerText != null)
            {
                timerText.text = "Zeit: " + Mathf.Ceil(timeLeft).ToString() + "s";
            }
        }
        else
        {
           
            GameOver();
        }

        if (Input.GetMouseButtonDown(0))
        {
            AudioSource audio = GetComponent<AudioSource>();
            if (audio != null) audio.Play();
        }
    }

    private void Spawn()
    {
        if (isGameOver || targets.Length == 0) return;

        float roll = Random.Range(0f, 100f);
        GameObject selectedTarget = null;

        if (roll < 60f)
        {
            selectedTarget = targets[0]; 
        }
        else if (roll < 90f)
        {
            selectedTarget = targets[1]; 
        }
        else
        {
            selectedTarget = targets[2]; 
        }

        float randomX = Random.Range(-400f, 400f);
        float randomY = Random.Range(-250f, 250f);
        Vector2 random2DPosition = new Vector2(randomX, randomY);

        GameObject newTarget = Instantiate(selectedTarget, parentOfTargets.transform);
        newTarget.transform.localPosition = random2DPosition;
    }

    public void IncrementScore(int scoreToAdd)
    {
        
        if (isGameOver) return;

        score += scoreToAdd;
        print("Aktueller Score: " + score);

        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
    }

    private void GameOver()
    {
        isGameOver = true;
        CancelInvoke("Spawn");

        
        if (winSprite != null)
        {
            winSprite.SetActive(true);
        }

        print("Runde beendet! Endstand: " + score);
    }

    
    public void RestartGame()
    {
        score = 0;
        timeLeft = 30f;
        isGameOver = false;

        if (scoreText != null) scoreText.text = score.ToString();
        if (winSprite != null) winSprite.SetActive(false);

        
        foreach (Transform child in parentOfTargets.transform)
        {
            Destroy(child.gameObject);
        }

       
        CancelInvoke("Spawn");
        InvokeRepeating("Spawn", 1f, 1f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    
    public bool IsGameOver()
    {
        isGameOver = true; 
        return isGameOver;
    
    }
   
}