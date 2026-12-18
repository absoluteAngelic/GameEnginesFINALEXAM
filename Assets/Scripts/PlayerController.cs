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
        Instantiate(bullet, firingPoint);
    }

    public void GetHit()
    {
        lives--;
        UIandGameManager.Instance.playerLivesDirty = true;
    }
}
