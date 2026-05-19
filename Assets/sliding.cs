using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sliding : MonoBehaviour
{

    [Header("References")]
    public Transform orientation;
    public Transform playerObj;
    private Rigidbody rb;
    private DavesPlayerMovement pm;

    [Header("Sliding")]
    public float maxSlideTime;
    public float slideForce;
    private float slideTimer;
    private bool canSlide = true;
    Vector3 inputDirection;
    float forceSlideTimer;

    public float slideYScale;
    private float startYScale;

    [Header("Input")]
    public KeyCode slideKey = KeyCode.C;
    private float horizontalInput;
    private float vertcialInput;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        pm = GetComponent<DavesPlayerMovement>();

        startYScale = playerObj.localScale.y;
    }

    private void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        vertcialInput = Input.GetAxisRaw("Vertical");

        if(Input.GetKeyDown(slideKey) && (horizontalInput != 0 || vertcialInput != 0))
        {
            StartSlide();
        }
        if (Input.GetKeyUp(slideKey) && pm.isSliding)
        {
            StopSlide();
        }
    }

    private void FixedUpdate()
    {
        if(pm.isSliding == true)
        {
            SlidingMovement();
        }
    }

    private void StartSlide()
    {
        pm.isSliding = true;

        playerObj.localScale = new Vector3(playerObj.localScale.x, slideYScale, playerObj.localScale.z);
        rb.AddForce(Vector3.down * 5f, ForceMode.Impulse);

        slideTimer = maxSlideTime;
        forceSlideTimer = maxSlideTime * 1.1f;
    }
    private void SlidingMovement()
    {
        if(canSlide == true)
        {
            inputDirection = orientation.forward * vertcialInput + orientation.right * horizontalInput;
        }

        // sliding normal
        if(!pm.OnSlope() || rb.velocity.y > -0.1f)
        {
            rb.AddForce((inputDirection.normalized  * slideForce) * forceSlideTimer);

           
            forceSlideTimer -= Time.deltaTime;

            slideTimer -= Time.deltaTime;

            canSlide = false;

        }

        // slididng down a slope
        else
        {
            rb.AddForce(pm.GetSlopeMoveDirection(inputDirection) * slideForce, ForceMode.Force);
        }

        if(slideTimer <= 0)
        {
            StopSlide();
        }
    }
    private void StopSlide()
    {
        playerObj.localScale = new Vector3(playerObj.localScale.x, startYScale, playerObj.localScale.z);

        pm.isSliding = false;

        canSlide = true;
    }
}
