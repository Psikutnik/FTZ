using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class Hand : MonoBehaviour
{
    public Camera fpsCam;

    public Animator anim;

    public LayerMask Enemy;

    public string shotSound;
    public string reloadSound;


    public ParticleSystem particle;
    public ParticleSystem muzzleFlash;

    bool canShoot = true;
    Melee melee;
    public float fireRate = 1f; //should not be faster than animation i think


    public float damage = 1f;
    public float penetrationPower;
    public int bulletsPerShot;
    public float inaccuracyDistance;

    //Ammo & Reload
    public int magAmmo = 4;
    public int pickupAmmoSize;
    public int startAmmo;
    int maxAmmo;
    private int currentMagAmmo;
    private int pastCurrentMagAmmo;
    public float reloadTime = 1f;

    public float knockbackPower = 1000f;

    bool isReloading = false;

    public GameObject bulletHole;

    //Text
    public Text ammoText;

    //Aiming
    bool isAiming = false;
    public Transform defaultWeaponPosition;
    public Transform weaponPosition;
    public Transform aimedWeaponPosition;
    public float aimingSpeed = 0.02f;
    public float cameraAimingValue;
    public float cameraAimingSpeed;

    //Weapon Sway
    private float initialAmount;
    private float initialMaxAmount;

    public float swayAmount;
    public float swayMaxAmount;
    public float swaySpeed;

    //Movement Sway

    //Laser
    public Transform muzzle;
    public GameObject laser;
    public float laserFadeDuration;

    //Camera Shake
    public float shakeTime = 1f;
    public float shakePower = 1f;

    //Penetration
    float penetrationDamage1;
    float penetrationDamage2;

    //Recoil_________________________________________Start

    public Recoil recoilScript;

    //Hipfire Recoil
    public float recoilX;
    public float recoilY;
    public float recoilZ;

    //ADS Recoil
    public float aimRecoilX;
    public float aimRecoilY;
    public float aimRecoilZ;

    //Settings
    public float snappiness;
    public float returnSpeed;

    //Recoil_________________________________________End


    private void Start()
    {
        melee = gameObject.GetComponent<Melee>();

         penetrationDamage1 = damage;
         penetrationDamage2 = damage;

        currentMagAmmo = magAmmo;
        maxAmmo = startAmmo;
        initialMaxAmount = gameObject.GetComponent<WeaponSway>().maxAmount;
        initialAmount = gameObject.GetComponent<WeaponSway>().amount;
        

    }



    void Update()
    {
        ammoText.text = (currentMagAmmo - 1).ToString() + "/" + (maxAmmo - 1);

        if(isReloading == true)
        {
            return;
        }

        if((currentMagAmmo == 1 && Input.GetButtonDown("Fire1")) && maxAmmo > 1 || (Input.GetKey("r") && currentMagAmmo != magAmmo) && maxAmmo > 1)
        {
            fpsCam.fieldOfView = 60f;
            weaponPosition.position = defaultWeaponPosition.position;
            StartCoroutine(Reload());
            return;
        }




        if (currentMagAmmo <= 1)
        {
            anim.SetBool("IsEmpty", true);
            canShoot = false;
        }
        if (currentMagAmmo > 1)
        {
            anim.SetBool("IsEmpty", false);
        }
        

        if (Input.GetButton("Fire1") && canShoot == true && melee.canShootMelee == true)
        {
                Shoot();
            if (Input.GetButton("Fire2"))
            {
                recoilScript.AimedRecoilFire();
            }
            if(!Input.GetButton("Fire2"))
            {
                recoilScript.RecoilFire();
            }

            currentMagAmmo--;
            StartCoroutine(fpsCam.GetComponent<CameraShake>().Shake(shakeTime, shakePower));
           
            anim.SetBool("IsShooting", true);
            anim.SetBool("IsMelee", false);
            anim.SetBool("IsWalking", false);
            particle.Play();
            muzzleFlash.Play();
            FindObjectOfType<AudioManager>().Play(shotSound);

            canShoot = false;
            Invoke("ShootTimer", fireRate);
        }
        else
        {

            anim.SetBool("IsShooting", false);
        }
        //Aiming
        {
            if (Input.GetButton("Fire2") && melee.canShootMelee == true)
            {

                gameObject.GetComponent<WeaponSway>().maxAmount = swayMaxAmount;
                gameObject.GetComponent<WeaponSway>().amount = swayAmount;


                fpsCam.fieldOfView = Mathf.Lerp(fpsCam.fieldOfView, cameraAimingValue, cameraAimingSpeed);
                anim.SetBool("IsAiming", true);
                weaponPosition.position = Vector3.MoveTowards(weaponPosition.position, aimedWeaponPosition.position, aimingSpeed * Time.deltaTime);
                isAiming = true;

            }
            else 
            {

                gameObject.GetComponent<WeaponSway>().maxAmount = initialMaxAmount;
                gameObject.GetComponent<WeaponSway>().amount = initialAmount;

                fpsCam.fieldOfView = Mathf.Lerp(fpsCam.fieldOfView, 60f, cameraAimingSpeed);
                anim.SetBool("IsAiming", false);
                weaponPosition.position = Vector3.MoveTowards(weaponPosition.position, defaultWeaponPosition.position, aimingSpeed * Time.deltaTime);
                isAiming = false;

                
            }

        }



        //Inpsect
        if (Input.GetKeyDown("f"))
        {
            anim.SetBool("IsInspecting", true);
        }
        else
        {
            anim.SetBool("IsInspecting", false);
        }

    }
    void Shoot()
    {
        for (int i = 0; i < bulletsPerShot; i++)
        {            

            RaycastHit hit;
            Vector3 shootingDir = GetShootingDirection();
            if (Physics.Raycast(fpsCam.transform.position, shootingDir, out hit, Enemy))
            {
                CreateLaser(hit.point);

                GameObject chain = hit.transform.gameObject;
                if (chain.tag == "Chain")
                {
                    chain.GetComponent<Rigidbody>().AddForce(fpsCam.transform.forward * knockbackPower);
                    
                }

                GameObject prop = hit.transform.gameObject;
                if (prop.tag == "Prop")
                {                  
                    Rigidbody propRb = prop.GetComponent<Rigidbody>();
                    if(propRb != null)
                    {
                        propRb.AddForce(fpsCam.transform.forward * knockbackPower);
                    }

                    //prop.GetComponent<Rigidbody>().AddForce(fpsCam.transform.forward * knockbackPower);

                }

                //Jeśli się zastanawiasz to tak. Pierdoli mnie optymalizacja.
                EnemyLimb limb = hit.transform.GetComponent<EnemyLimb>();
                if (limb != null)
                {
                    limb.EnemyRagdoll.GetComponent<EnemySound>().isFirst = true;
                    Debug.Log(limb);
                    limb.GetComponent<Rigidbody>().AddForce(fpsCam.transform.forward * knockbackPower);
                    limb.TakeDamage(damage);


                        RaycastHit hit2;
                        if (Physics.Raycast(hit.transform.position, shootingDir, out hit2, Enemy))
                        {
                             limb = hit2.transform.GetComponent<EnemyLimb>();
                            if (limb != null)
                            {
                                //limb.EnableRagdoll();
                                limb.GetComponent<Rigidbody>().AddForce(fpsCam.transform.forward * knockbackPower);
                            penetrationDamage1 = damage * penetrationPower;
                                limb.TakeDamage(penetrationDamage1);

                            RaycastHit hit3;
                            if (Physics.Raycast(hit2.transform.position, shootingDir, out hit3, Enemy))
                            {
                                limb = hit3.transform.GetComponent<EnemyLimb>();
                                if (limb != null)
                                {
                                    //limb.EnableRagdoll();
                                    limb.GetComponent<Rigidbody>().AddForce(fpsCam.transform.forward * knockbackPower);
                                    penetrationDamage2 = penetrationDamage1 * penetrationPower;
                                    limb.TakeDamage(penetrationDamage2);

                                    RaycastHit hit4;
                                    if (Physics.Raycast(hit3.transform.position, shootingDir, out hit4, Enemy))
                                    {
                                        limb = hit4.transform.GetComponent<EnemyLimb>();
                                        if (limb != null)
                                        {
                                            //limb.EnableRagdoll();
                                            limb.GetComponent<Rigidbody>().AddForce(fpsCam.transform.forward * knockbackPower);
                                            penetrationDamage1 = penetrationDamage2 * penetrationPower;
                                            limb.TakeDamage(penetrationDamage1);
                                        }
                                    }
                                }
                            }
                        }
                        }                               
                    
                }
                else if (hit.transform.gameObject.tag != "Prop")
                {
                    GameObject newBulletHole = Instantiate(bulletHole, hit.point + hit.normal * 0.001f, Quaternion.identity) as GameObject;
                    newBulletHole.transform.LookAt(hit.point + hit.normal);
                    newBulletHole.transform.Rotate(new Vector3(90f, 0f, 0f));

                    Destroy(newBulletHole, 5f);
                }

            }
            else
            {
                CreateLaser(fpsCam.transform.position + shootingDir * 1000);
            }
        }

    }

    void ShootTimer()
    {
        canShoot = true;
    }

    IEnumerator Reload()
    {
        Debug.Log("Reload");
        isReloading = true;
        anim.SetBool("IsReloading", true);
        anim.SetBool("IsShooting", false);
        anim.SetBool("IsAltShooting", false);
        anim.SetBool("IsAiming", false);
        anim.SetBool("IsMelee", false);
        FindObjectOfType<AudioManager>().Play(reloadSound);
        transform.parent.GetComponent<WeaponChanger>().enabled = false;
        if(melee != null)
        {
            melee.enabled = false;
        }

        yield return new WaitForSeconds(reloadTime);

        transform.parent.GetComponent<WeaponChanger>().enabled = true;
        anim.SetBool("IsReloading", false);
        isReloading = false;

        if(currentMagAmmo + maxAmmo < magAmmo)
        {
            pastCurrentMagAmmo = currentMagAmmo;
            currentMagAmmo = pastCurrentMagAmmo + maxAmmo - 1;
            maxAmmo = 1;
        }
        if (currentMagAmmo + maxAmmo >= magAmmo)
        {
            maxAmmo = maxAmmo - (magAmmo - currentMagAmmo);
            currentMagAmmo = magAmmo;
        }
        if(maxAmmo <= 0)
        {
            maxAmmo = 1;
            
        }
            
        
        canShoot = true;
        if (melee != null)
        {
            melee.enabled = true;
        }
    }

    Vector3 GetShootingDirection()
    {

        Vector3 targetPos = fpsCam.transform.position + fpsCam.transform.forward;
        targetPos = new Vector3(
            targetPos.x + Random.Range(-inaccuracyDistance, inaccuracyDistance),
            targetPos.y + Random.Range(-inaccuracyDistance, inaccuracyDistance),
            targetPos.z + Random.Range(-inaccuracyDistance, inaccuracyDistance)
            );

        Vector3 direction = targetPos - fpsCam.transform.position;
        return direction.normalized;
    }

    void CreateLaser(Vector3 end)
    {
        LineRenderer lr = Instantiate(laser).GetComponent<LineRenderer>();
        lr.SetPositions(new Vector3[2] { muzzle.position, end });
        StartCoroutine(FadeLaser(lr));
    }

    IEnumerator FadeLaser(LineRenderer lr)
    {
        float alpha = 1;
        while (alpha > 0)
        {
            alpha -= Time.deltaTime / laserFadeDuration;
            lr.startColor = new Color(lr.startColor.r, lr.startColor.g, lr.startColor.b, alpha);
            lr.endColor = new Color(lr.endColor.r, lr.endColor.g, lr.endColor.b, alpha);
            yield return null;
        }
    }
}
