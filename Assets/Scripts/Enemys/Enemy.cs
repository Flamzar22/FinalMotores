using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    public float health;
    private float maxHealth;
    public float damage;
    [SerializeField]private float hearthDropProbability;

    [Header("References")]
    public Animator animator;
    [SerializeField]private Image healthBar;
    [SerializeField] private GameObject bar;
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private GameObject hearthPrefab;
    [SerializeField]private RoomManager roomManager;

    [Header("Flash Settings")]
    [SerializeField] private Renderer[] enemyRenderers;
    [SerializeField] private float flashDuration = 0.08f;
    [SerializeField] private int flashCount = 3;

    private Material[][] enemyMaterials;
    private Color[][] originalColors;
    private Coroutine flashCoroutine;

    private void Awake()
    {
        roomManager = GetComponentInParent<RoomManager>();
    }
    private void OnEnable()
    {
        roomManager.enemysLeft++;
        roomManager.UpdateObjective($"Enemys left: {roomManager.enemysLeft}");
        roomManager.roomStarted = true;
    }
    private void OnDisable()
    {
        roomManager.enemysLeft--;
        roomManager.UpdateObjective($"Enemys left: {roomManager.enemysLeft}");
    }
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
           
            DropRewards();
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
    
    private void DropRewards()
    {
        if (coinPrefab != null && hearthPrefab != null)
        {
            Instantiate(coinPrefab, transform.position, Quaternion.identity);
            float randomNum = Random.Range(0f, 100f);
            if (randomNum < hearthDropProbability)
            {
                Instantiate(hearthPrefab, transform.position + new Vector3(0, 0, 1f), Quaternion.identity);
            }
        }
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
