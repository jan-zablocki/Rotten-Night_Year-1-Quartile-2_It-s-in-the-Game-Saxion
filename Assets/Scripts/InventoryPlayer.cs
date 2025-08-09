using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryPlayer : MonoBehaviour
{
    [SerializeField] private Player player;
    public HUD hud;
    public GameController gameController;

    //Variables to save how many items someone has.
    public int survivalKits = 0;
    public int medKits = 0;

    //Variables to change the effectiveness of the items
    [SerializeField] private int hungerRegenSurKits = 10;
    [SerializeField] private int healthRegenMedKits = 30;

    private bool pickingUp = false;
    [SerializeField] private float pickUpTime;

    private void Update()
    {
        // Check for input
        if (Input.GetKeyDown(KeyCode.Alpha1) && !gameController.isPaused)
        {
            if (survivalKits > 0)
            {
                player.hungerRegen(hungerRegenSurKits);
                Debug.Log("Used survivalkit");
                survivalKits--;
            }
        }

        if (Input.GetKeyDown(KeyCode.Alpha2) && !gameController.isPaused)
        {
            if (medKits > 0)
            {
                player.healthRegen(healthRegenMedKits);
                Debug.Log("Used medkit");
                medKits--;
            }
        }



        //Sends survivalKits & medKits values to the HUD
        hud.getItemMedKitCount(medKits);
        hud.getItemSurvivalKitCount(survivalKits);
    }

    /*
     * Method that gets called when you use a the medkit.
     */
    public void useMedKits(int currentHealth)
    {
        if (medKits > 0)
        {
            Debug.Log("Used medkit");
            player.currentHealth += healthRegenMedKits;
            if (player.currentHealth > player.maxHealth)
            {
                player.currentHealth = player.maxHealth;
            }
            medKits -= 1;
        }
    }

    /*
     * Method that gets called when you use a the survivalkit.
     */
    public void useSurvivalKits(int currentHunger)
    {
        if (survivalKits > 0)
        {
            Debug.Log("Used survivalkit");
            player.currentHunger += hungerRegenSurKits;
            player.hasEaten = true;
            if (player.currentHunger > player.maxHunger)
            {
                player.currentHunger = player.maxHunger;
            }
            survivalKits -= 1;
        }
    }

    /*
     * Method that pick ups the item.
     */
    private void OnTriggerEnter2D(Collider2D collision)
    {

        Item item = collision.gameObject.GetComponent<Item>();

        if (item != null)
        {
            if (!pickingUp)
            {
                Debug.Log("Picking up Item");
                StartCoroutine(pickingUpNum());
                Destroy(collision.gameObject);
                switch (item.nameItem)
                {
                    case "Medkit":
                        medKits += item.amount;
                        Debug.Log("Picked up medkit");
                        break;
                    case "Survivalkit":
                        survivalKits += item.amount;
                        Debug.Log("Picked up survivalkit");
                        break;
                    default:
                        break;
                }
            }
        }
    }

    IEnumerator pickingUpNum()
    {
        pickingUp = true;
        yield return new WaitForSeconds(pickUpTime);
        pickingUp = false;
    }

}