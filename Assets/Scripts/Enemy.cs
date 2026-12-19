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
        EnemyGroupManager.Instance.enemyList.Remove(this);
        UIandGameManager.Instance.score += 30;
        UIandGameManager.Instance.scoreDirty = true;
        Destroy(this.gameObject);
    }

    public void TakeDamage(int dmg)
    {
        this.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 0.5725f, 0.5725f);
        health -= dmg;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("SideBoundary"))
        {
            StartCoroutine(EnemyGroupManager.Instance.SideBoundaryHit());
        }

        if (collision.transform.CompareTag("Player"))
        {
            UIandGameManager.Instance.Lose();
        }
    }
}
