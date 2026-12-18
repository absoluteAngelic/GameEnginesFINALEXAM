using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] int health;

    private void Awake()
    {
        EnemyGroupManager.Instance.enemyList.Add(this);
    }

    void Start()
    {
        
    }

    void Update()
    {
        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(this.gameObject);
    }

    public void TakeDamage(int dmg)
    {
        this.gameObject.GetComponent<SpriteRenderer>().color = new Color(255, 146, 146);
        health -= dmg;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("SideBoundary"))
        {
            StartCoroutine(EnemyGroupManager.Instance.SideBoundaryHit());
        }
    }
}
