using UnityEngine;

public class PlayerController : Singleton<PlayerController>
{
    public int lives;
    [SerializeField] float moveSpeed;
    [SerializeField] Transform firingPoint;
    [SerializeField] GameObject bullet;

    void Start()
    {
        
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }

        if (Input.GetKey(KeyCode.A))
        {
            this.GetComponent<Rigidbody2D>().linearVelocityX = -moveSpeed;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            this.GetComponent<Rigidbody2D>().linearVelocityX = moveSpeed;
        }
        else
        {
            this.GetComponent<Rigidbody2D>().linearVelocityX = 0;
        }
    }

    void Shoot()
    {
        Bullet tempBullet = BulletPool.Instance.Pool.Get();
        tempBullet.SetSpeed();
        tempBullet.transform.position = firingPoint.transform.position;
    }

    public void GetHit()
    {
        lives--;
        UIandGameManager.Instance.playerLivesDirty = true;
    }
}
