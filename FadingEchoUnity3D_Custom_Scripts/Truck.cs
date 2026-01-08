using System.Collections;
using UnityEngine;

public class Truck : MonoBehaviour
{
    public Animator TruckMovementAnim; // Reference to the animator component
    private bool playerNearTruck = false; // Flag to track if player is near the truck

    void Start()
    {
        // Initialize TruckMovementAnim with the Animator component of the GameObject this script is attached to
        TruckMovementAnim = GetComponent<Animator>();
    }

    void OnTriggerEnter(Collider other)
    {
        // Check if the colliding object is the player
        if (other.CompareTag("Player"))
        {
            // Set playerNearTruck flag to true
            playerNearTruck = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        // Check if the object leaving the trigger is the player
        if (other.CompareTag("Player"))
        {
            // Set playerNearTruck flag to false
            playerNearTruck = false;
        }
    }

    void Update()
    {
        // Check if the player is near the truck and presses the "Z" key
        if (playerNearTruck && Input.GetKeyDown(KeyCode.Z))
        {
            TruckMovementAnim.SetBool("jack", true);
            // Set the boolean parameter "TruckMovement" to true in the Animator Controller
            StartCoroutine(Animations(1.5f));
        }
    }
    
    IEnumerator Animations(float delay)
    {
        yield return new WaitForSeconds(delay);
        TruckMovementAnim.SetBool("hanger", true);
        yield return new WaitForSeconds(3f);
        TruckMovementAnim.SetBool("truckmovement", true);
    }
}
