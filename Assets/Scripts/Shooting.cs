using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Media;
using System.Net;
using UnityEngine;

public class Shooting : MonoBehaviour
{
    public Transform Firepoint;
    public GameObject bulletPrefab;
    public AudioClip BulletAudio;
    public AudioClip ReloadAudio;
    public AudioSource AudioSource;
    public float bulletForce = 20f;
    private Boolean reloading = false;
    public int maxAmmo = 30;
    public int currenAmmo;
    public float ReloadTimer = 2;
    public HUD hud;
    public playerMovement PlayerMovement;
    public GameController gameController;
    private float reloadMovement = 3f;
    private IEnumerator reload()
    {
        AudioSource.PlayOneShot(ReloadAudio);
        print(" reloading..");
        reloading = true;
        hud.Reloading(reloading);
        PlayerMovement.playerSpeed = reloadMovement;
        yield return new WaitForSeconds(ReloadTimer);
        print("reloaded");
        PlayerMovement.playerSpeed = 7f;
        currenAmmo = maxAmmo;
        reloading = false;
        hud.Reloading(reloading);
    }

    void Shoot()
    {
        AudioSource.PlayOneShot(BulletAudio);
        GameObject tracer = Instantiate(bulletPrefab, Firepoint.position, Firepoint.rotation);
        Rigidbody2D rb = tracer.GetComponent<Rigidbody2D>();
        rb.AddForce(Firepoint.right * bulletForce, ForceMode2D.Impulse);
        currenAmmo = currenAmmo - 1;
    }

    //folkert if you read this i am sorry
    void Start()
    {
        currenAmmo = maxAmmo;
        hud.setMaxBulletCount(maxAmmo);
        hud.setBulletCount(currenAmmo);
    }

    // Update is called once per frame
    void Update()

    {
        if ((Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.RightControl)) && !reloading && !gameController.isPaused)
        {
            StartCoroutine(reload());
        }

        if (Input.GetKeyDown(KeyCode.Mouse0) && !gameController.isPaused)
        {
            if (!reloading && currenAmmo >= 0)
            {
                Shoot();
                print("mousebutton pressed!");
            }

            if (!reloading && currenAmmo <= 0)
            {
                StartCoroutine(reload());
            }
        }

        hud.setBulletCount(currenAmmo);
    }
}