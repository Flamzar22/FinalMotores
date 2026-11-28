using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    public float Health;
    public float Damage;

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
            if(Health <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
    private void TakeDamage()
    {
        Health -= player.GetComponent<Shooting>().bulletDamage;
    }
}
