using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHUD : MonoBehaviour
{
    [SerializeField] Image healthBar;
    [SerializeField] TMP_Text currentAmmoText;
    [SerializeField] TMP_Text maxAmmoText;
    [SerializeField] Image damageIndicator;

    FPSController player;
    Gun gun; // weapon script that stores ammo

    void Start()
    {
        player = FindObjectOfType<FPSController>();
        gun = FindObjectOfType<Gun>();

        if (damageIndicator != null)
            damageIndicator.enabled = false;
    }

    void Update()
    {
        UpdateAmmoUI();
    }

    void UpdateAmmoUI()
    {
        if (gun == null) return;

        currentAmmoText.text = gun.ammo.ToString();
        maxAmmoText.text = gun.maxAmmo.ToString();
    }

    public void ShowDamageIndicator()
    {
        if (damageIndicator != null)
        {
            StopAllCoroutines();
            StartCoroutine(DamageFlash());
        }
    }

    IEnumerator DamageFlash()
    {
        damageIndicator.enabled = true;
        yield return new WaitForSeconds(0.2f);
        damageIndicator.enabled = false;
    }
}