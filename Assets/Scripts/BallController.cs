using UnityEngine;

public class BallController : MonoBehaviour
{
    public float baseJumpForce = 8f;
    public float speedMultiplier = 1.15f;
    public float autoAimRadius = 5f;
    
    private Rigidbody2D rb;
    private float currentJumpForce;
    private int hitCount = 0;
    private GameObject targetRing;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentJumpForce = baseJumpForce;
        
        // Автоматический первый прыжок вверх
        rb.velocity = new Vector2(Random.Range(-3f, 3f), currentJumpForce);
        
        // Каждые 0.5 секунды ищем цель
        InvokeRepeating("FindNearestRing", 0f, 0.5f);
    }

    void FindNearestRing()
    {
        GameObject[] rings = GameObject.FindGameObjectsWithTag("Ring");
        float closestDist = Mathf.Infinity;
        
        foreach (GameObject ring in rings)
        {
            float dist = Vector2.Distance(transform.position, ring.transform.position);
            if (dist < closestDist && dist < autoAimRadius)
            {
                closestDist = dist;
                targetRing = ring;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("RingWall"))
        {
            hitCount++;
            currentJumpForce *= speedMultiplier;
            
            // Автоматический расчет направления прыжка
            Vector2 jumpDirection;
            
            if (targetRing != null)
            {
                // Прыгаем в сторону ближайшего кольца
                jumpDirection = (targetRing.transform.position - transform.position).normalized;
            }
            else
            {
                // Случайное направление, если нет цели
                jumpDirection = new Vector2(Random.Range(-1f, 1f), Random.Range(0.5f, 1f)).normalized;
            }
            
            // Добавляем случайное отклонение 15 градусов (чтобы не было идеально)
            float randomAngle = Random.Range(-15f, 15f) * Mathf.Deg2Rad;
            jumpDirection = RotateVector(jumpDirection, randomAngle);
            
            rb.velocity = jumpDirection * currentJumpForce;
            
            // Визуальный эффект при ускорении
            GetComponent<TrailRenderer>().enabled = true;
            GetComponent<TrailRenderer>().time = Mathf.Min(0.5f, hitCount * 0.05f);
        }
    }
    
    Vector2 RotateVector(Vector2 v, float angleRad)
    {
        float cos = Mathf.Cos(angleRad);
        float sin = Mathf.Sin(angleRad);
        return new Vector2(
            v.x * cos - v.y * sin,
            v.x * sin + v.y * cos
        );
    }
}