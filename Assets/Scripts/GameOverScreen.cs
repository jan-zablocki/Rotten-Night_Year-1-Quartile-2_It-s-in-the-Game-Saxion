using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverScreen : MonoBehaviour
{
    public TextMeshProUGUI waveSurvivedText;

    public void Setup(int waveNumber)
    {
        gameObject.SetActive(true);
        waveSurvivedText.text = "Survived " + (waveNumber - 1).ToString()  + " nights";
    }
}
