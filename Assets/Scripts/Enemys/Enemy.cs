using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    public float health;
    public float damage;


    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
