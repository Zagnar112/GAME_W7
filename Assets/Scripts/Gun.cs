using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gun : MonoBehaviour
{
    // references
    [SerializeField] Transform gunBarrelEnd;
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Animator anim;

    // stats
    [SerializeField] public int maxAmmo;
    [SerializeField] float timeBetweenShots = 0.1f;

    // private variables
    public int ammo;
    float elapsed = 0;

    public static event Action OnGunFired;
    public static event Action<int> OnAmmoChanged;

    // Start is called before the first frame update
    void Start()
    {
        ammo = maxAmmo;
        OnAmmoChanged?.Invoke(ammo);
    }

    // Update is called once per frame
    void Update()
    {
        elapsed += Time.deltaTime;
    }

    public bool AttemptFire()
    {
        if (ammo <= 0)
        {
            return false;
        }

        if(elapsed < timeBetweenShots)
        {
            return false;
        }

        Debug.Log("Bang");
        Instantiate(bulletPrefab, gunBarrelEnd.transform.position, gunBarrelEnd.rotation);
        anim.SetTrigger("shoot");
        timeBetweenShots = 0;
        ammo -= 1;

        OnGunFired?.Invoke();
        OnAmmoChanged?.Invoke(ammo);

        return true;
    }

    public void AddAmmo(int amount)
    {
        ammo += amount;
        OnAmmoChanged?.Invoke(ammo);
    }
}
