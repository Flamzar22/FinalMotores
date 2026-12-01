using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public enum EnemyState
    {
        Chasing,
        PreparingAttack,
        Attacking,
        Cooldown
    }

    [Header("References")]
    private NavMeshAgent agent;
    private Transform player;
    private Enemy enemy;
    [SerializeField] private Animator animator;
    [SerializeField]private GameObject attackIndicator;

    [Header("Attack Settings")]
    public float attackRange = 2f;
    public float preparationTime = 0.6f;
    public float attackCooldown = 1.2f;

    public float attackWidth = 2f;
    public float attackHeight = 2f;
    public float attackLength = 2f;
    public float attackForwardOffset = 1f;

    public LayerMask playerLayer;

    [Header("Indicator Fade")]
    public Renderer indicatorRenderer;

    public float minAlpha = 0.15f;
    public float maxAlpha = 0.8f;

    private Material indicatorMaterial;

    private EnemyState currentState;

    private float stateTimer;
    private Vector3 attackDirection;
    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        enemy = GetComponent<Enemy>();
        player = player = GameObject.FindGameObjectWithTag("Player").transform;
        indicatorMaterial = indicatorRenderer.material;
    }
    void Start()
    {
        stateTimer = 0f;
        ChangeState(EnemyState.Chasing);
    }
    private void Update()
    {     
        if (!enemy.isActiveAndEnabled) 
        { 
            agent.enabled = false;
            attackIndicator.gameObject.SetActive(false);
            return; 
        }
        if (player == null) return;

        switch (currentState)
        {         
            case EnemyState.Chasing:
                Chasing();
                break;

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

    private void ChangeState(EnemyState newState)
    {
        stateTimer = 0f;
        currentState = newState;

        if (newState == EnemyState.PreparingAttack)
        {
            animator.SetTrigger("Attack");
            Vector3 direction = player.position - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.001f)
            {
                attackDirection = direction.normalized;
                transform.rotation = Quaternion.LookRotation(attackDirection);
            }
        }
        else if (newState == EnemyState.Cooldown)
        {
            animator.SetBool("Cooldown", true);
        }
        else if (newState == EnemyState.Chasing)
        {
            animator.SetBool("Cooldown", false);
        }
    }

    private void Chasing()
    {       
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= attackRange)
        {
            agent.isStopped = true;
            ChangeState(EnemyState.PreparingAttack);
            return;
        }

        agent.isStopped = false;
        agent.SetDestination(player.position);
    }

    private void PreparingAttack()
    {
        AttackIndicator();

        stateTimer += Time.deltaTime;

        if (stateTimer >= preparationTime)
        {
            attackIndicator.SetActive(false);
            ChangeState(EnemyState.Attacking);
        }
    }
    private void AttackIndicator()
    {
        attackIndicator.SetActive(true);

        float progress = Mathf.Clamp01(stateTimer / preparationTime);

        float alpha = Mathf.Lerp(minAlpha, maxAlpha, progress);

        Color color = indicatorMaterial.color;
        color.a = alpha;
        indicatorMaterial.color = color;
    }

    private void Attacking()
    {
        PerformAttack();
        ChangeState(EnemyState.Cooldown);
    }

    private void PerformAttack()
    {
        Vector3 attackCenter = transform.position + attackDirection * attackForwardOffset;

        Vector3 halfExtents = new Vector3(attackWidth / 2f, attackHeight / 2f, attackLength / 2f);

        Collider[] hits = Physics.OverlapBox(attackCenter, halfExtents, Quaternion.LookRotation(attackDirection), playerLayer);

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

    private void Cooldown()
    {
        stateTimer += Time.deltaTime;

        if (stateTimer >= attackCooldown)
        {
            ChangeState(EnemyState.Chasing);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 direction = attackDirection;

        if (direction.sqrMagnitude < 0.001f)
            direction = transform.forward;

        Vector3 center =
            transform.position +
            direction * attackForwardOffset;

        Gizmos.color = Color.red;

        Matrix4x4 rotationMatrix = Matrix4x4.TRS(
            center,
            Quaternion.LookRotation(direction),
            Vector3.one
        );

        Gizmos.matrix = rotationMatrix;

        Gizmos.DrawWireCube(
            Vector3.zero,
            new Vector3(attackWidth, attackHeight, attackLength)
        );
    }
}

