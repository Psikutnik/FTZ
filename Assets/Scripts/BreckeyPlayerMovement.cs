using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BreckeyPlayerMovement : MonoBehaviour
{
    public CharacterController controller;

    public float speed = 12f;
    public float runSpeed = 20f;
    public float slopeSpeed = 1f;
    public float gravity = -9.81f;
    public float jumpHeight = 3f;
    public Vector3 move;

    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    //GRAVITY AND GROUNDCHECK
    Vector3 velocity;
    bool isGrounded;

    //SLOPE SLIDE
    private Vector3 hitPointNormal;
    private Vector3 moveDirection;
    bool canJump = true;

    private bool IsSliding
    {
        get
        {
            if(isGrounded && Physics.Raycast(transform.position, Vector3.down, out RaycastHit slopeHit, 2f))
            {
                hitPointNormal = slopeHit.normal;
                return Vector3.Angle(hitPointNormal, Vector3.up) > controller.slopeLimit;
            }
            else
            {
                return false;
            }
        }
    }

    public Animator anim;


    void Update()
    {

        //Stupid walking animation controller
        {
            if ((Input.GetKey("w") || Input.GetKey("s") || Input.GetKey("a") || Input.GetKey("d")) && !Input.GetButtonDown("Fire1") && !Input.GetButton("Fire2"))
            {
                anim.SetBool("IsWalking", true);
                anim.SetFloat("Blend", 1f, .1f, Time.deltaTime);
            }
            else
            {
                anim.SetBool("IsWalking", false);
                anim.SetFloat("Blend", 0f, .1f, Time.deltaTime);
            }
        }

        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if(isGrounded && velocity.y < 0)
        {
            velocity.y = -6f;
      
        }
       

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

         move = Vector3.ClampMagnitude(transform.right * x + transform.forward * z, 1f);

        controller.Move(move * speed * Time.deltaTime);

        //RUN
        if (Input.GetKey("left shift") && Input.GetKey("w"))
        {
            controller.Move(move * speed * runSpeed * Time.deltaTime);
        }

        //JUMP
            if (Input.GetButtonDown("Jump") && isGrounded && canJump)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

            FindObjectOfType<AudioManager>().Play("Jump");
        }

        //GRAVITY
        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);

        //SLOPE SLIDE
        if (IsSliding)
        {

            moveDirection = new Vector3(hitPointNormal.x, -hitPointNormal.y, hitPointNormal.z) * slopeSpeed;
            controller.Move(moveDirection * Time.deltaTime);
            canJump = false;
        }
        else
        {
            canJump = true;
        }

        //Aiming
        {
            if (Input.GetButton("Fire2"))
            {
                controller.Move(move * (speed - speed -2f) * Time.deltaTime);

            }
        }
    }

}
