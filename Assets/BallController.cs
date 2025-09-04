using System;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class BallController : MonoBehaviour
{
    [Header("Kick Settings")]
    public float kickPower = 12f;
    public LineRenderer dragLine;

    [Header("Game Stats")]
    public int coinCount = 0;
    public float playerHealth = 3;
    private int bonusFactor = 1;
    private float bonusTimer = 0f;

    private Rigidbody2D body;
    private Vector2 dragStart;

    public UI_Controller uI_;

    public Skin skin;

    private SpriteRenderer spriteRenderer;

    public SpriteRenderer Backgrand_image;

    public GameManager gameManager;
    private void Awake()
    {
        uI_.lifeText.text = playerHealth.ToString();
        uI_.scoreText.text = coinCount.ToString();


        if (PlayerPrefs.HasKey("PurchaseLifes") )
            {
                if(PlayerPrefs.GetFloat("PurchaseLifes") != 0)
                {
                    playerHealth = PlayerPrefs.GetFloat("PurchaseLifes");
    
                    PlayerPrefs.SetFloat("PurchaseLifes", 0);
                coinCount = gameManager.playerData.score ;
                transform.position = gameManager.playerData.position;


                uI_.lifeText.text = playerHealth.ToString();
                uI_.scoreText.text = coinCount.ToString();

                if (skin != null && spriteRenderer != null)
                {
                    if (coinCount >= skin.level_4.score && skin.level < 4)
                    {
                        skin.level = 4;
                        spriteRenderer.sprite = skin.level_4.sprite;
                        Backgrand_image.sprite = skin.level_4.Backgrand;
                    }
                    if (coinCount >= skin.level_3.score && skin.level < 3)
                    {
                        skin.level = 3;
                        spriteRenderer.sprite = skin.level_3.sprite;
                        Backgrand_image.sprite = skin.level_3.Backgrand;
                    }
                    if (coinCount >= skin.level_2.score && skin.level < 2)
                    {
                        skin.level = 2;
                        spriteRenderer.sprite = skin.level_2.sprite;
                        Backgrand_image.sprite = skin.level_2.Backgrand;
                    }
                }

            }
            }
          


        spriteRenderer = GetComponent<SpriteRenderer>();
        body = GetComponent<Rigidbody2D>();
        if (dragLine != null) dragLine.positionCount = 0;
    }

    void Update()
    {
        HandleTouch();

        if (bonusTimer > 0f)
        {
            bonusTimer -= Time.deltaTime;
            if (bonusTimer <= 0f)
            {
                bonusFactor = 1;
                //Debug.Log("⏱️ Bonus ended");
            }
        }

    
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                SceneManager.LoadScene("Menu");
            }
    }

    void HandleTouch()
    {
        if (Input.touchCount == 0) return;

        Touch touch = Input.GetTouch(0);
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(touch.position);

        switch (touch.phase)
        {
            case TouchPhase.Began:
                dragStart = worldPos;
                if (dragLine != null)
                {
                    dragLine.positionCount = 1;
                    dragLine.SetPosition(0, dragStart);
                }
                break;

            case TouchPhase.Moved:
                if (dragLine != null)
                {
                    dragLine.positionCount = 2;
                    dragLine.SetPosition(1, worldPos);
                }
                break;

            case TouchPhase.Ended:
                Vector2 dragEnd = worldPos;
                Vector2 force = (dragEnd - dragStart).normalized * Vector2.Distance(dragEnd, dragStart) * kickPower;
                body.velocity = Vector2.zero;
                body.AddForce(force, ForceMode2D.Impulse);

                if (dragLine != null) dragLine.positionCount = 0;
                break;
        }
    }


    public void updat_coins()
    {
        coinCount += 1 * bonusFactor;
        uI_.scoreText.text = coinCount.ToString();
        // بررسی سطح و تغییر اسپرایت
        if (skin != null && spriteRenderer != null)
        {
            if (coinCount >= skin.level_4.score && skin.level < 4)
            {
                skin.level = 4;
                spriteRenderer.sprite = skin.level_4.sprite;
                Backgrand_image.sprite = skin.level_4.Backgrand;
            }
             if (coinCount >= skin.level_3.score && skin.level < 3)
            {
                skin.level = 3;
                spriteRenderer.sprite = skin.level_3.sprite;
                Backgrand_image.sprite = skin.level_3.Backgrand;
            }
             if (coinCount >= skin.level_2.score && skin.level < 2)
            {
                skin.level = 2;
                spriteRenderer.sprite = skin.level_2.sprite;
                Backgrand_image.sprite = skin.level_2.Backgrand;
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.collider.CompareTag("coin"))
        {
            updat_coins();

            Destroy(collision.gameObject);
        }
        else if (collision.collider.CompareTag("time"))
        {
            EnableBonus(3, 10f);
            Destroy(collision.gameObject);
        }
        else if (collision.collider.CompareTag("bomb"))
        {
            playerHealth -= 1;

            if(playerHealth <= 0 )
            {
                reset_game();
            }
            uI_.lifeText.text = playerHealth.ToString();
            if (playerHealth < 0) playerHealth = 0;
            Destroy(collision.gameObject);
        }
        else if (collision.collider.CompareTag("hart"))
        {
            playerHealth += 1;
            uI_.lifeText.text = playerHealth.ToString();
            Destroy(collision.gameObject);
        }
    }

    private void reset_game()
    {
        int currentScore = coinCount;

        Vector3 currentPosition = transform.position;

        GameManager.Instance.OnPlayerDeath(currentScore, currentPosition);

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Destroy(collision.gameObject);
    }
    void EnableBonus(int multiplier, float time)
    {
        bonusFactor = multiplier;
        bonusTimer = time;
        //Debug.Log($"⚡ Bonus x{bonusFactor} for {time} seconds");
    }
}
