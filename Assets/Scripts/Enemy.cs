using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    public float health;
    public float damage;

    [Header("References")]
    private GameObject player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }
    void Update()
    {
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            Destroy(collision.gameObject);
            TakeDamage();
            if(health <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
    private void TakeDamage()
    {
        health -= player.GetComponent<Shooting>().bulletDamage;
    }
}
