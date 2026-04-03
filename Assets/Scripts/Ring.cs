using UnityEngine;

public class Ring : MonoBehaviour
{
    public float rotationSpeed = 90f;
    public float gapAngle = 30f;  // Ширина дырки в градусах
    public float currentRotation = 0f;
    
    private bool isBroken = false;
    private SpriteRenderer spriteRenderer;
    private CircleCollider2D wallCollider;
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        wallCollider = GetComponent<CircleCollider2D>();
        
        // Создаем визуальную дырку (разрыв в спрайте)
        CreateVisualGap();
    }
    
    void Update()
    {
        if (!isBroken)
        {
            currentRotation += rotationSpeed * Time.deltaTime;
            transform.rotation = Quaternion.Euler(0, 0, currentRotation);
        }
    }
    
    void CreateVisualGap()
    {
        // Создаем маску-дырку на кольце
        GameObject gapMask = new GameObject("GapMask");
        gapMask.transform.SetParent(transform);
        gapMask.transform.localPosition = Vector3.zero;
        
        PolygonCollider2D gapCollider = gapMask.AddComponent<PolygonCollider2D>();
        gapCollider.isTrigger = true;
        
        // Создаем форму дырки (дуга)
        Vector2[] points = new Vector2[8];
        float radStart = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        float radEnd = radStart + (gapAngle * Mathf.Deg2Rad);
        
        for (int i = 0; i < 8; i++)
        {
            float t = (float)i / 7f;
            float angle = Mathf.Lerp(radStart, radEnd, t);
            float radius = 1.2f;  // Радиус кольца
            points[i] = new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius);
        }
        
        gapCollider.SetPath(0, points);
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ball") && other.GetComponent<Collider2D>().isTrigger == false)
        {
            BreakRing();
        }
    }
    
    void BreakRing()
    {
        if (isBroken) return;
        isBroken = true;
        
        // Эффект разрушения
        spriteRenderer.enabled = false;
        wallCollider.enabled = false;
        
        // Спавним осколки (партиклы)
        for (int i = 0; i < 12; i++)
        {
            GameObject shard = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            shard.transform.localScale = Vector3.one * 0.1f;
            shard.transform.position = transform.position + Random.insideUnitSphere * 1f;
            shard.AddComponent<Rigidbody2D>();
            shard.GetComponent<Rigidbody2D>().velocity = Random.insideUnitCircle * 3f;
            Destroy(shard, 1f);
        }
        
        Destroy(gameObject, 0.5f);
        
        // Увеличиваем счет (можно добавить UI)
        Debug.Log("Кольцо разрушено! Скорость мяча: " + GetComponentInParent<BallController>()?.GetComponent<Rigidbody2D>().velocity.magnitude);
    }
}