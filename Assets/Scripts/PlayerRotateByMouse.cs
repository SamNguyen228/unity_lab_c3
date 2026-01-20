using UnityEngine;

public class PlayerRotateByMouse : MonoBehaviour
{
    public float currentAngle;

    void Update()
    {
        Vector3 mouseScreenPos = Input.mousePosition;

        Vector3 mouseWorldPos =
            Camera.main.ScreenToWorldPoint(mouseScreenPos);

        Vector2 direction =
            mouseWorldPos - transform.position;

        currentAngle =
            Vector2.SignedAngle(Vector2.right, direction);

        transform.rotation =
            Quaternion.Euler(0, 0, currentAngle);
    }
}
