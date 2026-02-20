using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed=20f;
    public Rigidbody2D rb;
    // Start is called before the first frame update
    void Start()
    {
        rb.velocity=transform.right*speed;
        Invoke("Destroy",6f);
    }

    void OnTriggerEnter2D(Collider2D hitInfo){
        Damage enemy= hitInfo.GetComponent<Damage>();
        if(enemy!=null){
            enemy.TakeDamage(10);
        }
        Destroy(gameObject);
    }
    private void Destroy(){
        Destroy(gameObject);
    }
}
