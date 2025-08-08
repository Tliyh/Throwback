using UnityEngine;

public class Boomerang : MonoBehaviour
{
    public GameController gameController;
    public Transform player;
    public GameObject hitEffectPrefab;
    public GameObject critPrefab;
    public GameObject play;

    public Animator anim;

    public float travelSpeed = 3f;
    public float maxDistance = 6f;
    public float returnThreshold = 0.2f;

    private bool running = false;
    private bool returning = false;

    private int flameLevel = 0;

    private Vector3 startPos;
    private Vector3 shootDir;
    private Vector3 throwTarget;
    private Vector3 peakReturnPoint;
    private float t = 0f;

    private TrailRenderer trail;
    private SpriteRenderer sprite;

    private Vector3 currentVelocity;
    public float boomerangScaleFactor = 0.5f; // how much each level affects scale


    void Start()
    {
        anim = play.GetComponentInChildren<Animator>();
        gameController = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameController>();
        trail = GetComponent<TrailRenderer>();
        sprite = GetComponent<SpriteRenderer>();

        // Start hidden
        trail.enabled = false;
        sprite.enabled = false;
        currentVelocity = Vector3.zero;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && !running && gameController.Screen == "running")
        {
            running = true;
            anim.SetTrigger("2_Attack");
            returning = false;
            t = 0f;
            // Randomize throw sound
            int throwSoundIndex = Random.Range(0, 3); // 0, 1, or 2
            switch (throwSoundIndex)
            {
                case 0:
                    AudioManager.Instance.Play(AudioManager.SoundType.Throw);
                    break;
                case 1:
                    AudioManager.Instance.Play(AudioManager.SoundType.Throw1);
                    break;
                case 2:
                    AudioManager.Instance.Play(AudioManager.SoundType.Throw2);
                    break;
            }


            Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseWorld.z = 0f;

            shootDir = (mouseWorld - player.position).normalized;
            startPos = player.position;
            throwTarget = startPos + shootDir * maxDistance;
            transform.position = player.position;

            // Scale the boomerang based on upgrade level
            int scaleLevel = gameController.GetCardLevel(new GameController.CardData { name = "Scale", type = GameController.CardType.Upgrade });
            float scale = 1f + (scaleLevel * boomerangScaleFactor);
            transform.localScale = new Vector3(scale, scale, 1f);

            sprite.enabled = true;
            trail.Clear();
            trail.enabled = true;
        }


        if (running)
        {
    
            // Rotate while in air
            transform.Rotate(0f, 0f, 720f * Time.deltaTime);

            t += Time.deltaTime * travelSpeed;
            t = Mathf.Clamp01(t);

            if (!returning)
            {
                // Straight throw out
                Vector3 newPosition = Vector3.Lerp(startPos, throwTarget, EaseOut(t));
                currentVelocity = (newPosition - transform.position) / Time.deltaTime;
                transform.position = newPosition;

                if (t >= 1f)
                {
                    returning = true;
                    t = 0f;

                    // Return arc midpoint (curved path)
                    Vector3 mid = (throwTarget + player.position) / 2f;
                    Vector3 perp = Vector3.Cross((player.position - throwTarget).normalized, Vector3.forward);
                    peakReturnPoint = mid + perp * 2f; // Adjust 2f for arc height
                }
            }
            else
            {
                // Curved return using Bezier
                Vector3 newPosition = QuadraticBezier(throwTarget, peakReturnPoint, player.position, EaseInOut(t));
                currentVelocity = (newPosition - transform.position) / Time.deltaTime;
                transform.position = newPosition;

                if (Vector3.Distance(transform.position, player.position) < returnThreshold)
                {
                    running = false;
                    transform.position = player.position;

                    // Hide visuals
                    trail.enabled = false;
                    sprite.enabled = false;
                }
            }
        }
        else
        {
            // Keep hidden and snapped to player
            transform.position = player.position;
            trail.enabled = false;
            sprite.enabled = false;
            currentVelocity = Vector3.zero;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            var enemy = other.GetComponent<Enemy>();
            if (enemy != null && running)
            {
                // --- Damage ---
                if (Random.Range(1, 20) <= 1 + gameController.critLevel)
                {
                    enemy.TakeDamage(40 + 8 * gameController.strengthLevel);
                    float angle = Mathf.Atan2(currentVelocity.y, currentVelocity.x) * Mathf.Rad2Deg;
                    Quaternion rotation = Quaternion.Euler(0, 0, angle);
                    Instantiate(critPrefab, transform.position, rotation);
                }
                else
                {
                    enemy.TakeDamage(20 + 4 * gameController.strengthLevel);
                }

                // --- Fire effect ---
                flameLevel = gameController.GetCardLevel(new GameController.CardData { name = "Flame", type = GameController.CardType.Upgrade });
                if (flameLevel > 0)
                {
                    float igniteChance = Mathf.Clamp01(0.2f + 0.1f * flameLevel);
                    if (Random.value < igniteChance)
                    {
                        enemy.Ignite();
                    }
                }

                // --- Knockback only on outward trip ---
                if (!returning)
                {
                    int knockbackLevel = gameController.GetCardLevel(new GameController.CardData { name = "Knockback", type = GameController.CardType.Upgrade });
                
                    float knockStrength = 0.1f + 0.1f * knockbackLevel; // tweak these values as needed
                    Vector2 knockDirection = currentVelocity.normalized;
                    enemy.ApplyKnockback(knockDirection, knockStrength);
                }

                // --- Hit effect ---
                if (hitEffectPrefab != null && currentVelocity.sqrMagnitude > 0.001f)
                {
                    float angle = Mathf.Atan2(currentVelocity.y, currentVelocity.x) * Mathf.Rad2Deg;
                    Quaternion rotation = Quaternion.Euler(0, 0, angle);
                    Instantiate(hitEffectPrefab, transform.position, rotation);
                }
                else if (hitEffectPrefab != null)
                {
                    Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
                }
                AudioManager.Instance.Play(AudioManager.SoundType.Hit);
            }
        }
    }


    // Easing functions
    float EaseOut(float x) => 1f - Mathf.Pow(1f - x, 2f);
    float EaseInOut(float x) => x < 0.5f ? 2f * x * x : 1f - Mathf.Pow(-2f * x + 2f, 2f) / 2f;

    // Bezier helper
    Vector3 QuadraticBezier(Vector3 a, Vector3 b, Vector3 c, float t)
    {
        Vector3 ab = Vector3.Lerp(a, b, t);
        Vector3 bc = Vector3.Lerp(b, c, t);
        return Vector3.Lerp(ab, bc, t);
    }
}
