using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public float health;
    private float maxHealth;
    [SerializeField]private Image healthBar;
    [SerializeField] private GameObject bar;
    void Start()
    {
        Time.timeScale = 1.0f;
        maxHealth = health;
        UpdateHealthBar();
    }
    void Update()
    {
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
