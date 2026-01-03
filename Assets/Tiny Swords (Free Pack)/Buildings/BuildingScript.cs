using System;
using UnityEngine;

public class BuildingScript : MonoBehaviour
{
    public int MaxHealth = 100;
    public int Health = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Health = MaxHealth;
    }

    public bool DealDamage(int damage)
    {
        Health = Math.Clamp(Health - damage, 0, MaxHealth);
        return Health > 0;
    }
}
