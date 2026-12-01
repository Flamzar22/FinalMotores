using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    public float health;
    private float maxHealth;
    public float damage;

    [Header("References")]
    public Animator animator;
    [SerializeField]private Image healthBar;
    [SerializeField] private GameObject bar;

    [Header("Take Damage")]
    [SerializeField] private Renderer[] enemyRenderers;
    [SerializeField] private float flashDuration = 0.08f;
    [SerializeField] private int flashCount = 3;

    private Material[][] enemyMaterials;
    private Color[][] originalColors;
    private Coroutine flashCoroutine;

    private void Start()
    {
        maxHealth = health;
        UpdateHealthBar();

        enemyMaterials = new Material[enemyRenderers.Length][];
        originalColors = new Color[enemyRenderers.Length][];

        for (int i = 0; i < enemyRenderers.Length; i++)
        {
            enemyMaterials[i] = enemyRenderers[i].materials;
            originalColors[i] = new Color[enemyMaterials[i].Length];

            for (int j = 0; j < enemyMaterials[i].Length; j++)
            {
                originalColors[i][j] = enemyMaterials[i][j].color;
            }
        }
    }
    public void TakeDamage(float damage)
    {
        health -= damage;
        UpdateHealthBar();

        if (flashCoroutine != null) { StopCoroutine(flashCoroutine); }
        RestoreOriginalColors();
        flashCoroutine = StartCoroutine(FlashRed());

        if (health <= 0)
        {
            if (flashCoroutine != null) { StopCoroutine(flashCoroutine); }
            RestoreOriginalColors();

            animator.SetTrigger("Die");
            GetComponent<Enemy>().enabled = false;
            GetComponent<CapsuleCollider>().enabled = false;
            Destroy(gameObject, 3f);
        }
    }
    private void UpdateHealthBar()
    {
        if(healthBar == null) { return; }
        healthBar.fillAmount = health / maxHealth;
    }

    private IEnumerator FlashRed()
    {
        for (int i = 0; i < flashCount; i++)
        {
            SetEnemyColor(Color.red);
            yield return new WaitForSeconds(flashDuration);

            RestoreOriginalColors();
            yield return new WaitForSeconds(flashDuration);
        }

        flashCoroutine = null;
    }

    private void SetEnemyColor(Color color)
    {
        foreach (Material[] materials in enemyMaterials)
        {
            foreach (Material material in materials)
            {
                material.color = color;
            }
        }
    }

    private void RestoreOriginalColors()
    {
        for (int i = 0; i < enemyMaterials.Length; i++)
        {
            for (int j = 0; j < enemyMaterials[i].Length; j++)
            {
                enemyMaterials[i][j].color = originalColors[i][j];
            }
        }
    }
}
