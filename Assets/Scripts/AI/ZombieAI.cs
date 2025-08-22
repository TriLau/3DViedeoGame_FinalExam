using UnityEngine;
using UnityEngine.AI;

public class ZombieAI : MonoBehaviour
{
    private NavMeshAgent agent;
    private Transform player;
    private Transform target;
    private GameObject currentTargetObject;
    private Animator animator;

    [Header("Zombie Settings")]
    public float chaseDistance = 15f;
    public float attackDistance = 2f;
    public float rotationSpeed = 5f;
    public int damage = 10;

    private bool isDead = false;
    private bool isAttacking = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;

        animator = GetComponent<Animator>();

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        GameObject t = GameObject.FindGameObjectWithTag("CubeTarget");
        if (t != null) target = t.transform;

        currentTargetObject = target.gameObject;
    }

    void Update()
    {
        if (player == null || target == null) return;

        if (isDead)
        {
            agent.isStopped = true;
            return;
        }

        float distance = Vector3.Distance(transform.position, player.position);
        float targetDistance = Vector3.Distance(transform.position, target.position);

        if (distance <= chaseDistance && distance > attackDistance)
        {
            agent.isStopped = false;
            currentTargetObject = player.gameObject;
            agent.SetDestination(player.position);
            RotateTowards(player.position);
            Run();
        }
        else if (distance <= attackDistance)
        {
            agent.isStopped = true;
            currentTargetObject = player.gameObject;
            RotateTowards(player.position);
            if (!isAttacking)
            {
                Attack();
            }
        }
        else if (targetDistance <= attackDistance)
        {
            agent.isStopped = true;
            currentTargetObject = target.gameObject;
            RotateTowards(target.position);
            if (!isAttacking)
            {
                Attack();
            }
        }
        else
        {
            agent.isStopped = false;
            currentTargetObject = target.gameObject;
            agent.SetDestination(target.position);
            RotateTowards(target.position);
            Walk();
        }
    }

    void RotateTowards(Vector3 targetPosition)
    {
        if (isDead) return;
        Vector3 direction = (targetPosition - transform.position).normalized;
        direction.y = 0f;
        if (direction.magnitude > 0.1f)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);
        }
    }

    void Walk()
    {
        if (isDead) return;
        animator.Play("Z_Walk");
    }

    void Run()
    {
        if (isDead) return;
        animator.Play("Z_Run");
    }

    void Attack()
    {
        if (isDead) return;
        
        isAttacking = true;
        animator.SetTrigger("Attack");
        
        if (currentTargetObject != null)
        {
            Health playerHealth = currentTargetObject.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
        }
    }

    public void EndAttack()
    {
        isAttacking = false;
    }

    public void Death()
    {
        isDead = true;
        animator.SetBool("Death", true);
        agent.isStopped = true;
        Destroy(gameObject, 10f);
    }
}
