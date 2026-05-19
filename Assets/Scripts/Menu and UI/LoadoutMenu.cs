using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadoutMenu : MonoBehaviour
{
    //public GameObject load1;
   // public GameObject load2;
    public GameObject Player;

    public void ChooseLoad(int value)
    {
        if(value == 0)
        {
           Klass klass =  Player.GetComponent<Klass>();
            klass.classIndex = 1;
            Instantiate(klass);
         
        }
        if (value == 1)
        {
            Klass klass = Player.GetComponent<Klass>();
            klass.classIndex = 2;
            Instantiate(klass);
        }
        if (value == 2)
        {
            Klass klass = Player.GetComponent<Klass>();
            klass.classIndex = 3;
            Instantiate(klass);
        }

    }
}
