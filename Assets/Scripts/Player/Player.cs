using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public float health;
    public float earnedCoins;
    private float maxHealth;
    [SerializeField]private Image healthBar;
    [SerializeField] private GameObject bar;
    void Start()
    {
        Time.timeScale = 1.0f;
        maxHealth = health;
        UpdateHealthBar();
    }
    public void TakeDamage(float damage)
    {
        health -= damage;
        UpdateHealthBar();
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
    public void Heal(float healAmount)
    {  
        if(health + healAmount > maxHealth)
        {
            health = maxHealth;
        }
        else
        {
            health += healAmount;
        }
        UpdateHealthBar();
    }
    private void UpdateHealthBar()
    {
        healthBar.fillAmount = health / maxHealth;

        if(health == maxHealth)
        {
            bar.SetActive(false);
        }
        else
        {
            bar.SetActive(true);
        }
    }
}
