using UnityEngine;
using Unity.Netcode;

public class PlayerMovement:NetworkBehaviour
{
    public CharacterController2D controller;
    public Animator animator;

    float horizontalMove=0f;
    public float runSpeed=4000f;
    public float jump = 5f;
    //bool crouch=false;
    public GameObject Camera;
    SpriteRenderer sp;
    Rigidbody2D rb;
    public float raycastDistance = 1.0f;
    public LayerMask groundLayer;
    bool OnGround = true;
    //Update is called once per frame

    private void Start()
    {
        animator = GetComponent<Animator>();
        sp = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        if (IsOwner)
        {
            Camera.SetActive(true);
        }
        else
        {
            Camera.SetActive(false);
        }
    }
    void Update()
    {
        if (!IsOwner) return;
        horizontalMove=Input.GetAxisRaw("Horizontal")*runSpeed;
        animator.SetFloat("Speed",Mathf.Abs(horizontalMove));
        if (horizontalMove < 0)
        {
            sp.flipX = true;
        }
        else
        {
            sp.flipX = false;
        }
        rb.velocity = new Vector3 (horizontalMove * runSpeed, rb.velocity.y);

        /*RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector2.down, out hit, raycastDistance, groundLayer))
        {
            OnGround = true;
            Debug.Log("Object is on the ground!");
        }
        else
        {
            OnGround = false;
            // Object is not on the ground
            Debug.Log("Object is not on the ground!");
        }*/

        if (Input.GetButtonDown("Jump"))
        {
            if (OnGround)
            {
                rb.AddForce(Vector2.up*jump,ForceMode2D.Impulse);
                Debug.Log("Jump");
            }
        }
    }
    public void OnLanding()
    {
        animator.SetBool("isJumping",false);
        Debug.Log("Landed");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.parent.CompareTag("Ground"))
        {
            OnGround = true;
            OnLanding();
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.transform.parent.CompareTag("Ground"))
        {
            OnGround = false;
            animator.SetBool("isJumping", true);
        }
    }
}