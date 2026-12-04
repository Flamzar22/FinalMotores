using System.Collections;
using UnityEditor.Media;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [Header("Stats")]
    public float health;
    public float earnedCoins;
    private float maxHealth;

    [Header("HealthBar")]
    [SerializeField]private Image healthBar;
    [SerializeField] private GameObject bar;

    [Header("Flash Settings")]
    [SerializeField] private float flashDuration;
    [SerializeField] private float flashCount;
    [SerializeField]private Renderer[] playerRenderers;
    private Material[][] playerMaterials;
    private Color[][] originalColors;
    private Coroutine flashCoroutine;
    void Start()
    {
        Time.timeScale = 1.0f;
        maxHealth = health;
        UpdateHealthBar();

        playerMaterials = new Material[playerRenderers.Length][];
        originalColors = new Color[playerRenderers.Length][];

        for(int i = 0; i < playerRenderers.Length; i++)
        {
            playerMaterials[i] = playerRenderers[i].materials;
            originalColors[i] = new Color[playerMaterials[i].Length];
            for(int j = 0; j < playerMaterials[i].Length; j++)
            {
                originalColors[i][j] = playerMaterials[i][j].color;
            }
        }
    }
    public void TakeDamage(float damage)
    {
        if (flashCoroutine != null) { StopCoroutine(flashCoroutine); }

        flashCoroutine = StartCoroutine(FlashRed());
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
    private IEnumerator FlashRed()
    {
        for(int i = 0; i < flashCount; i++)
        {
            SetPlayerColor(Color.red);
            yield return new WaitForSeconds(flashDuration);

            SetOriginalColors();
            yield return new WaitForSeconds(flashDuration);
        }

        flashCoroutine = null;
    }
    private void SetPlayerColor(Color color)
    {
        foreach (Material[] materials in playerMaterials)
        {
            foreach(Material material in materials)
            {
                material.color = color;
            }
        }
    }
    private void SetOriginalColors()
    {
        for (int i = 0; i < playerMaterials.Length; i++)
        {
            for(int j = 0; j < playerMaterials[i].Length; j++)
            {
                playerMaterials[i][j].color = originalColors[i][j];
            }
        }
    }
}
