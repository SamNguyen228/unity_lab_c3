using UnityEngine;
using TMPro;

public class HealthUI : MonoBehaviour
{
    public PlayerHealth player;
    public TextMeshProUGUI healthText;

    // Observer được đăng kí bằng code thông qua C# event
    void OnEnable()
    {
        player.OnHealthChanged += UpdateUI;
    }

    void OnDisable()
    {
        player.OnHealthChanged -= UpdateUI;
    }

    void UpdateUI(int hp)
    {
        healthText.text = "HP: " + hp;
    }
}
