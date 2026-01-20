using UnityEngine;

public class TurretRotation : MonoBehaviour
{
    public Transform target;       
    public float rotateSpeed = 180f;
    public bool smoothRotation = true;

    void Update()
    {
        Vector2 direction = target.position - transform.position;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        angle -= 90f;

        Quaternion targetRotation = Quaternion.Euler(0, 0, angle);

        if (smoothRotation)
        {
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotateSpeed * Time.deltaTime);
        }
        else
        {
            transform.rotation = targetRotation;
        }
    }
}
