using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    public float health = 1f;
    public float armor = 1;
    public float initialArmor = 1f;
    public Text healthText;
    private void Update()
    {
        healthText.text = health.ToString();
        
    }


    public void TakeDamage(float amount)
    {

        FindObjectOfType<AudioManager>().Play("bruh");
        health -= amount * armor;
        if (health <= 0f)
        {
            Debug.Log("u ded");
            healthText.color = Color.red;
        }
    }
}
