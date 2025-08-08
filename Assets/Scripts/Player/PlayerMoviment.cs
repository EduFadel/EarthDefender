using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement configs")] public float walkSpeed = 6f;
    public float runSpeed = 12f;
    public float jumpPower = 7f;
    public float gravity = 10f;
    public float crouchSpeed = 3f;
    public float defaultHeight = 2f;
    public float crouchHeight = 1f;
    public float lookSpeed = 2f;
    public bool isMoving;
    public bool isRunning;
    public PlayerHealthManager healthManager;

    [Header("Audio configs")] public AudioSource playerAudioSource;
    public AudioClip[] playerAudios;

    private float originalWalkSpeed;
    private float originalRunSpeed;
    private bool canMove = true;
    private Vector3 moveDirection = Vector3.zero;
    private CharacterController characterController;
    
    void Start()
    {
        originalWalkSpeed = walkSpeed;
        originalRunSpeed = runSpeed;
        characterController = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Time.timeScale == 0) return;
        // Movimento
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        float curSpeedX = canMove ? (isRunning ? runSpeed : walkSpeed) * Input.GetAxis("Vertical") : 0;
        float curSpeedY = canMove ? (isRunning ? runSpeed : walkSpeed) * Input.GetAxis("Horizontal") : 0;
        float movementDirectionY = moveDirection.y;
        moveDirection = (forward * curSpeedX) + (right * curSpeedY);

        if (Input.GetButton("Jump") && canMove && characterController.isGrounded)
        {
            moveDirection.y = jumpPower;
        }
        else
        {
            moveDirection.y = movementDirectionY;
        }

        if (!characterController.isGrounded)
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }

        // Agachar
        if (Input.GetKey(KeyCode.C) && canMove)
        {
            characterController.height = crouchHeight;
            walkSpeed = crouchSpeed;
            runSpeed = crouchSpeed;
        }
        else
        {
            characterController.height = defaultHeight;
            walkSpeed = originalWalkSpeed;
            runSpeed = originalRunSpeed;
        }

        characterController.Move(moveDirection * Time.deltaTime);

        // Rotação horizontal do corpo
        if (canMove)
        {
            float mouseX = Input.GetAxis("Mouse X") * lookSpeed;
            transform.Rotate(0, mouseX, 0);
        }

        isMoving = characterController.isGrounded && (Mathf.Abs(Input.GetAxis("Vertical")) > 0.1f || Mathf.Abs(Input.GetAxis("Horizontal")) > 0.1f);
        
        if (isMoving)
        {
            if (!playerAudioSource.isPlaying)
            {
                playerAudioSource.Stop();
                playerAudioSource.clip = playerAudios[0];
                playerAudioSource.volume = 1;
                playerAudioSource.loop = true;
                playerAudioSource.Play();
                Debug.Log(playerAudioSource.pitch);
            }
        }
        else
        {
            if (playerAudioSource.isPlaying)
            {
                playerAudioSource.Stop();
            }
        }
    }
}