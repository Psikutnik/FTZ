using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponPov : MonoBehaviour
{
    Transform tr;
    WeaponSway wepSway;

    void Start()
    {
        tr = gameObject.GetComponent<Transform>();
        wepSway = gameObject.GetComponent<WeaponSway>();

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown("k"))
        {
            wepSway.initialPosition = wepSway.initialPosition + new Vector3(0,0,0.1f);
        }
        if (Input.GetKeyDown("j"))
        {
            wepSway.initialPosition = wepSway.initialPosition + new Vector3(0, 0, -0.1f);
        }

    }
}
