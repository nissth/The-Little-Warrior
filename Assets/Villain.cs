using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Villain : MonoBehaviour
{
    private float speed = 2.0f;              
    private float patrolTime = 2.0f;  
    private int villainHealth = 5;

    private float patrolTimer = 0f;         
    private int direction = 1;            
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Patrol();
    }

    void Patrol()
    {
        rb.velocity = new Vector2(direction * speed, rb.velocity.y);

        patrolTimer += Time.deltaTime;
        if (patrolTimer >= patrolTime)
        {
            direction *= -1;               
            patrolTimer = 0f;              

            Vector3 newScale = transform.localScale;
            newScale.x *= -1;
            transform.localScale = newScale;
        }
    }

    public void TakeArrowDamage()
    {
        villainHealth -= 1;
        if (villainHealth == 0)
        {
            Destroy(gameObject);
        }
    }
}
