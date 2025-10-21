using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{   
    // Movement variables
    public float moveSpeed = 0.25f;
    public float jumpForce = 1f;
    private bool isGrounded;
    private bool facingRight = true;
    public Vector2 respawnPosition = new Vector2(0, 0);
    public Button rightArrow;
    public Button leftArrow;

    // Health variable
    private int playerHealth = 3;

    // Life management variables
    public int maxLives = 3;
    private int currentLives;

    public Image[] lifeIcons;  
    public Sprite fullHeart;
    public Sprite emptyHeart;
    private float waterDamageCooldown = 1f;
    private bool _canWaterDamage = true;

    // Components
    private Rigidbody2D rb;
    private bool isHolding;
    private bool isLeft = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Initialize lives
        currentLives = maxLives;
        UpdateLivesUI();
    }

    private void OnEnable()
    {
        rightArrow.onClick.AddListener(moveright);
        leftArrow.onClick.AddListener(moveleft);
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        // Determine which button is pressed based on the event data
        GameObject clickedButton = eventData.pointerPress;

        if (clickedButton.name == "Left")
        {
            isLeft = true;
            isHolding = true;
        }
        else if (clickedButton.name == "Right")
        {
            isLeft = false;
            isHolding = true;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // Stop the action when the button is released
        isHolding = false;
    }

    private void moveleft()
    {
        Move(-1);
    }

    private void moveright()
    {
        Move(1);
    }

    private void Update()
    {
        // Handle horizontal movement
        float moveInput = Input.GetAxis("Horizontal");
        if (moveInput != 0)
        {
            Move(moveInput);
        }
        if (isHolding)
        {
            if (isLeft)
            {
                Move(1);
            }
            else
            {
                Move(-1);
                
            }
        }
  

        if (moveInput > 0 && !facingRight)
        {
            Flip();
        }
        else if (moveInput < 0 && facingRight)
        {
            Flip();
        }

        // Jumping
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            isGrounded = false;
        }
        if (!_canWaterDamage)
        {
            waterDamageCooldown -= Time.deltaTime;
        }
        if(waterDamageCooldown<=0)
        {
            _canWaterDamage = true;
            waterDamageCooldown = 1;
        }
    }

    private void Move(float moveInput)
    {
        Debug.Log(moveInput);
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
    }

    public void TakeDamage()
    {
        playerHealth -= 1;
        if (currentLives <= 0)
        {
            GameOver();
        }
        if (playerHealth == 0)
        {
            currentLives -= 1;
            UpdateLivesUI();
            RespawnPlayer();
            playerHealth = 3;
        }
        
    }
    private void UpdateLivesUI()
    {
        for (int i = currentLives; i < lifeIcons.Length; i++)
        {
            lifeIcons[i].sprite = emptyHeart;
            if (i < currentLives)
            {
                lifeIcons[i].sprite = fullHeart;
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = true;
        if (collision.gameObject.CompareTag("Villain"))
            TakeDamage();
        if (collision.gameObject.CompareTag("Water") && _canWaterDamage)
            TakeWaterDamage();
    }
    private void TakeWaterDamage()
    {
        currentLives --;
        _canWaterDamage = false; 
        if (currentLives <= 0)
        {
            GameOver();
        }
        UpdateLivesUI();
        RespawnPlayer();
    }

    private void Flip()
    {
        facingRight = !facingRight;
        transform.Rotate(new Vector3(0, 180, 0));
    }

    void RespawnPlayer()
    {
        transform.position = new Vector3(respawnPosition.x, respawnPosition.y, transform.position.z);
    }
    public void GameOver()
    {
        SceneManager.LoadScene("GameOver");
    }

}
