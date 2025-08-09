using JetBrains.Annotations;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class WaveSpawner : MonoBehaviour
{
    // List where you can put in zombies that are spawnable
    public List<SpawnableZombies> zombies = new List<SpawnableZombies>();
    // Number of the currentwave
    public int currentWave;
    // How many zombies the wave can spawn
    [SerializeField] private int waveValue;
    // List to store all the zombies that are going to be spawned th wave
    private List<GameObject> zombiesToSpawn = new List<GameObject>();
    // The basic amount of items spawned
    public int baseItemValue;
    // Minimal amount of items that should be spawned
    public int minValue;
    // How many items are spawned during a specific day
    [SerializeField] private int dayItemsValue;
    // List to put in spawnable items
    public List<SpawnableItems> items = new List<SpawnableItems>();
    // List of items that are going to be spawned
    private List<GameObject> itemsToSpawn = new List<GameObject>();

    // The amount of each type of zombies
    private int amountOfZombie0;
    private int amountOfZombie1;
    private int amountOfZombie2;
    // Variabel of the spawnlist being the current type of zombie
    private float currentPercentage;
    // Test variabels
    private float percentageOfZombie0;
    private float percentageOfZombie1;
    private float percentageOfZombie2;

    // The amount of each type of item this day
    [SerializeField] private int amountOfItem0;
    [SerializeField] private int amountOfItem1;
    // Percentage of the wave being the current item
    private float currentItemPercentage;
    
    // Boolean to know if it is day or night
    public bool night;
    // The time of the wave
    public int dayDuration;
    [SerializeField] private float dayTimer;

    // Sun rise and Sun set variabels
    public Volume ppVolume;
    public bool sunRise = false;
    public bool sunSet = false;

    // The time between spawning two zombies
    public float spawnInterval;
    private float spawnTimer;
    // The spawnlocation for zombies
    public List<Transform> spawnLocations = new List<Transform>();
    // The time between spawning items
    public float spawnItemInterval;
    private float spawnItemTimer;
    // The spawnlocation for the items
    public List<itemSpawnLoc> itemSpawnLocation = new List<itemSpawnLoc>();

    public Player player;

    public HUD hud;

    // Start is called before the first frame update
   void awake()
   {
       QualitySettings.vSyncCount = 2;
   }
   
    void Start()
    {
        // Making sure we start in the night, when the game begins
        night = true;
        // Making sure its dark at the beginning of the game
        ppVolume.weight = 1;
        // Generate the first wave
        GenerateWave();
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        if (sunRise || sunSet)
        {
            sunRiseSet();
        } 
        else if (night)
        {
            duringNight();
        } 
        else
        {
            duringDay();
        }
    }
     /*
      * Method that creates the current wave
      */
    private void GenerateWave()
    {
        // Adjust the wave number
        currentWave += 1;

        
        // Give the wave value
        waveValue = currentWave * 10;
        GenerateEnemies();
    }

    /*
     * Method that puts different zombies in a list which can then be spawned
     */
    private void GenerateEnemies()
    {
        List<GameObject> generatedZombies = new List<GameObject>();
        //Resetting the count of types of zombies in wave
        amountOfZombie0 = 0;
        amountOfZombie1 = 0;
        amountOfZombie2 = 0;
        while (waveValue > 0)
        {
            // We get a random zombie from the list of zombies that could be spawned
            int randomZombieId = Random.Range(0, zombies.Count);
            // Saving the cost of the random zombie
            int randomZombieCost = zombies[randomZombieId].spawnCost;


            // Check if the zombie cost of the randomly choosen zombie isn't to high
            if (zombieAllowed(randomZombieId, generatedZombies))
            {
                // Add the zombie to a list
                generatedZombies.Add(zombies[randomZombieId].zombiePrefab);
                waveValue -= randomZombieCost;

                // Counting how many of which type we already have in the current list
                switch (randomZombieId)
                {
                    case 0:
                        amountOfZombie0++;
                        percentageOfZombie0 = currentPercentage;
                        break;
                    case 1:
                        amountOfZombie1++;
                        percentageOfZombie1 = currentPercentage;
                        break;
                    case 2:
                        amountOfZombie2++;
                        percentageOfZombie2 = currentPercentage;
                        break;
                    default:
                        break;
                }
            }
            else if (waveValue <= 0)
            {
                break;
            }
        }
        zombiesToSpawn.Clear();
        zombiesToSpawn = generatedZombies;

    }

    private bool zombieAllowed(int zombieId, List<GameObject> chosenZombies)
    {
        // Saving the cost of the random zombie
        int zombieCost = zombies[zombieId].spawnCost;
        // Checking if it is allowed to spawn this wave
        int waveCheck = zombies[zombieId].waveCountSpawn;
        // Check what percentage the zombie should be of the total
        int percentageZombie = zombies[zombieId].percentageOfWave;
        // How many of the current zombie we have
        int alreadyInList;
        switch (zombieId)
        {
            case 0:
                alreadyInList = amountOfZombie0;
                break;
            case 1:
                alreadyInList = amountOfZombie1;
                break;
            case 2:
                alreadyInList = amountOfZombie2;
                break;
            default:
                alreadyInList = 0;
                break;
        }
        int zombiesInList = chosenZombies.Count;
        if (zombiesInList <= 0)
        {
            zombiesInList++;
        }

        currentPercentage = (alreadyInList / (float)zombiesInList) * 100;

        if (waveValue - zombieCost >= 0 && waveCheck <= currentWave && currentPercentage <= percentageZombie)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    /*
     * Method that spawns in the zombies in the zombiesToSpawn list
     */
    private void spawnZombies()
    {
        // We take a random spawn location 
        int spawnLocationId = UnityEngine.Random.Range(0, spawnLocations.Count);
        // We spawn the first zombie in the list on that location
        Instantiate(zombiesToSpawn[0], spawnLocations[spawnLocationId].position, Quaternion.identity);
        // We remove the spawned zombie from the list
        zombiesToSpawn.RemoveAt(0);
    }

    /*
     * Method does everything that has to happen during the day
     */
    private void duringNight()
    {
        if (spawnTimer <= 0)
        {
            // Check if there are still zombies to spawn
            if (zombiesToSpawn.Count > 0)
            {
                // Spawn the zombies
                spawnZombies();
                spawnTimer = spawnInterval;
            }
            else
            {
                // We look for all the gameobjects with the Enemy tag and when there are none the nigth ends and the sunrixe begins.
                GameObject[] zombiesAlive = GameObject.FindGameObjectsWithTag("Enemy");
                if (zombiesAlive.Length <= 0)
                {
                    GameObject[] ItemsLeft = GameObject.FindGameObjectsWithTag("Item");
                    foreach (GameObject current in ItemsLeft)
                    {
                        Destroy(current);
                    }
                    foreach (itemSpawnLoc current in itemSpawnLocation)
                    {
                        current.itemOnSpawn = false;
                    }
                    night = false;
                    sunRise = true;
                    generateItems();
                }
            }
        }
        else
        {
            spawnTimer -= Time.fixedDeltaTime;
        }
    }

    /*
     * Method that takes care of evrything during the day
     */
    private void duringDay()
    {

        if (dayTimer <= 0)
        {
            // Adjust the players hunger
            player.hungerDecrease();
            // When day is over we generate the new wave of zombies
            night = true;
            sunSet = true;
            
            GenerateWave();
        }
        else
        {
            if (spawnItemTimer <= 0)
            {
                if(itemsToSpawn.Count > 0)
                {
                    spawnItem();
                    spawnItemTimer = spawnItemInterval;
                }
            }
            else
            {
                spawnItemTimer -= Time.fixedDeltaTime;
            }
            dayTimer -= Time.fixedDeltaTime;
        }
    }

    private void generateItems()
    {
        amountOfItem0 = 0;
        amountOfItem1 = 0;

        // Determening how many items should be spawned
        dayItemsValue = baseItemValue - (5 * (currentWave / 2));
        
        List<GameObject> generatedItems = new List<GameObject>();
        while (dayItemsValue > 0)
        {
            // We get a random item
            int randomItemId = Random.Range(0, items.Count);
            int randomItemCost = items[randomItemId].spawnCost;

            // Check if we still have enough value
            if (itemAllowed(randomItemId, generatedItems))
            {
                // Add item to the list
                generatedItems.Add(items[randomItemId].itemPrefab);
                dayItemsValue -= randomItemCost;

                switch(randomItemId)
                {
                    case 0:
                        amountOfItem0++;
                        break;
                    case 1:
                        amountOfItem1++;
                        break;
                    default:
                        break;
                }
            }
            else if (dayItemsValue <= 0)
            {
                break;
            }

            
        }
        itemsToSpawn.Clear();
        itemsToSpawn = generatedItems;

    }

    private bool itemAllowed(int itemId, List<GameObject> chosenItems)
    {
        int itemCost = items[itemId].spawnCost;
        int percentageOfItem = items[itemId].percentageOfItems;
        int howManyOfItem = 0;
        switch(itemId)
        {
            case 0:
                howManyOfItem = amountOfItem0;
                break;
            case 1:
                howManyOfItem = amountOfItem1;
                break;
            default:
                break;
        }
        int itemsInList = chosenItems.Count;
        if(itemsInList >= 0) 
        {
            itemsInList++;
        }

        currentPercentage = howManyOfItem / (float)itemsInList *100;

        if(dayItemsValue - itemCost >= 0 && currentPercentage <= percentageOfItem)
        {
            return true;
        }
        else
        {
            return false;
        }

    }
    
    private void spawnItem()
    {
        int randomItemSpawnId;
        do
        {
            // Take a random item spawnlocation
            randomItemSpawnId = Random.Range(0, itemSpawnLocation.Count);
        } while (itemSpawnLocation[randomItemSpawnId].itemOnSpawn);
        itemSpawnLocation[randomItemSpawnId].itemOnSpawn = true;
        // Spawn the item
        Instantiate(itemsToSpawn[0], itemSpawnLocation[randomItemSpawnId].location.position, Quaternion.identity);
        // Remove spawned item from list
        itemsToSpawn.RemoveAt(0);
    }

    /*
     * Method that controls the lightning, when a wave ends. 
     * Makes it visualy go from night to day and from day to night.
     */
    private void sunRiseSet()
    {
        if (sunRise)
        {
            // Change the weight of the volume over time
            ppVolume.weight -= Time.fixedDeltaTime;
            if (ppVolume.weight <= 0)
            {
                // Stop the sun rise period
                sunRise = false;
                // Make sure the daytimer starts at the lenght of the given duration
                dayTimer = dayDuration;
            }
        }
        if (sunSet)
        {
            ppVolume.weight += Time.fixedDeltaTime;
            if (ppVolume.weight >= 1)
            {
                // Stop the sun set period
                sunSet = false;
            }
        }

        
    }
    private void Update()
    {
        hud.timeOfDay(currentWave);
        hud.isItDay(night);
        hud.timeTillNight(dayTimer);
    }

}


/*
 * Class for zombie prefabs and associated cost which can then be stored in the zombies list
 */
[System.Serializable]
public class SpawnableZombies
{
    public GameObject zombiePrefab;
    public int spawnCost;
    public int waveCountSpawn;
    public int percentageOfWave;
}

[System.Serializable]
public class SpawnableItems
{
    public GameObject itemPrefab;
    public int spawnCost;
    public int percentageOfItems;
}

[System.Serializable]
public class itemSpawnLoc
{
    public Transform location;
    public bool itemOnSpawn = false;
}
