using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow : MonoBehaviour
{
    public Transform firePoint;
    public GameObject arrow;
    public float cooldownTime = 1.0f; // Cooldown time in seconds
    private float lastShotTime = -Mathf.Infinity; // Tracks the time of the last shot

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G) && Time.time >= lastShotTime + cooldownTime)
        {
            Shoot();
            lastShotTime = Time.time; // Update the time of the last shot
        }
    }

    void Shoot()
    {
        Instantiate(arrow, firePoint.position, firePoint.rotation);
    }
}
