using UnityEngine;

public class LockZAxis : MonoBehaviour
{
    public float fixedZPosition; // The Z position you want to maintain
    public float correctionSpeed = 2f; // Speed at which the correction happens

    private void Start()
    {
        fixedZPosition = transform.position.z;
    }

    private void LateUpdate()
    {
        // Get the current position of the player
        Vector3 currentPosition = transform.position;

        // Smoothly correct the Z position
        float newZPosition = Mathf.Lerp(currentPosition.z, fixedZPosition, correctionSpeed * Time.deltaTime);

        // Set the corrected position
        transform.position = new Vector3(currentPosition.x, currentPosition.y, newZPosition);
    }
}
