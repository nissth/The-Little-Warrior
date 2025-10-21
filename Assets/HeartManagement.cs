using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HeartManagement : MonoBehaviour
{
    public int maxLives = 3;
    private int currentLives;

    public Image[] lifeIcons;  // Array of heart images to represent lives
    public Sprite fullHeart;
    public Sprite emptyHeart;

    private void Start()
    {
        currentLives = maxLives;
        UpdateLivesUI();
    }

    public void LoseLife()
    {
        currentLives--;

        if (currentLives <= 0)
        {
            // Game Over logic here
            Debug.Log("Game Over!");
        }
        else
        {
            Debug.Log("Life lost! Remaining lives: " + currentLives);
        }

        UpdateLivesUI();
    }

    private void UpdateLivesUI()
    {
        for (int i = 0; i < lifeIcons.Length; i++)
        {
            if (i < currentLives)
            {
                lifeIcons[i].sprite = fullHeart;
            }
            else
            {
                lifeIcons[i].sprite = emptyHeart;
            }
        }
    }
}
