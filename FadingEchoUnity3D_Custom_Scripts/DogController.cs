using UnityEngine;
using UnityEngine.AI;

public class DogController : MonoBehaviour
{
    public Transform player;
    public float attackRange = 1.5f;
    public float followSpeed = 3.5f;
    private bool isFollowingPlayer = false;
    private NavMeshAgent navMeshAgent;

    private void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (isFollowingPlayer)
        {
            FollowPlayer();
        }
    }

    public void StartFollowingPlayer()
    {
        isFollowingPlayer = true;
    }

    private void FollowPlayer()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= attackRange)
        {
            AttackPlayer();
        }
        else
        {
            navMeshAgent.SetDestination(player.position);
        }
    }

    private void AttackPlayer()
    {
        // Add your attack logic here
        Debug.Log("Attack Player");
    }
}
