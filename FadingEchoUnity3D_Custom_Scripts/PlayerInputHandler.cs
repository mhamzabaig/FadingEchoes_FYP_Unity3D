using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    public Vector2 MoveInput { get; private set; }
    public bool isJumping { get; private set; }
    public bool isCrouched { get; private set; }
    public bool isRunning { get; private set; }


    private PlayerInputSystem _playerInput;
    private InputAction _moveAction;
    private InputAction _jumpAction;
    private InputAction _crouchAction;
    private InputAction _runningAction;

    private void Awake()
    {
        _playerInput = new PlayerInputSystem();
    }

    private void OnEnable()
    {
        _moveAction = _playerInput.CharacterController.Movement;
        _jumpAction = _playerInput.CharacterController.Jump;
        _crouchAction = _playerInput.CharacterController.Crouch;
        _runningAction = _playerInput.CharacterController.Running;
        
        _moveAction.Enable();
        _jumpAction.Enable();
        _crouchAction.Enable();
        _runningAction.Enable();

        _jumpAction.performed += OnJumpPerformed;
        _jumpAction.canceled += OnJumpCanceled;

        _crouchAction.performed += OnCrouchPerformed;
        _crouchAction.canceled += OnCrouchCanceled;

        _runningAction.performed += OnRunningPerformed;
        _runningAction.canceled += OnRunningCanceled;
    }

    private void OnDisable()
    {
        _moveAction.Disable();
        _jumpAction.Disable();
        _runningAction.Disable();
        _crouchAction.Disable();

        _jumpAction.performed -= OnJumpPerformed;
        _jumpAction.canceled -= OnJumpCanceled;

        _crouchAction.performed -= OnCrouchPerformed;
        _crouchAction.canceled -= OnCrouchCanceled;

        _runningAction.performed -= OnRunningPerformed;
        _runningAction.canceled -= OnRunningCanceled;
    }

    void Update()
    {
        MoveInput = _moveAction.ReadValue<Vector2>();    
    }

    public bool checkMovement()
    {
        if (MoveInput.x != 0)
        {
            return true;
        }
        return false;
    }

    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        isJumping = true;
    }

    private void OnJumpCanceled(InputAction.CallbackContext context)
    {
        isJumping = false;
    }

    private void OnCrouchPerformed(InputAction.CallbackContext context)
    {
        isCrouched = true;
    }

    private void OnCrouchCanceled(InputAction.CallbackContext context)
    {
        isCrouched = false;
    }

    private void OnRunningPerformed(InputAction.CallbackContext context)
    {
        isRunning = true;
    }

    private void OnRunningCanceled(InputAction.CallbackContext context)
    {
        isRunning = false;
    }
}
