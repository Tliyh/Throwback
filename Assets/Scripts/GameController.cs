using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;

public class GameController : MonoBehaviour
{
    [Header("Death Screen Mask")]
    public GameObject deathMask;
    public Vector3 maskStartPos;
    public Vector3 maskEndPos;
    public float maskLerpDuration = 1.5f;

    public DeathScreenAnimator deathScreenAnimator;
    public GameObject player;

    public string Screen = "running";
    public bool dashing = false;

    public enum Ability
    {
        Dash,
        Knockback,
        Lifesteal,
        Ricochet
    }

    public enum CardType
    {
        Upgrade,
        Stat,
        Skill,
        None
    }

    [System.Serializable]
    public class CardData
    {
        public string name;
        public CardType type;
        public string description;
        public int maxLevel;
    }

    [Header("Ability")]
    public Ability ability;

    [Header("Stat Levels")]
    public int speedLevel = 1;
    public int strengthLevel = 1;
    public int luckLevel = 1;
    public int staminaLevel = 1;
    public int critLevel = 1;

    [Header("Skill Levels")]
    public int dashLevel = 0;
    public int knockbackLevel = 0;
    public int lifestealLevel = 0;
    public int ricochetLevel = 0;

    private Dictionary<string, int> upgradeLevels = new Dictionary<string, int>();

    [Header("Heart Sprites")]
    public Sprite fullHeartSprite;
    public Sprite emptyHeartSprite;

    [Header("Heart UI Slots")]
    public SpriteRenderer heart1;
    public SpriteRenderer heart2;
    public SpriteRenderer heart3;

    [Header("Player Health")]
    [Range(0, 3)] public int playerHealth = 3;

    [Header("Player XP")]
    [Range(0, 10000)] public static int playerXP = 0;

    private PlayerMovement playerMovement;

    [Header("UI Canvases")]
    public GameObject menuCanvas;
    public Button playButton;
    public GameObject pauseCanvas;
    public GameObject UpgradeCanvas;
    public UpgradeCardUI card1;
    public UpgradeCardUI card2;
    public UpgradeCardUI card3;

    [Header("Card Pools")]
    public List<CardData> upgradeCards;
    public List<CardData> statCards;
    public List<CardData> skillCards;
    public List<CardData> noneCards;

    private int xpUpgradeLevel = 1;

    // Store selected cards
    private CardData currentCard1;
    private CardData currentCard2;
    private CardData currentCard3;

    private Animator anim;

    void Start()
    {
        anim = player.GetComponentInChildren<Animator>();
        UpdateHearts();

        maskStartPos = new Vector3(-2000, deathMask.transform.position.y, 0); // Off-screen left
        maskEndPos = new Vector3(2000, deathMask.transform.position.y, 0);    // Off-screen right
        deathMask.transform.position = maskStartPos;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            playerMovement = playerObj.GetComponent<PlayerMovement>();

        if (pauseCanvas != null)
            pauseCanvas.SetActive(false);
        if (UpgradeCanvas != null)
            UpgradeCanvas.SetActive(false);

        playButton.onClick.AddListener(OnPlayButtonClicked);

        // Set up card click events
        card1.GetComponent<Button>().onClick.AddListener(() => OnCardSelected(currentCard1));
        card2.GetComponent<Button>().onClick.AddListener(() => OnCardSelected(currentCard2));
        card3.GetComponent<Button>().onClick.AddListener(() => OnCardSelected(currentCard3));
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            Screen = Screen == "paused" ? "running" : "paused";
        }

        if (Screen == "running" && playerXP >= xpUpgradeLevel * xpUpgradeLevel)
        {
            Screen = "powerup";
            Time.timeScale = 0;

            if (UpgradeCanvas != null)
                UpgradeCanvas.SetActive(true);

            ShowUpgrades();
            xpUpgradeLevel++;
            return;
        }

