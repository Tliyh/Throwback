using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    private Animator anim;
    public static GameController gameController;
    public float moveSpeed = 5f;
    public float acceleration = 10f;
    public GameObject KnockbackPrefab;

    private Rigidbody2D rb;
    private TrailRenderer trail;
    private Vector2 currentVelocity = Vector2.zero;

    public Vector2 minBounds;
    public Vector2 maxBounds;

    private Vector2 up = Vector2.up;
    private Vector2 down = Vector2.down;
    private Vector2 left = Vector2.left;
    private Vector2 right = Vector2.right;

    [Header("Dash Settings")]
    public float dashSpeed = 25f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 3f;
    private float dashTimeRemaining = 0f;
    private float lastDashTime = -999f;
    private Vector2 dashDirection;

    private Transform tr;

    // Footstep variables
    private float footstepCooldown = 0.2f;
    private float footstepTimer = 0f;

    void Start()
    {
        tr = GetComponent<Transform>();
        anim = GetComponentInChildren<Animator>();
        gameController = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameController>();
        rb = GetComponent<Rigidbody2D>();
        trail = GetComponent<TrailRenderer>();

        float mult = 1f + 0.3f * gameController.speedLevel;
        up = mult * Vector2.up;
        down = mult * Vector2.down;
        left = mult * Vector2.left;
        right = mult * Vector2.right;

        footstepTimer = footstepCooldown;
    }

    void FixedUpdate()
{
    dashCooldown = 2f - gameController.dashLevel;
    moveSpeed = 5f + 0.8f * gameController.speedLevel;

    if (gameController.dashing)
    {
        trail.emitting = true;
        DashMovement();
        return;
    }
    else
    {
        trail.emitting = false;
    }

    Vector2 moveDir = Vector2.zero;

    if (Input.GetKey(KeyCode.W)) moveDir += up;
    if (Input.GetKey(KeyCode.S)) moveDir += down;
    if (Input.GetKey(KeyCode.A))
    {
        moveDir += left;
        tr.localScale = new Vector3(1, tr.localScale.y, 0f);
    }
    if (Input.GetKey(KeyCode.D))
    {
        moveDir += right;
        tr.localScale = new Vector3(-1, tr.localScale.y, 0f);
    }

    Vector2 targetVelocity = moveDir.normalized * moveSpeed;
    currentVelocity = Vector2.MoveTowards(currentVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);

    Vector2 nextPos = rb.position + currentVelocity * Time.fixedDeltaTime;
    nextPos.x = Mathf.Clamp(nextPos.x, minBounds.x, maxBounds.x);
    nextPos.y = Mathf.Clamp(nextPos.y, minBounds.y, maxBounds.y);

    bool isMoving = rb.position != nextPos;
    anim.SetBool("1_Move", isMoving);

    // Footstep logic with dynamic interval based on current speed

    rb.MovePosition(nextPos);
}


    void DashMovement()
    {
        if (dashTimeRemaining > 0)
        {
            Vector2 dashPos = rb.position + dashDirection * dashSpeed * Time.fixedDeltaTime;
            dashPos.x = Mathf.Clamp(dashPos.x, minBounds.x, maxBounds.x);
            dashPos.y = Mathf.Clamp(dashPos.y, minBounds.y, maxBounds.y);

            rb.MovePosition(dashPos);
            dashTimeRemaining -= Time.fixedDeltaTime;
        }
        else
        {
            gameController.dashing = false;
        }
    }

    public void Dash()
    {
        if (Time.time - lastDashTime < dashCooldown || gameController.dashing) return;

        Vector3 mouseScreenPos = Input.mousePosition;
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
        mouseWorldPos.z = 0f;

        Vector2 dashDir = (mouseWorldPos - transform.position).normalized;
        if (dashDir.magnitude == 0) return;

        dashDirection = dashDir;
        gameController.dashing = true;
        dashTimeRemaining = dashDuration;
        lastDashTime = Time.time;
        AudioManager.Instance.Play(AudioManager.SoundType.Dash);
    }

    public void Knockback()
    {
        Instantiate(KnockbackPrefab, transform.position, transform.rotation);
    }

    public void SetMovementBounds(int width, int height)
    {
        float halfWidth = width / 2f;
        float halfHeight = height / 2f;

        minBounds = new Vector2(-halfWidth + 0.5f, -halfHeight + 0.5f);
        maxBounds = new Vector2(halfWidth - 0.5f, halfHeight - 0.5f);
    }
}
