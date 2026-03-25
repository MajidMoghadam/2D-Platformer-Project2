using UnityEngine;

public class Player : MonoBehaviour
{
    public float moveSpeed = 4f; //player speed left/right

    //jump variables
    public float jumpForce = 8f;    //how strong the jump is vertically
    public Transform groundCheck;   //Empty object at Players feet
    public float groundCheckRadius = 0.2f; //size of the circle used to detect ground
    public LayerMask groundLayer;   //Which layer the ground is on

    //internal variables
    private Rigidbody2D rb;         //reference to player rb
    private bool isGrounded;        //True if player is touching ground

    private Animator animator;      //reference to players animator


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        //horizontal movement
        //get the input from keyboard A/D or left/right arrows
        float moveInput = Input.GetAxis("Horizontal");
        //apply horizontal speed
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        //jump movement
        if(isGrounded && Input.GetButtonDown("Jump"))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        SetAnimation(moveInput);
    }

    private void SetAnimation(float moveInput)
    {
        if (isGrounded)
        {
            if (moveInput == 0)
            {
                animator.Play("Player_Idle");
            }
            else
            {
                animator.Play("Player_Run");
            }
        }
        else
        {
            if (rb.linearVelocityY > 0)
            {
                animator.Play("Player_Jump");
            }
            else
            {
                animator.Play("Player_Fall");
            }
        }
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }
}
