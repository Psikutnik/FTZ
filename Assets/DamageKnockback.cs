using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageKnockback : MonoBehaviour

{
    public float min = 2f;
    public float max = 3f;
    // Use this for initialization
    void Start()
    {

        min = transform.localPosition.z;
        max = transform.localPosition.z + 3;

    }

    // Update is called once per frame
    void Update()
    {


        transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, Mathf.PingPong(Time.time * 2, max - min) + min);

    }

}






