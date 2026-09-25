using UnityEngine;

public class PlayerMovementScript : MonoBehaviour
{
    [Header("Movement Settings")]
    /// <summary>
    /// The speed at which the player moves
    /// </summary>
    [SerializeField] private float movementSpeed;

    /// <summary>
    /// The speed at which the player moves while crouched
    /// </summary>
    [SerializeField] private float crouchedMovementSpeed;

    /// <summary>
    /// The acceleration applied due to gravity
    /// </summary>
    [SerializeField] private float gravity;


    /// <summary>
    /// The player's character controller
    /// </summary>
    private CharacterController characterController;

    /// <summary>
    /// The working player velocity
    /// </summary>
    private Vector3 playerVelocity = Vector3.zero;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitializePlayer();
    }

    // Update is called once per frame
    void Update()
    {
        ApplyGravity();
        MovePlayer();
        GetCurrentVelocity();
    }

    /// <summary>
    /// InitializePlayer gets the character controller component
    /// </summary>
    private void InitializePlayer()
    {
        characterController = GetComponent<CharacterController>();

        if (!characterController)
        {
            Debug.LogError($"{this.gameObject} is missing a Character Controller");
        }
    }

    /// <summary>
    /// GetCurrentVelocity updates the playerVelocity variable to the player's current velocity
    /// </summary>
    private void GetCurrentVelocity()
    {
        playerVelocity = characterController.velocity;
    }

    /// <summary>
    /// ApplyGravity subtracts the gravity variable from the player's vertical velocity
    /// </summary>
    private void ApplyGravity()
    {
        if (!characterController.isGrounded)
        {
            playerVelocity.y -= gravity;
        }
    }

    /// <summary>
    /// MovePlayer applys the final velocity to the player
    /// </summary>
    private void MovePlayer()
    {
        characterController.Move(playerVelocity * Time.deltaTime);
    }
}
