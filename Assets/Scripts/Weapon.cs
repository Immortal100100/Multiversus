using UnityEngine;

public class Weapon : MonoBehaviour
{
    public Transform firePoint;
    public GameObject bulletPrefab;
    public Animator animator;
    void FixedUpdate(){
        if(Input.GetButton("Fire1")){
            Shoot();
            animator.SetBool("isShooting",true);
        }
        else{
            animator.SetBool("isShooting",false);
        }
    }

    void Shoot(){
        Instantiate(bulletPrefab,firePoint.position,firePoint.rotation);
    }
}
