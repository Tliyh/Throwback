using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    private AudioSource fireAudioSource;

    [Header("Status Effects")]
    public GameObject fireEffectPrefab; // Set in Inspector
    private GameObject fireEffectInstance;

    public GameController gameController;
    private Transform player;
    public float moveSpeed = 1.5f;
    public float health = 100f;

    public bool OnFire = false;

    private Coroutine fireCoroutine;
    private float fireDuration = 0f;
    private float maxFireDuration = 0f;

    private Color fireColor;
    public GameObject damagePrefab;

    public float separationRadius = 0.5f;
    public float repulsionStrength = 0.5f;

    public bool knockback = false;
    private float knockbackStart;

    private SpriteRenderer spriteRenderer;
    private Coroutine flashCoroutine;
    private Color originalColor;

    [Header("XP Drop Settings")]
    public GameObject xpOrbPrefab;
    [Range(1, 3)] public int maxXPOrbs = 1;
    public float dropRadius = 0.3f;

    private int flameLevel;

    void Start()
    {
        gameController = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameController>();
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
        else
        {
            Debug.LogWarning("Enemy could not find object tagged 'Player'");
        }

        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    void Update()
    {
        if (player == null) return;

        flameLevel = gameController.GetCardLevel(new GameController.CardData { name = "Flame", type = GameController.CardType.Upgrade });

        if (OnFire)
        {
            fireDuration += Time.deltaTime;
            if (fireDuration >= maxFireDuration)
            {
                StopFireEffect();
            }
        }

        Vector3 direction = (player.position - transform.position).normalized;
        Vector3 separation = GetSeparationForce();
        Vector3 finalDirection = (direction + separation).normalized;

        if (!knockback)
        {
            transform.position += finalDirection * moveSpeed * Time.deltaTime;
        }
        else
        {
            transform.position -= 8f * finalDirection * moveSpeed * Time.deltaTime;
            if (Time.time - knockbackStart >= 0.1f)
            {
                knockback = false;
            }
        }
    }

    Vector3 GetSeparationForce()
    {
        Collider2D[] nearbyEnemies = Physics2D.OverlapCircleAll(transform.position, separationRadius);
        Vector3 repulsion = Vector3.zero;
        int count = 0;

        foreach (var col in nearbyEnemies)
        {
            if (col.gameObject != gameObject && col.CompareTag("Enemy"))
            {
                Vector3 away = transform.position - col.transform.position;
                float distance = away.magnitude;

                if (distance > 0)
                {
                    repulsion += away.normalized / distance;
                    count++;
                }
            }
        }

        if (count > 0)
        {
            repulsion /= count;
            repulsion *= repulsionStrength;
        }

        return repulsion;
    }

    public void TakeDamage(float damage)
    {
        health -= damage;

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(FlashWhite());

        if (health <= 0f)
        {
            Die();
        }
    }

    public void ApplyKnockback(Vector2 direction, float strength)
    {
        if (direction == Vector2.zero) return;
        knockback = true;
        knockbackStart = Time.time;
        transform.position += (Vector3)(direction.normalized * strength); 
    }


    private IEnumerator FlashWhite()
    {
        ColorUtility.TryParseHtmlString("#ffb3b3", out fireColor);

        if (spriteRenderer == null) yield break;

        Color flashColor = OnFire ? fireColor : Color.white;

        spriteRenderer.color = flashColor;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = originalColor;
    }

    public void Ignite()
    {
        flameLevel = gameController.GetCardLevel(new GameController.CardData { name = "Flame", type = GameController.CardType.Upgrade });

        OnFire = true;
        fireDuration = 0f;
        maxFireDuration = 5f + 0.3f * flameLevel;

        if (fireEffectInstance == null && fireEffectPrefab != null)
        {
            fireEffectInstance = Instantiate(fireEffectPrefab, transform);
            fireEffectInstance.transform.localPosition = Vector3.zero;
        }
        if (fireAudioSource == null && AudioManager.Instance != null)
        {
            if (AudioManager.Instance.AllSounds != null)
            {
                foreach (var sound in AudioManager.Instance.AllSounds)
                {
                    if (sound.Type == AudioManager.SoundType.FireLoop)
                    {
                        fireAudioSource = gameObject.AddComponent<AudioSource>();
                        fireAudioSource.clip = sound.Clip;
                        fireAudioSource.volume = sound.Volume;
                        fireAudioSource.loop = true;
                        fireAudioSource.Play();
                        break;
                    }
                }
            }
        }

        if (fireCoroutine != null)
            StopCoroutine(fireCoroutine);
        fireCoroutine = StartCoroutine(ApplyFireDamage());
    }

    private void StopFireEffect()
    {
        OnFire = false;
        fireDuration = 0f;

        if (fireEffectInstance != null)
        {
            Destroy(fireEffectInstance);
            fireEffectInstance = null;
        }
        if (fireAudioSource != null)
        {
            fireAudioSource.Stop();
            Destroy(fireAudioSource);
            fireAudioSource = null;
        }


        if (fireCoroutine != null)
        {
            StopCoroutine(fireCoroutine);
            fireCoroutine = null;
        }
    }

    private IEnumerator ApplyFireDamage()
    {
        while (OnFire)
        {
            float damage = 1f + 1f * flameLevel;
            TakeDamage(damage);
            yield return new WaitForSeconds(0.7f);
        }
    }

    void Die()
    {
        int orbCount = Random.Range(1, maxXPOrbs + gameController.luckLevel);

        for (int i = 0; i < orbCount; i++)
        {
            Vector2 offset = Random.insideUnitCircle * dropRadius;
            Vector3 spawnPos = transform.position + (Vector3)offset;
            Instantiate(xpOrbPrefab, spawnPos, Quaternion.identity);
        }
        if (fireAudioSource != null)
        {
            fireAudioSource.Stop();
            Destroy(fireAudioSource);
        }


        if (fireEffectInstance != null)
        {
            Destroy(fireEffectInstance);
        }

        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, separationRadius);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameController gc = FindObjectOfType<GameController>();
            if (gc != null && !gc.dashing)
            {
                gc.TakeDamage(1);
                knockback = true;
                knockbackStart = Time.time;
            }
            else
            {
                TakeDamage(20f + 10f * gc.dashLevel);
                knockback = true;
                knockbackStart = Time.time;
                Instantiate(damagePrefab, transform.position, other.transform.rotation);
            }

            Debug.Log("Player Damaged");
        }
    }
}
