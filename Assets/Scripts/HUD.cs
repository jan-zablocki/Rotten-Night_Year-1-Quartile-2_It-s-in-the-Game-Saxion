using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUD : MonoBehaviour
{
    //Initializing all of the floats and intigers 
    private float maxHealth;
    private float currentHealth;
    private float bulletCount;
    private float maxBulletCount;
    private int dayCount;
    private int secondsRemaining;
    private int medKitOwned;
    private int survivaltKitOwned;
    private int currentHunger;
    public int satisfiedHunger = 40;
    public int hungryHunger = 20;

    //Initializng all of the booleion (however you write this thing)
    private bool currentlyReloading;
    private bool nightTime;

    //Allows to link elements of the HUD with this script
    public Slider slider;
    public TextMeshProUGUI healthBarText;
    public TextMeshProUGUI ammoText;
    public TextMeshProUGUI reloadingText;
    public TextMeshProUGUI timeOfDayText;
    public TextMeshProUGUI timeTillNightText;
    public TextMeshProUGUI medKitCountText;
    public TextMeshProUGUI survivalKitCountText;
    public TextMeshProUGUI hungerStatusText;

    // Healthbar code

    //Sets max value of the slider and the text
    public void SetMaxHealth(int health)
    {
        //Sets the values
        slider.maxValue = health;
        maxHealth = health;
    }

    //Changes the health value in the slider and text.
    public void SetHealth(int health, int currentMaxHealth)
    {
        //Updates the values
        slider.value = health;
        currentHealth = slider.value;
        maxHealth = currentMaxHealth;

        //Updates the text
        healthBarText.SetText($"Health: {currentHealth}/{maxHealth}");
    }

    //Ammo Code

    //Checks is the gun is being reloaded
    public void Reloading(bool reload)
    {   
        currentlyReloading = reload;
    }

    //Sets the max bullet count
    public void setMaxBulletCount(int bullets)
    {
        maxBulletCount = bullets;
    }

    //Sets the current bullet count
    public void setBulletCount(int bullets)
    {
        bulletCount = bullets;
    }

    //Wave and Time Code

    //Keeps track of the day count from WaveSpawner script
    public void timeOfDay(int day)
    {
        dayCount = day;
    }

    //Keeps track of day or night time from the WaveSpawner script
    public void isItDay(bool time)
    {
        nightTime = time;
    }

    //Coverts float seconds to intigers and keeps track of seconds remaining in the round from the WaveSpawner script
    public void timeTillNight(float seconds)
    {
        secondsRemaining = (int)Mathf.Round(seconds);
    }

    //Keeps track of how many medKits the player has
    public void getItemMedKitCount(int medKitValue)
    {
        medKitOwned = medKitValue;
    }

    //Keeps track of how many survivalKits the player has
    public void getItemSurvivalKitCount(int survivalKitValue)
    {
        survivaltKitOwned = survivalKitValue;
    }

    //Keeps track of players hunger stat
    public void getPlayerHungerLevel(int hunger)
    {
        currentHunger = hunger;
    }

    //Updates the HUD
    private void Update()
    {
        //Runs if the gun is being reloaded
        if (currentlyReloading == true)
        {
            //Sets the text to "Reloading..." and displays both bullet count and the text in grey
            ammoText.SetText($"<color=grey>{bulletCount} / {maxBulletCount}</color>");
            reloadingText.SetText($"<color=grey>Reloading...</color>");
        }
        //Runs if its not being reloaded
        else
        {
            //Sets text to ammo and displayed current bullet count
            reloadingText.SetText($"Ammo");
            ammoText.SetText($"{bulletCount} / {maxBulletCount}");
        }

        //Runs if its day time
        if (!nightTime)
        { 
            timeOfDayText.SetText($"Day {dayCount}");
            timeTillNightText.SetText($"Time till nightfall: {secondsRemaining}");
        }
        //Runs if its NOT day (aka. night) time
        else
        {
            timeOfDayText.SetText($"Night {dayCount}");
            timeTillNightText.SetText($"");
        }

        //Updates the medKit and survivalKit values in the HUD
        medKitCountText.SetText($"{medKitOwned}");
        survivalKitCountText.SetText($"{survivaltKitOwned}");
       

        //If hunger is above satisfiedHunger number, the hunger text is "Hunger: Satisfied"
        if (currentHunger > satisfiedHunger)
        {
            hungerStatusText.SetText($"Hunger: Satisfied");
        }
        //If hunger is above hungryHunger number, the hunger text is "Hunger: Hungry"
        else if (currentHunger > hungryHunger)
        {
            hungerStatusText.SetText($"Hunger: Hungry");
        }
        //If hunger is below any set number, the hunger text is "Hunger: Starving"
        else
        {
            hungerStatusText.SetText($"Hunger: Starving");
        }

    }
}
