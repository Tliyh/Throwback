using UnityEngine;


public class KillDigitSpriteUpdater : MonoBehaviour
{
    [Tooltip("1 = rightmost digit (units), 2 = tens, 3 = hundreds, 4 = thousands")]
    [Range(1, 4)]
    public int digitPosition = 1;

    [Tooltip("Sprites for digits 0 through 9 in order")]
    public Sprite[] digitSprites; // Must have 10 elements: 0–9

    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        int xp = (int)Mathf.Floor(Mathf.Sqrt(GameController.playerXP));
        int digit = GetDigitAtPosition(xp, digitPosition);

        if (digit >= 0 && digit <= 9 && digit < digitSprites.Length)
        {
            sr.sprite = digitSprites[digit];
        }
    }

    /// <summary>
    /// Extracts the digit at a specific decimal position.
    /// Position 1 = units, 2 = tens, 3 = hundreds, etc.
    /// </summary>
    int GetDigitAtPosition(int number, int position)
    {
        int divisor = (int)Mathf.Pow(10, position - 1);
        return (number / divisor) % 10;
    }
}
