using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 12f;

    [SerializeField] private Transform spawnPoint;
    [SerializeField] private int totalGifts = 10;
    [SerializeField] private int totalGreetings = 2;
    [SerializeField] private int health = 3;
    [SerializeField] private float jumpDuration = 0.5f;
    [SerializeField] private float jumpScaleMultiplier = 1.4f;

    [SerializeField] private Sprite reindeerSprite;
    [SerializeField] private float reindeerSpeed = 12f;
    [SerializeField] private GameObject trapMessagePanel;

    [SerializeField] private GameObject elfStartPanel;
    [SerializeField] private GameObject santaQuestPanel;
    [SerializeField] private GameObject reindeerPanel;
    [SerializeField] private GameObject gingerbreadPanel;

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI greetingsText;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private Image[] hearts;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private string mainMenuSceneName = "Menu";

    [Header("Audio")]
    [SerializeField] private AudioClip giftSound;
    [SerializeField] private AudioClip heartSound;
    [SerializeField] private AudioClip snowballSound;
    [SerializeField] private AudioClip trapSound;
    [SerializeField] private AudioClip greetingSound;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private AudioSource audioSource;
    private Vector2 movement;
    private Vector3 originalScale;
    private int giftsCount = 0;
    private int greetingsCount = 0;
    private bool metReindeer = false;
    private bool metGingerbread = false;
    private bool isJumping = false;
    private bool isPaused = false;

    private void Start()
    {
        Time.timeScale = 1f;
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        originalScale = transform.localScale;

        if (spawnPoint != null)
        {
            transform.position = spawnPoint.position;
        }

        UpdateUI();
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (trapMessagePanel != null) trapMessagePanel.SetActive(false);
        if (santaQuestPanel != null) santaQuestPanel.SetActive(false);
        if (reindeerPanel != null) reindeerPanel.SetActive(false);
        if (gingerbreadPanel != null) gingerbreadPanel.SetActive(false);

        StartCoroutine(ShowElfStartMessage());
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool isGameOver = (winPanel != null && winPanel.activeSelf) || (losePanel != null && losePanel.activeSelf);
            if (!isGameOver)
            {
                if (isPaused)
                    ResumeGame();
                else
                    PauseGame();
            }
        }

        if (isPaused) return;

        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        if (Input.GetKeyDown(KeyCode.Space) && !isJumping)
        {
            StartCoroutine(JumpRoutine());
        }
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement.normalized * moveSpeed * Time.fixedDeltaTime);
    }

    public void PauseGame()
    {
        isPaused = true;
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    private IEnumerator JumpRoutine()
    {
        isJumping = true;
        transform.localScale = originalScale * jumpScaleMultiplier;

        yield return new WaitForSeconds(jumpDuration);

        transform.localScale = originalScale;
        isJumping = false;
    }

    private IEnumerator ShowTrapMessage()
    {
        if (trapMessagePanel != null)
        {
            trapMessagePanel.SetActive(true);
            yield return new WaitForSeconds(2.5f);
            trapMessagePanel.SetActive(false);
        }
    }

    private IEnumerator ShowElfStartMessage()
    {
        if (elfStartPanel != null)
        {
            elfStartPanel.SetActive(true);
            yield return new WaitForSeconds(3.5f);
            elfStartPanel.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Gift"))
        {
            giftsCount++;
            PlaySound(giftSound);
            Destroy(collision.gameObject);
            UpdateUI();

            if (giftsCount >= totalGifts && winPanel != null)
            {
                winPanel.SetActive(true);
                Time.timeScale = 0f;
            }
        }
        else if (collision.CompareTag("FakeGift"))
        {
            PlaySound(trapSound);
            Destroy(collision.gameObject);

            if (spriteRenderer != null && reindeerSprite != null)
            {
                spriteRenderer.sprite = reindeerSprite;
            }

            moveSpeed = reindeerSpeed;
            StartCoroutine(ShowTrapMessage());
        }
        else if (collision.CompareTag("Snowball") && !isJumping)
        {
            health--;
            PlaySound(snowballSound);
            Destroy(collision.gameObject);
            UpdateUI();

            if (health > 0 && spawnPoint != null)
            {
                transform.position = spawnPoint.position;
            }
            else if (health <= 0 && losePanel != null)
            {
                losePanel.SetActive(true);
                Time.timeScale = 0f;
            }
        }
        else if (collision.CompareTag("Heart"))
        {
            int maxHealth = (hearts != null && hearts.Length > 0) ? hearts.Length : 5;
            if (health < maxHealth)
            {
                health++;
                PlaySound(heartSound);
                Destroy(collision.gameObject);
                UpdateUI();
            }
        }
        else if (collision.CompareTag("Santa") && santaQuestPanel != null)
        {
            santaQuestPanel.SetActive(true);
        }
        else if (collision.CompareTag("Reindeer"))
        {
            if (reindeerPanel != null) reindeerPanel.SetActive(true);

            if (!metReindeer)
            {
                metReindeer = true;
                greetingsCount++;
                PlaySound(greetingSound);
                UpdateUI();
            }
        }
        else if (collision.CompareTag("Gingerbread"))
        {
            if (gingerbreadPanel != null) gingerbreadPanel.SetActive(true);

            if (!metGingerbread)
            {
                metGingerbread = true;
                greetingsCount++;
                PlaySound(greetingSound);
                UpdateUI();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Santa") && santaQuestPanel != null)
        {
            santaQuestPanel.SetActive(false);
        }
        else if (collision.CompareTag("Reindeer") && reindeerPanel != null)
        {
            reindeerPanel.SetActive(false);
        }
        else if (collision.CompareTag("Gingerbread") && gingerbreadPanel != null)
        {
            gingerbreadPanel.SetActive(false);
        }
    }

    public void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "Gifts: " + giftsCount + " / " + totalGifts;
        if (greetingsText != null) greetingsText.text = "Greetings: " + greetingsCount + " / " + totalGreetings;
        if (healthText != null) healthText.text = "HP: " + health;

        if (hearts != null)
        {
            for (int i = 0; i < hearts.Length; i++)
            {
                if (hearts[i] != null)
                {
                    hearts[i].enabled = i < health;
                }
            }
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
