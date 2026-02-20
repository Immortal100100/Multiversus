using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Damage : MonoBehaviour
{
    public int health=100;
    public Animator animator;
    // Start is called before the first frame update
    public void TakeDamage(int damage){
        health-=damage;
        if(health<=0){
            Die();
        }
    }

    private void Die(){
        animator.SetTrigger("Death");
        StartCoroutine(WaitForFourSeconds());
        //
    }
     IEnumerator WaitForFourSeconds()
    {
        yield return new WaitForSeconds(1.0f);
    Destroy(gameObject);
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
