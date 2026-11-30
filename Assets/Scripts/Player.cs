using UnityEngine;

public class Player : MonoBehaviour
{
    public float health;
    void Start()
    {
        
    }
    void Update()
    {
        
    }
    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
