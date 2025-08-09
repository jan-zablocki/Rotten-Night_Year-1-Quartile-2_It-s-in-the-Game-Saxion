using System.Collections;
using UnityEngine;
using Pathfinding;

public class Zombie : MonoBehaviour
{
    public GameObject AudioPlayer;
    public int maxHealth = 100;
    public int currentHealth;
    public AudioSource AudioSource;
    private GameObject player;
    public AudioClip ZombieDeathAudio;
    public AudioClip hitmarker;
    public Rigidbody2D rb;
    private float weight;
    public float deltaWeight;
    [SerializeField] AIDestinationSetter destination;


    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        weight = rb.mass;
        rb.mass = weight + Random.Range(weight, weight + deltaWeight);
        AudioPlayer = GameObject.FindGameObjectWithTag("worldlayer");
        player = GameObject.FindGameObjectWithTag("Player");
        currentHealth = maxHealth;
        if (player != null)
        {
            destination.target = player.transform;
        }
    }

    public void takeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            AudioSource = AudioPlayer.GetComponent<AudioSource>();
            AudioSource.PlayOneShot(hitmarker);

            AudioSource.PlayOneShot(ZombieDeathAudio);
            Died();
        }
    }

    void Died()
    {
        Debug.Log("Zombie died");
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}