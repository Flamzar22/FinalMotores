using System.Collections;
using UnityEngine;

public class BossAI : MonoBehaviour
{
    public enum EnemyState
    {
        PreparingAttack,
        Attacking,
        Cooldown
    }

    [Header("References")]
    private Transform player;
    private Enemy enemy;
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject explosionParticle;
    [SerializeField] private GameObject EarthParticle;
    [SerializeField] private GameObject attackIndicator1;
    [SerializeField] private GameObject attackIndicator2;
    [SerializeField] private WinCondition winCondition;

    [Header("Attack Settings")]
    public float startFightTimer;
    public float preparationTime = 0.6f;
    public float attackCooldown = 1.2f;

    [Header("Attack 1 Hitbox")]
    public float attackWidth = 2f;
    public float attackHeight = 2f;
    public float attackLength = 2f;
    public float attackForwardOffset = 1f;

    [Header("Attack 2 Hitbox")]
    public float attackRadius;

    public LayerMask playerLayer;

    [Header("Indicator Fade")]
    public Renderer indicator1Renderer;
    public Renderer indicator2Renderer;

    public float minAlpha = 0.15f;
    public float maxAlpha = 0.8f;

    private Material indicator1Material;
    private Material indicator2Material;

    private EnemyState currentState;

    private float stateTimer;
    private Vector3 attackDirection;
    private Vector3 attack2Center;

    private int randomNum;

    private bool BattleStarted = false;

    private void Awake()
    {
        enemy = GetComponent<Enemy>();
        player = player = GameObject.FindGameObjectWithTag("Player").transform;
        indicator1Material = indicator1Renderer.material;
        indicator2Material = indicator2Renderer.material;
    }
    void Start()
    {
        StartCoroutine(StartBossFight());
    }
    void Update()
    {
        if (!BattleStarted) { return; }
        if (!enemy.isActiveAndEnabled)
        {
            winCondition.StartCoroutine(winCondition.Win());
            attackIndicator1.gameObject.SetActive(false);
            attackIndicator2.gameObject.SetActive(false);
            return; 
        }
        switch (currentState)
        {
            case EnemyState.PreparingAttack:
                PreparingAttack();
                break;

            case EnemyState.Attacking:
                Attacking();
                break;

            case EnemyState.Cooldown:
                Cooldown();
                break;
        }
    }

    private IEnumerator StartBossFight()
    {
        yield return new WaitForSeconds(startFightTimer);
        stateTimer = 0f;
        animator.SetBool("BattleStarted", true);
        BattleStarted = true;
        ChangeState(EnemyState.PreparingAttack);
    }

    private void ChangeState(EnemyState newState)
    {
        stateTimer = 0f;
        currentState = newState;

        if (newState == EnemyState.PreparingAttack)
        {
            randomNum = Random.Range(1, 3);

            if(randomNum == 1)
            {
                animator.SetTrigger("Attack1");
                Vector3 direction = player.position - transform.position;
                direction.y = 0f;

                if (direction.sqrMagnitude > 0.001f)
                {
                    attackDirection = direction.normalized;
                }
            }
            else if(randomNum == 2)
            {
                animator.SetTrigger("Attack2");
                attack2Center = new Vector3(player.gameObject.transform.position.x, 0.02f, player.gameObject.transform.position.z);               
            }
            
        }
    }

    private void PreparingAttack()
    {      
        if (randomNum == 1)
        {
            AttackIndicator1();
        }
        else if (randomNum == 2)
        {
            AttackIndicator2();
        }
        
        stateTimer += Time.deltaTime;

        if (stateTimer >= preparationTime)
        {
            attackIndicator1.SetActive(false);
            attackIndicator2.SetActive(false);
            ChangeState(EnemyState.Attacking);
        }
    }

    private void AttackIndicator1()
    {
        attackIndicator1.SetActive(true);

        UpdateIndicatorPosition();

        float progress = Mathf.Clamp01(stateTimer / preparationTime);

        float alpha = Mathf.Lerp(minAlpha, maxAlpha, progress);

        Color color = indicator1Material.color;
        color.a = alpha;
        indicator1Material.color = color;
    }

    private void AttackIndicator2()
    {
        attackIndicator2.SetActive(true);

        UpdateIndicatorPosition();

        float progress = Mathf.Clamp01(stateTimer / preparationTime);

        float alpha = Mathf.Lerp(minAlpha, maxAlpha, progress);

        Color color = indicator2Material.color;
        color.a = alpha;
        indicator2Material.color = color;
    }

    private void UpdateIndicatorPosition()
    {
        if(randomNum == 1)
        {
            Vector3 attackCenter = transform.position + attackDirection * attackForwardOffset + new Vector3(0f, -1.01f, 0f);

            Quaternion attackRotation = Quaternion.LookRotation(attackDirection);

            attackIndicator1.transform.SetPositionAndRotation(attackCenter, attackRotation);
        }
        else if(randomNum == 2)
        {
            //attackIndicator2.transform.position = attack2Center;
            attackIndicator2.transform.position = new Vector3(attack2Center.x, 0.02f, attack2Center.z);
        }
    }

    private void Attacking()
    {
        PerformAttack();
        ChangeState(EnemyState.Cooldown);
    }

    private void PerformAttack()
    {
        if (randomNum == 1)
        {
            Vector3 attackCenter = transform.position + attackDirection * attackForwardOffset;

            Vector3 halfExtents = new Vector3(attackWidth / 2f, attackHeight / 2f, attackLength / 2f);

            Collider[] hits = Physics.OverlapBox(attackCenter, halfExtents, Quaternion.LookRotation(attackDirection), playerLayer);

            Vector3 attackStart = transform.position + attackDirection;
            GameObject newParticle = Instantiate(EarthParticle, new Vector3(attackStart.x, 0.7f, attackStart.z), Quaternion.LookRotation(attackDirection));
            Destroy(newParticle, 1f);

            foreach (Collider hit in hits)
            {
                if (hit.CompareTag("Player"))
                {
                    Player playerStats = hit.GetComponent<Player>();
                    playerStats.TakeDamage(enemy.damage);
                    break;
                }
            }
        }
        else if (randomNum == 2)
        {
            Collider[] hits = Physics.OverlapSphere(attack2Center, attackRadius, playerLayer);

            GameObject newParticle = Instantiate(explosionParticle, new Vector3(attack2Center.x, 0.7f, attack2Center.z), Quaternion.identity);
            Destroy(newParticle, 2f);

            foreach (Collider hit in hits)
            {
                if (hit.CompareTag("Player"))
                {
                    Player playerStats = hit.GetComponent<Player>();
                    playerStats.TakeDamage(enemy.damage);
                    break;
                }
            }
        }
    }

    private void Cooldown()
    {
        stateTimer += Time.deltaTime;

        if (stateTimer >= attackCooldown)
        {
            ChangeState(EnemyState.PreparingAttack);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (randomNum == 1)
        {
            Vector3 direction = attackDirection;

            if (direction.sqrMagnitude < 0.001f)
                direction = transform.forward;

            Vector3 center =
                transform.position +
                direction * attackForwardOffset;

            Gizmos.color = Color.red;

            Gizmos.matrix = Matrix4x4.TRS(
                center,
                Quaternion.LookRotation(direction),
                Vector3.one
            );

            Gizmos.DrawWireCube(
                Vector3.zero,
                new Vector3(attackWidth, attackHeight, attackLength)
            );
        }
        else if (randomNum == 2)
        {
            Gizmos.matrix = Matrix4x4.identity;

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attack2Center, attackRadius);
        }

        Gizmos.matrix = Matrix4x4.identity;
    }
}
