using System;
using UnityEngine;

[RequireComponent(typeof(NinjaController))]
public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHearts = 3;
    public int currentHearts { get; private set; }

    public event Action<int> OnHealthChanged;

    private NinjaController controller;

    private void Awake()
    {
        controller = GetComponent<NinjaController>();
        currentHearts = maxHearts;
    }

    public void TakeDamage(int damage)
    {
        if (currentHearts <= 0) return;

        currentHearts -= damage;

        OnHealthChanged?.Invoke(currentHearts);

        if (currentHearts > 0)
        {
            controller.TakeDamage();
        }
        else
        {
            controller.Die(); 
            GameManager.Get().GameOver();
        }
    }
}