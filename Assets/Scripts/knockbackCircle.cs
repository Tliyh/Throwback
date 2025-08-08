using UnityEngine;

public class knockbackCircle : MonoBehaviour
{
    private float lifetime = 0.4f;
    public float startScale = 0.1f;
    public float endScale = 6f;
    public float rotateSpeed = 180f; // Degrees per second

    private float timer = 0f;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    void Start()
    {
        transform.localScale = Vector3.one * startScale;

        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    void Update()
    {
        timer += Time.deltaTime;
        float t = Mathf.Clamp01(timer / lifetime);

        float scale = Mathf.Lerp(startScale, endScale, t);
        transform.localScale = Vector3.one * scale;

        // Rotate object around Z-axis
        transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);

        if (spriteRenderer != null)
        {
            Color c = originalColor;
            c.a = Mathf.Lerp(1f, 0.3f, t);
            spriteRenderer.color = c;
        }

        if (timer >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}