        if (Screen == "running")
        {
            Time.timeScale = 1;
            UpdateHearts();

            pauseCanvas?.SetActive(false);
            UpgradeCanvas?.SetActive(false);
            menuCanvas?.SetActive(false);

            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.LeftShift))
                playerMovement?.Dash();

            if (Input.GetKeyDown(KeyCode.E)) ;
            //playerMovement?.Knockback();
        }
        else if (Screen == "paused")
        {
            Time.timeScale = 0;
            pauseCanvas?.SetActive(true);
            UpgradeCanvas?.SetActive(false);
        }
        else if (Screen == "powerup")
        {
            Time.timeScale = 0;
            pauseCanvas?.SetActive(false);
            UpgradeCanvas?.SetActive(true);
        }
        else if (Screen == "menu")
        {
            menuCanvas?.SetActive(true);
            Time.timeScale = 0;
        }
        else if (Screen == "dead")
        {
            Time.timeScale = 1;// Screen is in the "dead" state, nothing happens here, death screen animation handles it
        }
    }

    public void ResetGame()
    {
        Debug.Log("Resetting");

        // Destroy all enemies
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
        {
            Destroy(enemy);
        }
        Debug.Log("Reset: All enemies wiped");

        // Destroy all XP objects
        GameObject[] xpObjects = GameObject.FindGameObjectsWithTag("XP");
        foreach (GameObject xp in xpObjects)
        {
            Destroy(xp);
        }
        Debug.Log("Reset: All XP objects wiped");

        // Stop all sounds not tagged GameController
        AudioSource[] allAudioSources = FindObjectsOfType<AudioSource>();
        foreach (AudioSource audio in allAudioSources)
        {
            if (audio.gameObject.tag != "GameController")
            {
                audio.Stop();
            }
        }
        Debug.Log("Reset: All non-GameController audio stopped");

        // Reset stats
        speedLevel = 1;
        strengthLevel = 1;
        luckLevel = 1;
        staminaLevel = 1;
        critLevel = 1;

        // Reset skills
        dashLevel = 0;
        knockbackLevel = 0;
        lifestealLevel = 0;
        ricochetLevel = 0;

        // Reset upgrade levels
        upgradeLevels.Clear();
        upgradeLevels["Flame Size"] = 0;
        upgradeLevels["Knockback Strength"] = 0;

        // Reset XP and upgrade level tracker
        playerXP = 0;
        xpUpgradeLevel = 1;

        // Reset health
        playerHealth = 3;
        UpdateHearts();

        // Move player to starting position
        player.transform.position = Vector3.zero;

        // Reset game state
        Time.timeScale = 1f;
        Screen = "dead";

        // Show main menu
        if (menuCanvas != null)
            menuCanvas.SetActive(true);

        if (pauseCanvas != null)
            pauseCanvas.SetActive(false);

        if (UpgradeCanvas != null)
            UpgradeCanvas.SetActive(false);
    }

    void OnPlayButtonClicked()
    {
        AudioManager.Instance.Play(AudioManager.SoundType.Click);
        Screen = "running";
        Time.timeScale = 1;
        menuCanvas.SetActive(false);
    }

    void ShowUpgrades()
    {
        AudioManager.Instance.Play(AudioManager.SoundType.UpgradeOpen);
        currentCard1 = GetRandomCard(GetRandomCardType());
        currentCard2 = GetRandomCard(GetRandomCardType());
        currentCard3 = GetRandomCard(GetRandomCardType());

        if (currentCard1 != null)
            card1.SetCard(currentCard1.name, currentCard1.type.ToString(), GetCardLevel(currentCard1), GetCardLevel(currentCard1) + 1, currentCard1.description);
        if (currentCard2 != null)
            card2.SetCard(currentCard2.name, currentCard2.type.ToString(), GetCardLevel(currentCard2), GetCardLevel(currentCard2) + 1, currentCard2.description);
        if (currentCard3 != null)
            card3.SetCard(currentCard3.name, currentCard3.type.ToString(), GetCardLevel(currentCard3), GetCardLevel(currentCard3) + 1, currentCard3.description);
    }

    CardType GetRandomCardType()
    {
        float rand = Random.value;
        if (rand < 0.33f)
            return CardType.Upgrade;
        else if (rand < 0.33f + 0.44f)
            return CardType.Stat;
        else
            return CardType.Skill;
    }

    CardData GetRandomCard(CardType type)
    {
        List<CardData> pool = type switch
        {
            CardType.Upgrade => upgradeCards,
            CardType.Stat => statCards,
            CardType.Skill => skillCards,
            CardType.None => noneCards,
            _ => null
        };

        if (pool == null || pool.Count == 0) return null;

        List<CardData> validCards = new List<CardData>();
        foreach (var card in pool)
        {
            if (GetCardLevel(card) < card.maxLevel)
                validCards.Add(card);
        }

        if (validCards.Count == 0)
            return null;

        return validCards[Random.Range(0, validCards.Count)];
    }

    public int GetCardLevel(CardData card)
    {
        switch (card.type)
        {
            case CardType.Stat:
                return card.name switch
                {
                    "Speed" => speedLevel,
                    "Strength" => strengthLevel,
                    "Luck" => luckLevel,
                    "Stamina" => staminaLevel,
                    "Crit" => critLevel,
                    _ => 1
                };

            case CardType.Skill:
                return card.name switch
                {
                    "Dash" => dashLevel,
                    "Knockback" => knockbackLevel,
                    "Lifesteal" => lifestealLevel,
                    "Ricochet" => ricochetLevel,
                    _ => 0
                };

            case CardType.Upgrade:
                return upgradeLevels.TryGetValue(card.name, out int lvl) ? lvl : 0;

            default:
                return 0;
        }
    }

    public void ApplyCard(CardData card)
    {
        switch (card.type)
        {
            case CardType.Stat:
                switch (card.name)
                {
                    case "Speed": speedLevel++; break;
                    case "Strength": strengthLevel++; break;
                    case "Luck": luckLevel++; break;
                    case "Stamina": staminaLevel++; break;
                    case "Crit": critLevel++; break;
                }
                break;

            case CardType.Skill:
                switch (card.name)
                {
                    case "Dash": dashLevel++; break;
                    case "Knockback": knockbackLevel++; break;
                    case "Lifesteal": lifestealLevel++; break;
                    case "Ricochet": ricochetLevel++; break;
                }
                break;

            case CardType.Upgrade:
                if (upgradeLevels.ContainsKey(card.name))
                    upgradeLevels[card.name] = Mathf.Min(upgradeLevels[card.name] + 1, card.maxLevel);
                else
                    upgradeLevels[card.name] = 1;
                break;
        }
        AudioManager.Instance.Play(AudioManager.SoundType.Upgrade);
        Screen = "running";
        Time.timeScale = 1;
        UpgradeCanvas.SetActive(false);
    }

    void OnCardSelected(CardData selectedCard)
    {
        if (selectedCard != null)
            ApplyCard(selectedCard);
    }

    public void UpdateHearts()
    {
        heart1.sprite = playerHealth >= 1 ? fullHeartSprite : emptyHeartSprite;
        heart2.sprite = playerHealth >= 2 ? fullHeartSprite : emptyHeartSprite;
        heart3.sprite = playerHealth >= 3 ? fullHeartSprite : emptyHeartSprite;
    }

    public void TakeDamage(int amount)
    {
        playerHealth = Mathf.Clamp(playerHealth - amount, 0, 3);
        UpdateHearts();
        AudioManager.Instance.Play(AudioManager.SoundType.Hurt);
        if (playerHealth < 1)
        {
            deathScreenAnimator.Death();
            Invoke(nameof(ResetGame), 0.96f);
            Invoke("ReviveMask", 5f);
            deathScreenAnimator.Revive();
            //StartCoroutine(HandleDeathSequence());
        }
    }
    void ReviveMask()
    {
        deathScreenAnimator.Revive();
    }


    public void Heal(int amount)
    {
        playerHealth = Mathf.Clamp(playerHealth + amount, 0, 3);
        UpdateHearts();
    }

    private IEnumerator HandleDeathSequence()
    {
        yield return new WaitForSecondsRealtime(5f); // Wait before sliding

        // Start at center of screen
        Vector3 centerPos = new Vector3(0, deathMask.transform.position.y, 0);
        deathMask.transform.position = centerPos;

        float elapsed = 0f;

        while (elapsed < maskLerpDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / maskLerpDuration);
            deathMask.transform.position = Vector3.Lerp(centerPos, maskEndPos, t);
            yield return null;
        }

        // Teleport to the left of screen
        deathMask.transform.position = maskStartPos;

        // Reset game state
        Screen = "menu";
        Time.timeScale = 1f;

        menuCanvas?.SetActive(true);
        pauseCanvas?.SetActive(false);
        UpgradeCanvas?.SetActive(false);
    }

}
