using UnityEngine;
using TMPro;

public class HealthUI_UnityEvent : MonoBehaviour
{
    public TextMeshProUGUI healthText;

    // Hàm này sẽ được UnityEvent gọi
    public void UpdateHealth(int hp)
    {
        healthText.text = "HP: " + hp;
    }

    // =< Không có OnEnable hay đăng kí bằng event bằng code ở đây 
}
