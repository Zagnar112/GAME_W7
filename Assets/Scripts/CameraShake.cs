using UnityEngine;

public class CameraShake : MonoBehaviour
{
    Vector3 originalPos;
    float shakeTime = 0f;

    void OnEnable()
    {
        Gun.OnGunFired += Shake;
    }

    void OnDisable()
    {
        Gun.OnGunFired -= Shake;
    }

    void Start()
    {
        originalPos = transform.localPosition;
    }

    void Update()
    {
        if (shakeTime > 0)
        {
            transform.localPosition = originalPos + Random.insideUnitSphere * 0.05f;
            shakeTime -= Time.deltaTime;
        }
        else
        {
            transform.localPosition = originalPos;
        }
    }

    void Shake()
    {
        shakeTime = 0.1f;
    }
}
