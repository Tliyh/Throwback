using UnityEngine;
using System.Collections;

public class XPOrb : MonoBehaviour
{


    private float lifeTimer = 0f;
    public float floatSpeed = 1f;
    public float floatAmplitude = 0.25f;
    public float baseLerpSpeed = 5f;
    public float minLerpSpeed = 8f;
    public float xpBarHitRadius = 3f;
    public Transform xpBarTarget;
    public SpriteRenderer flashTarget;

    private Vector3 startPos;
    private bool collected = false;
    private bool triggered = false;
    private float timer;
    public Color originalColor;

    void Start()
    {
        startPos = transform.position;
        timer = Random.Range(0f, 2f * Mathf.PI);

        if (xpBarTarget == null)
            xpBarTarget = GameObject.FindWithTag("XPBar")?.transform;

        if (flashTarget == null)
            flashTarget = GameObject.FindWithTag("xpflashtarg")?.GetComponent<SpriteRenderer>();

        ColorUtility.TryParseHtmlString("#42E1B3", out originalColor);
    }

    void Update()
    {
        // 🔥 Auto-destroy after 40 seconds
        lifeTimer += Time.deltaTime;
        if (lifeTimer >= 30f && !collected)
        {
            Destroy(gameObject);
            return;
        }

        if (!collected)
        {
            FloatEffect();
        }
        else
        {
            MoveToXPBar();
        }
    }


    void FloatEffect()
    {
        timer += Time.deltaTime * floatSpeed;
        Vector3 offset = new Vector3(0, Mathf.Sin(3 * timer) * floatAmplitude, 0);
        transform.position = startPos + offset;
    }

    void MoveToXPBar()
    {
        if (xpBarTarget == null || triggered) return;

        float distance = Vector3.Distance(transform.position, xpBarTarget.position);

        float t = Mathf.Clamp01(distance / 10f);
        float speed = Mathf.Lerp(minLerpSpeed, baseLerpSpeed, t);

        transform.position = Vector3.Lerp(transform.position, xpBarTarget.position, Time.deltaTime * speed);

        if (distance < xpBarHitRadius)
        {
            triggered = true;
            GameController.playerXP++;
            AudioManager.Instance.Play(AudioManager.SoundType.XpEarned);

            if (flashTarget != null)
                StartCoroutine(FlashWhiteThenDestroy());
            else
                Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected) return;

        if (collision.CompareTag("Player"))
        {
            collected = true;
            GetComponent<Collider2D>().enabled = false;

            if (xpBarTarget == null)
                xpBarTarget = GameObject.FindWithTag("XPBar")?.transform;

            if (flashTarget == null)
                flashTarget = GameObject.FindWithTag("xpflashtarg")?.GetComponent<SpriteRenderer>();
        }
    }

    IEnumerator FlashWhiteThenDestroy()
    {
        if (flashTarget != null)
        {
            flashTarget.color = Color.white;
            yield return new WaitForSeconds(0.02f);
            flashTarget.color = originalColor;
        }

        Destroy(gameObject);
    }
}
