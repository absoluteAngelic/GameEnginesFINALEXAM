using UnityEngine;
using UnityEngine.Pool;

public class Bullet : MonoBehaviour
{
    [SerializeField] float bulletSpeed;
    [SerializeField] int damage;
    public IObjectPool<Bullet> Pool { get; set; }

    void Start()
    {
        SetSpeed();
    }

    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Enemy"))
        {
            collision.gameObject.GetComponent<Enemy>().TakeDamage(damage);
        }

        Pool.Release(this);
    }

    public void SetSpeed()
    {
        this.gameObject.GetComponent<Rigidbody2D>().linearVelocityY = bulletSpeed;
    }
}
