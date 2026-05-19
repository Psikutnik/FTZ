using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AIRat : MonoBehaviour
{

    Rigidbody rb;
    public float rotationSpeed;
    public float Speed;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        //y = Random.Range(0.1f, 1);
    }

    // Update is called once per frame
    void Update()
    {
        
        rb.transform.Rotate(new Vector3(0, rotationSpeed, 0));
        rb.velocity = -transform.forward *1f;
        
    }
}
