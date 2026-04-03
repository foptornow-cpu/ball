using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject ballPrefab;
    public Text scoreText;
    public Text speedText;
    
    private int score = 0;
    private GameObject currentBall;
    private float startTime;
    
    void Start()
    {
        SpawnBall();
        startTime = Time.time;
    }
    
    void Update()
    {
        if (currentBall == null)
        {
            // Мяч упал или сломался → спавним новый
            SpawnBall();
            score = 0;
        }
        else
        {
            // Обновляем UI
            Rigidbody2D rb = currentBall.GetComponent<Rigidbody2D>();
            if (rb != null && scoreText != null)
            {
                float speed = rb.velocity.magnitude;
                speedText.text = "Скорость: " + speed.ToString("F1");
                scoreText.text = "Очки: " + score;
            }
        }
    }
    
    void SpawnBall()
    {
        currentBall = Instantiate(ballPrefab, Vector3.zero, Quaternion.identity);
        score = 0;
    }
    
    public void AddScore(int points)
    {
        score += points;
    }
}