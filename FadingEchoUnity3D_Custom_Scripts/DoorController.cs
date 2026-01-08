using UnityEngine;

public class DoorController : MonoBehaviour
{
    public Animator doorAnimator;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Truck"))
        {
            doorAnimator.SetTrigger("OpenDoor");
        }
    }
}
