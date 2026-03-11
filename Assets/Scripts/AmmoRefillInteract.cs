using UnityEngine;

public class AmmoRefill : MonoBehaviour
{
    public int ammoAmount = 10;

    bool playerNearby = false;

    void OnEnable()
    {
        PlayerInteract.OnInteractPressed += RefillAmmo;
    }

    void OnDisable()
    {
        PlayerInteract.OnInteractPressed -= RefillAmmo;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerNearby = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerNearby = false;
    }

    void RefillAmmo()
    {
        if (!playerNearby) return;

        Gun gun = FindObjectOfType<Gun>();
        gun.AddAmmo(ammoAmount);
    }
}
