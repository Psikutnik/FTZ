using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class Klass : MonoBehaviour
{
    public bool sex;
    [HideInInspector]
    public int classIndex;

    //Movement stats
    public float crouchingSpeed = 0f;

    public GameObject expertLoadout;
    public GameObject sniperLoadout;
    public GameObject enforcerLoadout;

    public void Start()
    {
        ChangeClass();
        if (SceneManager.GetActiveScene().buildIndex != 0 && gameObject != null)
        {
            for (var i = gameObject.transform.childCount - 1; i >= 0; i--)
            {
                (gameObject.transform.GetChild(i).gameObject).SetActive(true);
            }        
        }
    }
    public void ChangeClass()
    {
        switch (classIndex)
        {
            case 1:
                Debug.Log("Expert");
                expertLoadout.SetActive(true);
                sniperLoadout.SetActive(false);
                enforcerLoadout.SetActive(false);

                crouchingSpeed = 0f;
                break;
            case 2:
                Debug.Log("Sniper");
                expertLoadout.SetActive(false);
                sniperLoadout.SetActive(true);
                enforcerLoadout.SetActive(false);

                crouchingSpeed = 4f;
                break;
            case 3:
                Debug.Log("Enforcer");
                expertLoadout.SetActive(false);
                sniperLoadout.SetActive(false);
                enforcerLoadout.SetActive(true);

                crouchingSpeed = 4f;
                break;
        }
    }
}
