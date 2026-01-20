using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHP = 100;
    public int currentHP;

    // Events
    // Player phát sự kiện, không biết UI là ai cả
    public event Action<int> OnHealthChanged;
    public event Action OnPlayerDead;

    void Start()
    {
        currentHP = maxHP;
        OnHealthChanged?.Invoke(currentHP);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            TakeDamage(10);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);

        OnHealthChanged?.Invoke(currentHP);

        if (currentHP <= 0)
        {
            OnPlayerDead?.Invoke();
        }
    }
}
