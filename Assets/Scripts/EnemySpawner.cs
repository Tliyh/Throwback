using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject normalEnemyPrefab;
    public GameObject bigEnemyPrefab;
    public GameObject rushEnemyPrefab;

    public float spawnInterval = 2f;
    public float teleportInterval = 5f;

    public Vector2 mapMinBounds = new Vector2(-100f, -100f);
    public Vector2 mapMaxBounds = new Vector2(100f, 100f);

    private float spawnTimer;
    private float teleportTimer;

    private Camera mainCam;

    void Start()
    {
        mainCam = Camera.main;
        spawnTimer = spawnInterval;
        teleportTimer = teleportInterval;
        TeleportSpawner();
    }

    void Update()
    {
        spawnTimer -= Time.deltaTime;
        teleportTimer -= Time.deltaTime;

        if (teleportTimer <= 0f)
        {
            TeleportSpawner();
            teleportTimer = teleportInterval;
        }

        if (spawnTimer <= 0f)
        {
            SpawnEnemyIfOutsideCamera();
            spawnTimer = spawnInterval;
        }
    }

    void TeleportSpawner()
    {
        Vector2 cameraCenter = mainCam.transform.position;
        float angle = Random.Range(0f, 360f);
        Vector2 offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 10f;

        Vector2 newPosition = cameraCenter + offset;
        newPosition.x = Mathf.Clamp(newPosition.x, mapMinBounds.x, mapMaxBounds.x);
        newPosition.y = Mathf.Clamp(newPosition.y, mapMinBounds.y, mapMaxBounds.y);

        transform.position = newPosition;
    }

    void SpawnEnemyIfOutsideCamera()
    {
        Vector3 viewportPos = mainCam.WorldToViewportPoint(transform.position);
        if (viewportPos.x < 0f || viewportPos.x > 1f || viewportPos.y < 0f || viewportPos.y > 1f)
        {
            GameObject enemyToSpawn = ChooseEnemyBasedOnXP();
            Instantiate(enemyToSpawn, transform.position, Quaternion.identity);
        }
    }

    GameObject ChooseEnemyBasedOnXP()
    {
        int xp = GameController.playerXP;

        float rushChance = Mathf.Clamp01(xp / 900f) * 0.2f;
        float bigChance = Mathf.Clamp01(xp / 900f) * 0.4f;
        float normalChance = 1f - rushChance - bigChance;

        float roll = Random.value;

        if (roll < rushChance)
            return rushEnemyPrefab;
        else if (roll < rushChance + bigChance)
            return bigEnemyPrefab;
        else
            return normalEnemyPrefab;
    }
}
