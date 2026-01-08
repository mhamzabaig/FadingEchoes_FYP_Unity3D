using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class DeathManager : MonoBehaviour
{
    // Dictionary to map deadly item names to death animations
    private Dictionary<string, AnimationClip> _deathAnimations;

    [SerializeField] private AnimationClip _sparkCurrentDeathAnimation;
    private bool _isDead = false;
    // Add other death animations here

    private Animator _animator; 
    private PlayerInputHandler _playerInputHandler;
    private PlayerMovementController _playerMovementController;
    private PlayerInteraction _playerInteraction;

    void Start()
    {
        // Initialize the dictionary and populate it with item names and their corresponding death animations
        _deathAnimations = new Dictionary<string, AnimationClip>
        {
            { "ElectricWiring", _sparkCurrentDeathAnimation } , 
            {"SpikeParent" , _sparkCurrentDeathAnimation }
        

            
            // Add other mappings here
        };


        _animator = GetComponent<Animator>();
        _playerInputHandler = GetComponent<PlayerInputHandler>();
        _playerMovementController = GetComponent<PlayerMovementController>();
        _playerInteraction = GetComponent<PlayerInteraction>();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the collided object has a deadly item tag
        if (other.CompareTag("Deadly Items"))
        {
            string itemName = other.gameObject.name;
            // Check if item is spike
          

            // Checking if the player is getting current and the electricity is activated...
            if (itemName.Equals("ElectricWiring") && !LightSwitchController.GetLightButtonValue() )
            {
                return;
            }

            // Check if the item name exists in the dictionary
            if (_deathAnimations.TryGetValue(itemName, out AnimationClip deathAnimation))
            {
                StartCoroutine(HandleDeath(deathAnimation));
            }
            else
            {
                Debug.LogWarning($"No death animation found for item: {itemName}");
            }
        }
    }

    private IEnumerator HandleDeath(AnimationClip deathAnimation)
    {
        // Deactivate player scripts
        DeactivatePlayerScripts();

        // Play the death animation
        PlayDeathAnimation(deathAnimation);

        // Wait for the animation to complete
        yield return new WaitForSeconds(deathAnimation.length);

        // Exit the game
        ExitGame();
    }

    private void DeactivatePlayerScripts()
    {
        if (_playerMovementController != null)
            _playerMovementController.enabled = false;

        if (_playerInteraction != null)
            _playerInteraction.enabled = false;

        if (_playerInputHandler != null)
            _playerInputHandler.enabled = false;
    }

    private void PlayDeathAnimation(AnimationClip animationClip)
    {
        Debug.Log(animationClip.name);
        _animator.Play(animationClip.name);
    }

    private void ExitGame()
    {
        
        // For editor
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #else
        // For standalone build
        Application.Quit();
    #endif
    }
}
