using UnityEngine;
using UnityEngine.Events;

public class PlayerHealthUnityEvent : MonoBehaviour
{
    public int maxHP = 100;
    public int currentHP;

    // UnityEvent
    public UnityEvent<int> OnHealthChanged;
    public UnityEvent OnPlayerDead;

    void Start()
    {
        currentHP = maxHP;
        OnHealthChanged.Invoke(currentHP);
    }

    void Update()
    {
        // Nhấn H để trừ máu
        if (Input.GetKeyDown(KeyCode.H))
        {
            TakeDamage(10);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);

        OnHealthChanged.Invoke(currentHP);

        if (currentHP <= 0)
        {
            OnPlayerDead.Invoke();
        }
    }
}
