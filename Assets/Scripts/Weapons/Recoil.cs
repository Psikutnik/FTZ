using UnityEngine;

public class Recoil : MonoBehaviour
{
    //Rotation
    private Vector3 currentRotation;
    private Vector3 targetRotation;

    public Hand hand;
     Transform weponTransform;
    public WeaponChanger weaponChanger;



    void Update()
    {
        weponTransform = weaponChanger.weaponName;
        //hand = weponTransform.GetComponent<Hand>();
        if (hand == null)
        {
            return;
        }

        targetRotation = Vector3.Lerp(targetRotation, Vector3.zero, hand.returnSpeed * Time.deltaTime);
        currentRotation = Vector3.Slerp(currentRotation, targetRotation, hand.snappiness * Time.fixedDeltaTime);
        transform.localRotation = Quaternion.Euler(currentRotation);
    }


    public void RecoilFire()
    {
        targetRotation += new Vector3(hand.recoilX, Random.Range(-hand.recoilY, hand.recoilY), Random.Range(-hand.recoilZ, hand.recoilZ));
    }

    public void AimedRecoilFire()
    {
        targetRotation += new Vector3(hand.aimRecoilX, Random.Range(-hand.aimRecoilY, hand.aimRecoilY), Random.Range(-hand.aimRecoilZ, hand.aimRecoilZ));
    }
}
