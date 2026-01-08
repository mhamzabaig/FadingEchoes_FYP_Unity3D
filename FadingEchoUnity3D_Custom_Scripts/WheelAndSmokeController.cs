using UnityEngine;
using UnityEngine.UI; // Import the UI namespace
using System.Collections;

public class WheelAndSmokeController : MonoBehaviour
{
    public Transform firstWheel; // Reference to the wheel object
    public Transform secondWheel; // Reference to the wheel object

    public ParticleSystem firstSmokeParticleSystem; // Reference to the particle system
    public ParticleSystem secondSmokeParticleSystem; // Reference to the particle system

    public Slider volumeSlider; // Reference to the volume slider

    public float firstRotation = 40f;
    public float reverseRotation = -10f;
    public float secondRotation = 30f;
    public float rotationSpeed = 90f; // Degrees per second

    private void Start()
    {
        // Deactivatinf Smoke Particle system
        DeActivateSmokeParticle();
        // Add listener to the volume slider
        
        volumeSlider.onValueChanged.AddListener(OnVolumeSliderValueChanged);
    }

    private void OnVolumeSliderValueChanged(float value)
    {
        // Start the rotation sequence when the slider value changes
        StartCoroutine(RotateWheelSequence());

    }

    private void ActivateSmokeParticle()
    {
        // Activating SteamPressure SOund
        SoundManager.Instance.PlaySound("SteamPressureSound");

        firstSmokeParticleSystem.Play();
        secondSmokeParticleSystem.Play();
    }

    private void DeActivateSmokeParticle()
    {
        firstSmokeParticleSystem.Stop();
        secondSmokeParticleSystem.Stop();
    }


    private IEnumerator RotateWheelSequence()
    {
        // Rotate the wheels forward
        yield return RotateWheel(firstRotation, firstWheel);
        yield return RotateWheel(firstRotation, secondWheel);

        // Activate the particle systems
        ActivateSmokeParticle();

        // Wait for a short duration to allow the particle system to be noticeable
        yield return new WaitForSeconds(0.5f);

        // Reverse rotate the first wheel
        yield return RotateWheel(reverseRotation, firstWheel);

        // Rotate the second wheel forward again
        yield return RotateWheel(secondRotation, secondWheel);

        // Again Deacticating Smoke System
        DeActivateSmokeParticle();



    }

    private IEnumerator RotateWheel(float angle, Transform wheel)
    {
        // Calling Sound of Wheel Rotation
        SoundManager.Instance.PlaySound("JackSound");
        float targetAngle = wheel.localEulerAngles.y + angle;
        float currentAngle = wheel.localEulerAngles.y;

        while (Mathf.Abs(targetAngle - currentAngle) > 0.01f)
        {
            currentAngle = Mathf.MoveTowardsAngle(wheel.localEulerAngles.y, targetAngle, rotationSpeed * Time.deltaTime);
            wheel.localRotation = Quaternion.Euler(0, currentAngle, 0);
            yield return null;
        }

        wheel.localRotation = Quaternion.Euler(0, targetAngle, 0);
    }
}
