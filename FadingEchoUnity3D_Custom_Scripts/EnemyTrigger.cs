using UnityEngine;

public class EnemyTrigger : MonoBehaviour
{
    public DogController dogController;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            dogController.StartFollowingPlayer();
        }
    }
}
