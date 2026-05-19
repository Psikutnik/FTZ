
using UnityEngine;

public class WeaponChanger : MonoBehaviour
{
    public int selectedWeapon = 0;
    [System.NonSerialized]
    public Transform weaponName;
    Hand hand;
    Transform weapon;

    void Start()
    {
        weaponName = transform.Find("Hand");
        SelectWeapon();
    }

    // Update is called once per frame
    void Update()
    {
        int previousSelectedWeapon = selectedWeapon;

        if (Input.GetAxis("Mouse ScrollWheel") > 0f)
        {
            if (selectedWeapon >= transform.childCount - 1)
                selectedWeapon = 0;
            else
                selectedWeapon++;
        }
        if (Input.GetAxis("Mouse ScrollWheel") < 0f)
        {
            if (selectedWeapon <= 0)
                selectedWeapon = transform.childCount - 1;
            else
                selectedWeapon--;
        }

        if (previousSelectedWeapon != selectedWeapon)
        {
            SelectWeapon();
        }

    }

    void SelectWeapon()
    {
        int i = 0;
        foreach (Transform weapon in transform)
        {
            if (i == selectedWeapon)
            {
                weaponName = weapon.transform;
                weapon.gameObject.SetActive(true);
                hand = weapon.GetComponent<Hand>();
            }
            else
                weapon.gameObject.SetActive(false);
            i++;
        }
    }

}

