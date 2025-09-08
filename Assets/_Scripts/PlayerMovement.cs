using Unity.Mathematics;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController characterController;
    public float speed = 15;
    private Vector3 move;

    public float gravity = -12;
    public float jumpForce = 6;
    private Vector3 velocity;
    [SerializeField] private Transform groundCheck;
    public LayerMask groundLayer;
    private bool isGrounded;

    [SerializeField] private Animator animWaepon;
    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
        Jump();
    }
    private void Movement()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        
        move = transform.right * h + transform.forward * v;
        animWaepon.SetFloat(AnimationFPS.SPEED, math.abs(move.magnitude));
        characterController.Move(move * speed * Time.deltaTime);
    }
    private void AddForce()
    {
        velocity.y = jumpForce;
    }
    private void Jump()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, 0.1f, groundLayer);
        if (isGrounded && velocity.y < 0)
            velocity.y = -1f;
        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            AddForce();
        }
        else if (!isGrounded)
        {
            velocity.y += gravity * Time.deltaTime;
        }
        characterController.Move(velocity * Time.deltaTime);
    }
}
