using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGroupManager : Singleton<EnemyGroupManager>
{
    public List<Enemy> enemyList = new List<Enemy>();
    [SerializeField] float moveSpeed;
    [SerializeField] float distanceToNextRow;
    bool movingLeft = true;
    [SerializeField] float sideBoundaryHitCooldown;
    bool sideBoundaryHitReady = true;

    [SerializeField] int startDelay;
    float startTimer;
    bool didFirstCall;

    void Start()
    {
        DownAndSwapDirection();
    }

    private void Update()
    {
        startTimer += Time.deltaTime;

        if (startTimer >= startDelay && !didFirstCall)
        {
            didFirstCall = true;
            DownAndSwapDirection();
        }
    }

    public IEnumerator SideBoundaryHit()
    {
        if (sideBoundaryHitReady)
        {
            sideBoundaryHitReady = false;

            DownAndSwapDirection();

            yield return new WaitForSeconds(sideBoundaryHitCooldown);

            sideBoundaryHitReady = true;
        }
    }

    void DownAndSwapDirection()
    {
        Debug.Log("downandswapdirection");
        Debug.Log(enemyList.Count);

        movingLeft = !movingLeft;

        foreach (Enemy enemy in enemyList)
        {
            enemy.transform.position += new Vector3(0, -distanceToNextRow, 0);

            if (movingLeft)
            {
                enemy.GetComponent<Rigidbody2D>().linearVelocityX = -moveSpeed;
            }
            else
            {
                enemy.GetComponent<Rigidbody2D>().linearVelocityX = moveSpeed;
            }
        }
    }
}
