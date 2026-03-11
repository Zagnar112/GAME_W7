using System;
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public static event Action OnInteractPressed;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            OnInteractPressed?.Invoke();
        }
    }
}