using System.Collections;
using System.Collections.Generic;
using UnityEngine;




public class PlayerMovement : MonoBehaviour
{
    Rigidbody rb;
    public Camera cam;
    Vector3 moveDir;

    //WAKLIN AND RUNIN
    public float speed;
    public float speed2;
    public float acceleration;
    public float maxRunSpeed;
    bool isWalking = false;


    //GROUNDCHECK (taki mały :)
    public bool isGrounded;

    //JUMP
    Vector3 jump;
    float verticalVelocity;
    public float jumpForce = 2.0f;
    public float gravity;

    //SLIDE
    float originalHeight;
    public float reducedHeight;
    public float slideSpeed = 10f;
    Vector3 slideDir;
    public bool isSliding = false;

    


    //HAND
    public Animator anim;


    // Start is called before the first frame update
    void Start()
    {

        rb = GetComponent<Rigidbody>();


        jump = new Vector3(0.0f, 2.0f, 0.0f);
        speed2 = speed;


    }

    private void Update()
    {
        if (Input.GetKey("a"))
        {
            cam.transform.Rotate(0, 0, 0.1f);
        }
        if (Input.GetKey("d"))
        {
            cam.transform.Rotate(0, 0, -0.1f);
        }

        var vel = rb.velocity;
        float currentspeed = vel.magnitude;


        Debug.Log(currentspeed);

    }


    void FixedUpdate()
    {

        //WALK & RUN*
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        if ((Input.GetKey("w") || Input.GetKey("a") || Input.GetKey("s") || Input.GetKey("d")) && isSliding == false )
        {
            rb.velocity = (moveDir.normalized * speed2 * Time.deltaTime);
            anim.SetBool("IsRuning", true);

        }
        else 
        {          
            rb.velocity = new Vector3(0, 0, 0);
            anim.SetBool("IsRuning", false);
        } 

        moveDir = transform.right * x + transform.forward * z;
        
        if (Input.GetKey("left shift"))
        {
            Run();
        }
        else
        {
            speed2 = speed;
        }
        
        //JUMP & GROUNDCHECK
        if (isGrounded == true)
        {
            //speed2 = speed;
            

            verticalVelocity = -gravity * Time.deltaTime;
            if (Input.GetKey("space")  && isSliding == false)
            {
                verticalVelocity = jumpForce;
                isGrounded = false;
            }
        }
        else
        {
            //speed2 = speed / 1.5f;
            //rb.drag = 1f;
            verticalVelocity -= gravity * Time.deltaTime;

        }
        Vector3 moveVector = new Vector3(0, verticalVelocity, 0);
        rb.AddForce(moveVector * gravity * Time.deltaTime);

        //DESCEND
        if (isGrounded == false && Input.GetKey("c"))
        {
            verticalVelocity -= 100f;
        }

        //SLIDE
        if (Input.GetKey("c") && isGrounded == true)
        {
            Sliding();
            isSliding = true;

        }
        else
        {
            cam.transform.localPosition = Vector3.up * 0.53f;
            isSliding = false;
            slideDir = transform.forward;
        }

       

        //DIRECTION OF SLIDE
        if (isSliding == false)
        {
            if (Input.GetKey("w"))
            {
                FindObjectOfType<AudioManager>().Play("slide");
                slideDir = transform.forward;
            }
            if (Input.GetKey("s"))
            {
                slideDir = -transform.forward;
            }
            if (Input.GetKey("a"))
            {
                slideDir = -transform.right;
            }
            if (Input.GetKey("d"))
            {
                slideDir = transform.right;
            }

            if (Input.GetKey("w") && Input.GetKey("a"))
            {
                slideDir = transform.TransformVector(-0.5f, 0, 0.8f);
            }
            if (Input.GetKey("w") && Input.GetKey("d"))
            {
                slideDir = transform.TransformVector(0.5f, 0, 0.8f);
            }
            if (Input.GetKey("s") && Input.GetKey("a"))
            {
                slideDir = transform.TransformVector(-0.5f, 0, -0.8f);
            }
            if (Input.GetKey("s") && Input.GetKey("d"))
            {
                slideDir = transform.TransformVector(0.5f, 0, -0.8f);
            }

        }
    

    }
    //*SLIDE
    void Sliding()
    {
        cam.transform.localPosition = Vector3.down * 0.53f;
        rb.AddForce(slideDir * slideSpeed * Time.deltaTime);

    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.layer == 8)
        {
            isGrounded = true;
        }
    }
    //*RUN
    void Run()
    {
        if (speed2 < maxRunSpeed)
        {
            speed2 = speed2 + acceleration;
        }

    }

}
