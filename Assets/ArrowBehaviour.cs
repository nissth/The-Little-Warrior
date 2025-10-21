using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowBehaviour : MonoBehaviour
{
    Rigidbody2D rb;
    private float arrowSpeed = 2f;
    private float endTime = 1f;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.velocity = transform.right * arrowSpeed;
        Destroy(gameObject, endTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Villain"))
        {
            Villain villain = collision.GetComponent<Villain>();
            if (villain != null)
            {
                villain.TakeArrowDamage();
            }
            Destroy(gameObject);
        }
        else if (collision.CompareTag("Ground"))
            Destroy(gameObject);
    }
}
