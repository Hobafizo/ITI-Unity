using UnityEngine;

public class MonsterScript : MonoBehaviour
{
    public int Damage = 10;
    public int MaxHealth = 100;
    public int Health = 0;

    void Start()
    {
        Health = MaxHealth;
    }
}
