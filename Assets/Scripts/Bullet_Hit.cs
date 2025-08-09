using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Bullet_Hit : MonoBehaviour
{
    public AudioClip Hitsound;

    public int damage = 20;
    public Rigidbody2D rbbullet;


/*
 * Method that triggers when the zombie hits something it can hit
 */
    void OnTriggerEnter2D(Collider2D collision)
    {
        // Finding the script that has the takeDamage function and the rigibody of the player
        Zombie zombie = collision.GetComponent<Zombie>();
        Rigidbody2D rbZombie = collision.GetComponent<Rigidbody2D>();

        if (zombie != null)
        {
            // Dealing damage to the player
            zombie.AudioSource.PlayOneShot(Hitsound);
            zombie.takeDamage(10);
            Destroy(gameObject);

        }
        else
        {
            Destroy(gameObject);
        }
    }
    
}