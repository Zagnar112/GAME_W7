/*using UnityEngine;
using UnityEngine.UI;

public class DamageFlash : MonoBehaviour
{
    public Image flashImage;
    public float flashSpeed = 5f;

    Color targetColor = new Color(1,0,0,0);

    void OnEnable()
    {
        PlayerHUD.OnPlayerDamaged += Flash;
    }

    void OnDisable()
    {
        PlayerHUD.OnPlayerDamaged -= Flash;
    }

    void Update()
    {
        flashImage.color = Color.Lerp(flashImage.color, targetColor, flashSpeed * Time.deltaTime);
    }

    void Flash(int health)
    {
        flashImage.color = new Color(1,0,0,0.5f);
    }
}
*/