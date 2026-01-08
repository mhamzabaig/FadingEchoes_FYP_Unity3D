using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInputHandler))]

public class PlayerMovementController : MonoBehaviour
{
    Animator animator;

    public float walkSpeed = 15f;
    public float runSpeed = 30f;
    public float jumpPower = 8f;
    public float gravity = 9.8f;
    public float crouchSpeed = 3f;
    public float crouchHeight = 1.4f;
    public float defaultHeight = 1.7f;
    public bool isFacingRight = true;



    private Vector3 _moveDirection = Vector3.zero;
    
    private CharacterController _characterController;
    private PlayerInputHandler _playerInputHandler;
    private PlayerInteraction _playerInteraction;
    private bool _isMoving = true;
    private float yMovement;
    private SurfaceType _currentSurfaceType;

    private PlayerInteraction _playerInteractionHandler;
    

    void Start()
    {
       
        animator = GetComponent<Animator>();
        _characterController = GetComponent<CharacterController>();
        _playerInputHandler = GetComponent<PlayerInputHandler>();
        _playerInteraction = GetComponent<PlayerInteraction>();
        _playerInteractionHandler = GetComponent<PlayerInteraction>();
    }

    void Update()
    {
        fixYRotation();
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        
        
        //Vector3 back = transform.TransformDirection(Vector3.back);

        //Vector3 right = transform.TransformDirection(Vector3.right);
        
        _isMoving = _playerInputHandler.checkMovement();
        
        bool isRunning = _playerInputHandler.isRunning;
        // To Get the value of Y when player is interacting with Climbable objects
        yMovement = _playerInteraction.ClimbItem().y;
        float curSpeedX = _isMoving ? (isRunning ? runSpeed : walkSpeed) * _playerInputHandler.MoveInput.x : 0;
        
        // To sustain the value of y movement
        float movementDirectionY = _moveDirection.y;

        _moveDirection = (forward * curSpeedX);


        // Playing Sounds According to the PlayerSituation
        CheckGroundForSound();


        

        // Flip the face of player when he chagnes his direction
        if ((_moveDirection.x > 0 && !isFacingRight) || (_moveDirection.x < 0 && isFacingRight))
        {
            flipPlayer();

            
        }
        
        
        // Check EIther player is jumoing or not
        if (_playerInputHandler.isJumping && _characterController.isGrounded)
        {
            animator.SetBool("isJumping", true);
            // Running Jump Does not require yMovement as  it is a Root Animation and it will automatically update y-Axis
            if (!isRunning)
            {
                _moveDirection.y = jumpPower;
            }
        }
        else if(!_characterController.isGrounded)
        {
            animator.SetBool("isJumping", false);
            _moveDirection.y = movementDirectionY;
        }

        // Include yMovement if it's not zero
        if (yMovement != 0)
        {
            _moveDirection.y = yMovement;
        }
        else
        {
            // Activate Gravity if Player is in the Air and He is not Climbing
            if (!_characterController.isGrounded)
            {
                _moveDirection.y -= 2*gravity * Time.deltaTime;
            }
        }



        // Reduce height and Speed if Player is Crouched
        if (_playerInputHandler.isCrouched)
        {
            _characterController.height = crouchHeight;
            walkSpeed = crouchSpeed;
            runSpeed = crouchSpeed;

        }
        else
        {
            _characterController.height = defaultHeight;
            walkSpeed = 6f;
            runSpeed = 12f;
        }

        // Updating Speed of Player While Dragging Objects
        if(_playerInteractionHandler.isDraggingItem)
        {
            walkSpeed = crouchSpeed;
            runSpeed = crouchSpeed;

        }
        else
        {
            walkSpeed = 6f;
            runSpeed = 12f;
        }

        _characterController.Move(_moveDirection * Time.deltaTime);
    }

    void fixYRotation()
    {
        Quaternion currentRotation = transform.rotation;

        // Lock the Y rotation
        Quaternion newRotation = Quaternion.Euler(currentRotation.eulerAngles.x, 90f, currentRotation.eulerAngles.z);

        // Set the corrected rotation
        transform.rotation = newRotation;
    }

    void flipPlayer()
    {
        isFacingRight = !isFacingRight;

        Vector3 localScale = transform.localScale;
        localScale.z = -1f * localScale.z;
        transform.localScale = localScale;
    }

    private void CheckGroundForSound()
    {
        RaycastHit hit;
        
        if (Physics.Raycast(transform.position, Vector3.down, out hit, 1.1f))
        {

            if (_isMoving) 
            {
                SurfaceTypeIdentifier surface = hit.collider.GetComponent<SurfaceTypeIdentifier>();
                if (surface != null)
                {
                    _currentSurfaceType = surface.surfaceType;
                    PlayFootstepSound();
                }
            }
            else if((_characterController.isGrounded && !_isMoving) && (yMovement == 0))
            {
                SoundManager.Instance.PlaySound("PlayerBreathSound");
            }
        }
        
    }

    private void PlayFootstepSound()
    {
        switch (_currentSurfaceType)
        {
            case SurfaceType.Grass:
                SoundManager.Instance.PlaySound("WalkOnLeaves");
                SoundManager.Instance.PlaySound("WindSound");
                break;
            //case SurfaceType.Mud:
            //    SoundManager.Instance.PlaySound(mudFootstep);
            //    break;
            //case SurfaceType.Water:
            //    SoundManager.Instance.PlaySound(waterFootstep);
            //    break;
            case SurfaceType.IronFloor:
                SoundManager.Instance.PlaySound("IronFloorSound");
                break;
            case SurfaceType.WoodenFloor:
                SoundManager.Instance.PlaySound("WoodenFloorSound");
                break;
        }
    }

    public bool isPlayerOnGround()
    {
        return _characterController.isGrounded;
    }


}