using System.Collections;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    // External Class Fields
    private Interactable _currentInteractable;
    private Animator animator;
    private LightSwitchController _lightSwitchController;
    private PlayerMovementController _playerMovementController;
    private PlayerInputHandler _playerInputHandler;


    // Inclass usable Private Objects
    private bool _isHoldingTorch = false;
    private Transform _heldTorchTransform; // To store the transform of the currently held torch
    private Transform _currentDragableItem; // To store the transform of the dragging Item


    // Publics Fields
    public Transform handLocation; // Field to store the hand location
    public bool isDraggingItem = false;
    public bool isClimbing = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        _playerMovementController = GetComponent<PlayerMovementController>();
        _playerInputHandler = GetComponent<PlayerInputHandler>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            if (_isHoldingTorch)
            {
                _currentInteractable.StopInteracting(this);

            }
            else if (_currentInteractable != null)
            {
                _currentInteractable.Interact(this);
                SetAnimationBool(_currentInteractable.AnimationBool, true);
            }

            // If Player is switching On or Off the BaseMent Lights Button
            if (_lightSwitchController != null)
            {
                _lightSwitchController.ToggleLights();
            }

            // Check if player is interacting with the ladder


        }

        // Check either he is holding a torch or a Dragable Item
        if (_isHoldingTorch)
        {
            getTorchDirection();
        }
        else if (isDraggingItem)
        {
            handleDragableInteraction();
        }

        // Check if player is interacting with the Ladder
        if ((_currentInteractable != null && _currentInteractable.name.Equals("VentLadder")) && !isClimbing)
        {
            _currentInteractable.Interact(this);
        }

        // When player is climbing over the ladder or the rope
        if (isClimbing && _playerMovementController.isPlayerOnGround())
        {
            ClimbItem();
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Interactable Objects"))
        {
            if(_currentInteractable == null) // Interact the object only when it is not interacting with other object
            {
                _currentInteractable = other.GetComponent<Interactable>();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Interactable Objects"))
        {
            SetAnimationBool(_currentInteractable.AnimationBool, false);
            _currentInteractable = null;

            // Emptying LightWitch if player interacted with the lights 
            _lightSwitchController = null;

        }
    }

    public void SetAnimationBool(string parameter, bool value)
    {
        animator.SetBool(parameter, value);
    }

    public void PickUpTorch(Transform torchTransform)
    {
        _isHoldingTorch = true;
        _heldTorchTransform = torchTransform;
    }

    public void DropTorch()
    {
        // Detach torch from player and place it on the ground
        Vector3 currentPosition = _heldTorchTransform.position;
        currentPosition.y = 82.2f;                      // hardCode value of the BasementFloor
        _heldTorchTransform.SetParent(null);
        _heldTorchTransform.position = currentPosition; // Place the torch at the player's current position
        _heldTorchTransform.GetComponent<Collider>().enabled = true;
        _heldTorchTransform.GetComponent<Rigidbody>().useGravity = true;
        _heldTorchTransform.GetComponent<Rigidbody>().isKinematic = false;

        _currentInteractable = null;


        _isHoldingTorch = false;
        SetAnimationBool("isPickingTorch", _isHoldingTorch);


    }

    public void AttachToHand(Transform toBeAttachedItem)
    {
        toBeAttachedItem.SetParent(handLocation);
        toBeAttachedItem.localPosition = handLocation.localPosition;
        toBeAttachedItem.localRotation = Quaternion.identity;
    }

    private void getTorchDirection()
    {
        // This function checks the scale.z value of player and determines either he is looking left or right and change the torch position accordingly
        if (this.transform.localScale.z.Equals(3))
        {
            Vector3 localRotation = new Vector3(_heldTorchTransform.localRotation.x, 90, _heldTorchTransform.localRotation.z);
            _heldTorchTransform.rotation = Quaternion.Euler(localRotation);
        }
        else
        {
            Vector3 localRotation = new Vector3(_heldTorchTransform.localRotation.x, -90, _heldTorchTransform.localRotation.z);
            _heldTorchTransform.rotation = Quaternion.Euler(localRotation);
        }
    }

    public void ToggleSwitchButton(LightSwitchController lightSwitchController)
    {
        _lightSwitchController = lightSwitchController;
    }

    public void dragItem(Transform dragableItem)
    {
        isDraggingItem = true;
        _currentDragableItem = dragableItem;
    }

    public void handleDragableInteraction()
    {
        Vector3 boxPosition = _currentDragableItem.transform.position;
        bool isPlayerMoving = _playerInputHandler.checkMovement();

        if (_playerMovementController.isFacingRight && isPlayerMoving)
        {
            // Move box to the right NOTEeee that 3 here is the CrouchSpeed of the player
            _currentDragableItem.transform.position = new Vector3(boxPosition.x + 3 * Time.deltaTime, boxPosition.y, boxPosition.z);
        }
        else if (isPlayerMoving)
        {
            // Move box to the left
            _currentDragableItem.transform.position = new Vector3(boxPosition.x - 3 * Time.deltaTime, boxPosition.y, boxPosition.z);
        }

        // When player stops dragging
        if (Input.GetKeyUp(KeyCode.Z))
        {
            isDraggingItem = false;
        }
    }

    public void ClimbLadder()
    {
        isClimbing = !isClimbing;
    }

    public Vector3 ClimbItem()
    {
        // base Case When Player is not CLimbing anything then it should not take values from here.
        if (!isClimbing)
        {
            return Vector3.zero;
        }

        float vertical = Input.GetAxis("Vertical");
        Vector3 moveDirection = Vector3.zero;
        float climbSpeed = 3f;

        // Check if the player is pressing the vertical input (up or down)
        if (vertical != 0)
        {
            moveDirection = new Vector3(0, vertical * climbSpeed, 0);
        }
        else
        {
            moveDirection = Vector3.zero; // Stop moving if no input
            isClimbing = !isClimbing;
        }

        return moveDirection;
    }

    IEnumerator DeactivateInputHandlerDuringAnimation(AnimationClip interactionAnimation)
    {
        _playerInputHandler.enabled = false;
        yield return new WaitForSeconds(interactionAnimation.length);
        _playerInputHandler.enabled = true;
    }


}
