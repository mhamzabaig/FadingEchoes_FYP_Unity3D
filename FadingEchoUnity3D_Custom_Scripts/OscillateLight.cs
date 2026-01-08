using UnityEngine;

public class OscillateLight : MonoBehaviour
{
    public float speed = 1.5f; // Speed of the oscillation
    public float maxRotation = 15.0f; // Maximum rotation angle

    private float startRotationX;

    
    void Start()
    {

        // Store the initial rotation angle
        startRotationX = transform.eulerAngles.x;

        // Calling Crawling Sounds SecondTime for the Feared Girl
        SoundManager.Instance.PlaySound("SlideSound");
    }

    void Update()
    {
        RotateLight();


        
    }

    private void RotateLight()
    {
        // Calculate the new rotation angle using a sine wave
        float newRotationX = startRotationX + Mathf.Sin(Time.time * speed) * maxRotation;
        // Apply the rotation to the object
        transform.eulerAngles = new Vector3(newRotationX, transform.eulerAngles.y, transform.eulerAngles.z);
        SoundManager.Instance.PlaySound("MenuSound");
        
    }

    


}
