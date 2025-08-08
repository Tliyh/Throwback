using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapGenerator : MonoBehaviour
{
    public Tilemap tilemap;

    public TileBase grassTile;
    public TileBase dirtTile;
    public TileBase stoneTile;

    public int width = 200;
    public int height = 200;

    public float noiseScale = 0.1f;
    [Range(0f, 1f)] public float noiseChaos = 0.15f; // Amount of randomness added to tile selection

    void Start()
    {
        GenerateTilemap();
    }

    void GenerateTilemap()
    {
        tilemap.ClearAllTiles();

        for (int x = -width / 2; x < width / 2; x++)
        {
            for (int y = -height / 2; y < height / 2; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);

                // Base tile selection from Perlin noise
                float noiseValue = Mathf.PerlinNoise((x + 1000) * noiseScale, (y + 1000) * noiseScale);

                // Add a bit of pure randomness
                float randomOffset = Random.Range(-noiseChaos, noiseChaos);
                float finalValue = Mathf.Clamp01(noiseValue + randomOffset);

                // Choose tile based on noisy value
                TileBase chosenTile;
                if (finalValue < 0.33f)
                    chosenTile = grassTile;
                else if (finalValue < 0.90f)
                    chosenTile = dirtTile;
                else
                    chosenTile = stoneTile;

                tilemap.SetTile(pos, chosenTile);

                // Random rotation in 90-degree steps
                int rotationSteps = Random.Range(0, 4);
                float rotationAngle = rotationSteps * 90f;

                // Optional flipping
                bool flipX = Random.value > 0.5f;
                bool flipY = Random.value > 0.5f;

                Quaternion rotation = Quaternion.Euler(0f, 0f, rotationAngle);
                Vector3 scale = new Vector3(flipX ? -1f : 1f, flipY ? -1f : 1f, 1f);
                Matrix4x4 transform = Matrix4x4.TRS(Vector3.zero, rotation, scale);

                tilemap.SetTransformMatrix(pos, transform);
            }
        }
        FindObjectOfType<PlayerMovement>().SetMovementBounds(width, height);
    }
}
