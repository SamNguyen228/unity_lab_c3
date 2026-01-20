using UnityEngine;
using TMPro;

public class AngleUI : MonoBehaviour
{
    public PlayerRotateByMouse player;
    public TextMeshProUGUI angleText;

    void Update()
    {
        angleText.text =
            "Angle: " +
            player.currentAngle.ToString("F1") +
            "°";
    }
}
