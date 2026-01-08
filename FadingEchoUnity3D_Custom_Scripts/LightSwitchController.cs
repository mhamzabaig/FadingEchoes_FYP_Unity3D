using UnityEngine;
using System.Collections;

public class LightSwitchController : MonoBehaviour
{
    [SerializeField] private GameObject _basementLightsParent; // Parent GameObject containing all lights
    [SerializeField] private GameObject _particleObjectRefference;
    [SerializeField] private GameObject _wiringObjectRefference;

    private Collider _wiringCollider;
    private ParticleSystem _wiringParticleSystem;
    private Light[] basementLights;
    private Coroutine flickerCoroutine;

    private static bool lightsOn = true;

    void Start()
    {
        // Cache the light components at the start
        basementLights = _basementLightsParent.GetComponentsInChildren<Light>();
        _wiringParticleSystem = _particleObjectRefference.GetComponent<ParticleSystem>();
        _wiringCollider = _wiringObjectRefference.GetComponent<Collider>();
        
        // Setting it to false so that in the begining it is not active
        //_wiringCollider.isTrigger = false;

        // Calling Toggle Lights for once at the start so that lights are flickering when player enters basement
        ToggleLights();
    }   

    public void ToggleLights()
    {
        lightsOn = !lightsOn;

        if (lightsOn)
        {
            // Turn all lights on
            foreach (Light light in basementLights)
            {
                light.enabled = true;
            }
            // Stop flickering coroutine if running
            if (flickerCoroutine != null)
            {
                StopCoroutine(flickerCoroutine);
                flickerCoroutine = null;
            }

            // Activating Sparks
            ActivateParticleSystem();
            
        }
        else
        {
            // DeActivating Sparks 
            DeActivateParticleSystem();

            // Turn all lights off
            foreach (Light light in basementLights)
            {
                light.enabled = false;
            }
            // Start flickering coroutine
            flickerCoroutine = StartCoroutine(FlickerLights());
        }
    }

    private IEnumerator FlickerLights()
    {
        while (true)
        {
            // Randomly turn lights on and off
            foreach (Light light in basementLights)
            {
                light.enabled = Random.value > 0.5f;

            }
            // playing Flickering Sounds
            //SoundManager.Instance.PlaySound("LightSparkSound");
            // Wait for a random interval between flickers
            yield return new WaitForSeconds(Random.Range(0.1f, 0.5f));
        }
    }

    private void ActivateParticleSystem()
    {
        
        if (_wiringParticleSystem != null)
        {
            _wiringParticleSystem.Play();
            
        }
        else
        {
            Debug.Log("Particle system is NULL");
        }
    }

    private void DeActivateParticleSystem()
    {
        if (_wiringParticleSystem != null)
        {
            _wiringParticleSystem.Stop();
            
        }
        else
        {
            Debug.Log("Particle system is NULL");
        }
    }

    public static bool GetLightButtonValue()
    {
        return lightsOn;
    }
}
