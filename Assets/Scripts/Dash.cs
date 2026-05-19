using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dash : MonoBehaviour
{
    BreckeyPlayerMovement moveScript;

    public float dashSpeed;
    public float dashTime;
    void Start()
    {
        moveScript = GetComponent<BreckeyPlayerMovement>();
    }

    void Update()
    {
        if (Input.GetKey("q"))
        {
            StartCoroutine(Daash());
        }

    }

    IEnumerator Daash()
    {
        float startTime = Time.time;

        while(Time.time < startTime + dashTime)
        {
            moveScript.controller.Move(moveScript.move * dashSpeed * Time.deltaTime);

            yield return null;
        }
    }

}
