using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class zombieMeleeAttack : MonoBehaviour
{
    public int damage = 10;
    public Rigidbody2D rbZombie;
    public float knockbackForce = 5f;
    public AudioClip oof;
    Player player;
    Rigidbody2D rbPlayer;
    public bool hittingPlayer = false;

    

    /*
     * Method that triggers when the zombie hits something it can hit
     */
    private void Start()
    {
        

    }

    private void Update()
    {
        
        if (hittingPlayer && !player.invincible)
        {
            
            // Dealing damage to the player
            // *insert roblox oof
            player.AudioSource.PlayOneShot(oof);
            player.takeDamage(damage, rbZombie);

            // Knockback the player
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Finding the script that has the takeDamage function and the rigibody of the player
        player = collision.GetComponent<Player>();
        rbPlayer = collision.GetComponent<Rigidbody2D>();
        if(player != null)
        {
            hittingPlayer = true;
        }
        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        player = collision.GetComponent<Player>();
        if (player != null)
        {
            hittingPlayer = false;
        }
    }
    private void gettingKnockedback(Rigidbody2D rbPlayer)
    {
        Vector2 difference = rbPlayer.transform.position - transform.position;
        difference = difference.normalized * knockbackForce;
        rbPlayer.transform.position = new Vector2(transform.position.x + difference.x, transform.position.y + difference.y);
    }

  


}