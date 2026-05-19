using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveGun : MonoBehaviour
{


    private bool dirRight = true;
    public float speed = 1f;
    Vector3 startPosition;
    Vector3 rightPosition = new Vector3(-0.03f, 0.1595746f, -2.35f); //past the values from in editor (pierdole to)
    Vector3 leftPosition = new Vector3(-1.03f, 0.1595746f, -2.35f);


    public PlayerMovement playerMovement;
    private void Start()
    {
        startPosition = transform.localPosition;
    }

    void Update()
    {

        if (((Input.GetKey("w") || Input.GetKey("a") || Input.GetKey("s") || Input.GetKey("d")) && playerMovement.isGrounded == true) && !Input.GetKey("c"))
        {
            if (dirRight)
                transform.localPosition = Vector3.MoveTowards(transform.localPosition, rightPosition, Time.deltaTime * speed);
            else
                transform.localPosition = Vector3.MoveTowards(transform.localPosition, leftPosition, Time.deltaTime * speed);
        }
        else if (transform.localPosition != startPosition )
        {
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, startPosition, Time.deltaTime * speed);
        }

        if (transform.localPosition.x >= -0.43f)
        {
            dirRight = false;
        }

        if (transform.localPosition.x <= -0.63f)
        {
            dirRight = true;
        }
    }

    
}
