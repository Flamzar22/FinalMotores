using UnityEngine;
using UnityEngine.AI;

public class ChargerEnemyAi : MonoBehaviour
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
    [SerializeField] private GameObject attackIndicator;
    [SerializeField] private BoxCollider chargeHitbox;
    [SerializeField] private Animator animator;
    [SerializeField] private CapsuleCollider capsuleCollider;

    [Header("Attack Settings")]
    public float attackRange = 2f;
    public float preparationTime = 0.6f;
    public float attackCooldown = 1.2f;

    public float attackWidth = 2f;
    public float attackHeight = 2f;
    public float attackLength = 2f;
    public float attackForwardOffset = 1f;

    public float chargeDistance = 6f;
    public float chargeSpeed = 12f;

    private float chargeTravelled;

    public LayerMask playerLayer;

    [Header("Indicator Fade")]
    public Renderer indicatorRenderer;

    public float minAlpha = 0.15f;
    public float maxAlpha = 0.8f;

    private Material indicatorMaterial;

    private EnemyState currentState;

    private float stateTimer;
    private Vector3 attackDirection;

    private bool hasHitPlayer;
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
            chargeHitbox.enabled = false;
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

        if(agent.isStopped == true)
        {
            animator.SetBool("Idle", true);
        }
        else if(agent.isStopped == false)
        {
            animator.SetBool("Idle", false);
        }
    }

    private void ChangeState(EnemyState newState)
    {
        stateTimer = 0f;
        currentState = newState;

        if (newState == EnemyState.Chasing)
        {
            agent.isStopped = false;
            agent.updateRotation = true;
        }
        else if (newState == EnemyState.PreparingAttack)
        {
            Vector3 direction = player.position - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.001f)
            {
                attackDirection = direction.normalized;
                transform.rotation = Quaternion.LookRotation(attackDirection);
            }

            chargeTravelled = 0f;
            attackIndicator.SetActive(true);
        }
        else if (newState == EnemyState.Attacking)
        {
            hasHitPlayer = false;
            agent.ResetPath();
            animator.SetBool("Attacking", true);
            agent.isStopped = false;
            agent.updateRotation = false;

            chargeHitbox.enabled = true;
            capsuleCollider.enabled = false;
        }
        else if (newState == EnemyState.Cooldown)
        {
            agent.isStopped = true;
            agent.updateRotation = true;

            chargeHitbox.enabled = false;
            capsuleCollider.enabled = true;
            animator.SetBool("Attacking", false);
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
        float progress = Mathf.Clamp01(stateTimer / preparationTime);

        float alpha = Mathf.Lerp(minAlpha, maxAlpha, progress);

        Color color = indicatorMaterial.color;
        color.a = alpha;
        indicatorMaterial.color = color;
    }

    private void Attacking()
    {
        float remainingDistance = chargeDistance - chargeTravelled;

        float movementStep = Mathf.Min(chargeSpeed * Time.deltaTime, remainingDistance);

        agent.Move(attackDirection * movementStep);

        chargeTravelled += movementStep;

        if (chargeTravelled >= chargeDistance)
        {
            ChangeState(EnemyState.Cooldown);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (currentState != EnemyState.Attacking) { return; }
        if (hasHitPlayer) { return; }

        if (other.gameObject.CompareTag("Player"))
        {
            Player playerStats = other.GetComponentInParent<Player>();
            playerStats.TakeDamage(enemy.damage);
            hasHitPlayer = true;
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
}
