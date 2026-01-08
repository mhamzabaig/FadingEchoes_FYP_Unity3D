
using UnityEngine;

[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerAnimStateController : MonoBehaviour
{
    Animator animator;
    int isWalkingHash;
   
    private PlayerInputHandler _playerInputHandler;
    private PlayerMovementController _playerMovementController;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        isWalkingHash = Animator.StringToHash("isWalking");
        _playerInputHandler = GetComponent<PlayerInputHandler>();
        _playerMovementController = GetComponent<PlayerMovementController>();
    }

    // Update is called once per frame
    void Update()
    {
        // Getting Walking hashed value from integer for optimization
        bool isWalking = animator.GetBool(isWalkingHash);

        // Connecting Animator hooks 
        bool isRunning = animator.GetBool("isRunning");
        bool isCrouched = animator.GetBool("isCrouched");

        // Getting Input values from input System
        bool isMovePressed = _playerInputHandler.checkMovement();
        bool crouchPressed = _playerInputHandler.isCrouched;
        bool runPressed = _playerInputHandler.isRunning;


        // Player was and is still Walking
        if (!isWalking && isMovePressed)
        {
            animator.SetBool("isWalking", true);
        }
        //Player was walking and stopped now 
        else if (isWalking && !isMovePressed)
        {
            animator.SetBool("isWalking", false);
        }

        // player is crouched 
        if (crouchPressed && (!isCrouched && _playerMovementController.isPlayerOnGround()))
        {
            animator.SetBool("isCrouched", true);
        }
        else if(!crouchPressed && isCrouched)
        {
            animator.SetBool("isCrouched", false);
        }

        if (Input.GetKey(KeyCode.Q))
        {
            animator.SetBool("isFacingRight", true);
        }
        else
        {
            animator.SetBool("isFacingRight", false);
        }

        //Player was walking then start running
        if (!isRunning && (isMovePressed && runPressed))
        {
            animator.SetBool("isRunning", true);
        }
        // player was running and now he stopped running
        if (isRunning && (!isMovePressed || !runPressed))
        {
            animator.SetBool("isRunning", false);
        }

    }

}
