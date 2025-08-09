using System.Collections;
using UnityEngine;


public class Player : MonoBehaviour
{
    private GameObject AudioPlayer;

    public AudioSource AudioSource;

    // The maxHealth a player can have
    public int maxHealth = 100;
    // The maximum amount of maxHealth a player can have
    [SerializeField] private int maxMaxHealth;

    // The health the player has at the current moment
    public int currentHealth;
    // The max hunger the player can have
    public int maxHunger = 50;
    // The hunger the player ahs at the current moment
    public int currentHunger;
    // Check if the player has eaten in the current wave
    public bool hasEaten;

    public bool invincible = false;

    public Rigidbody2D rbPlayer;

    public GameController gameController;

    public HUD hud;

    public AudioClip deathScream;

    // Start is called before the first frame update
    void Start()
    {
        gameObject.SetActive(true);
        AudioPlayer = GameObject.FindGameObjectWithTag("worldlayer");
        // Making sure that the health of the player is maxed at the start of the game
        maxMaxHealth = maxHealth;
        currentHealth = maxHealth;
        currentHunger = maxHunger;

        hud.SetMaxHealth(maxHealth);
        hud.SetHealth(currentHealth, maxHealth);
    }

    public void healthRegen(int healthRegened)
    {
        currentHealth += healthRegened;
        if(currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        hud.SetHealth(currentHealth, maxHealth);
    }

    public void hungerRegen(int hungerRegened)
    {
        hasEaten = true;
        currentHunger += hungerRegened;
        maxHealth += 20;
        if (maxHealth > maxMaxHealth)
        {
            maxHealth = maxMaxHealth;
        }
        if (currentHunger > maxHunger)
        {
            currentHunger = maxHunger;
        }
        hud.SetHealth(currentHealth, maxHealth);
    }

    public void hungerDecrease()
    {
        if(!hasEaten)
        {
            currentHunger -= 10;
   
            if (currentHunger <= 30 && maxHealth > 10)
            {
                maxHealth -= 20;
                if(currentHealth > maxHealth)
                {
                    currentHealth = maxHealth;
                }
                hud.SetHealth(currentHealth, maxHealth);
            }
            // Player dies if his hunger reaches zero
            if (currentHunger == 0)
            {
                Died();
            }
              
        } else
        {
            hasEaten = false;
        }
    }

    /*
     * Method that takes care of everything that has to happen when the player gets damaged
     */
    public void takeDamage(int damage, Rigidbody2D enemy)
    {
        StartCoroutine(InvincibleTimer());
        // Subtract the damage from the players health
        currentHealth = currentHealth - damage;

        hud.SetHealth(currentHealth, maxHealth);

        // If the players health reaches 0 it should die
        if (currentHealth <= 0)
        {
            AudioSource = AudioPlayer.GetComponent<AudioSource>();
            AudioSource.PlayOneShot(deathScream);
            Died();
        }
    }

    public IEnumerator InvincibleTimer()
    {
        invincible = true;
        yield return new WaitForSeconds(1f);
        invincible = false;
    }

    /*
     * Method that takes care of the things that happen when the player dies
     */
    void Died()
    {
        Debug.Log("Player has died");
        gameObject.SetActive(false);
        gameController.gameOver();
        gameController.isDead = true;
    }

    private void Update()
    {
        hud.getPlayerHungerLevel(currentHunger);
    }
}