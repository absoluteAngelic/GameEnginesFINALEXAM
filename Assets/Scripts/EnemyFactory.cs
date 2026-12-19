using UnityEngine;

public class EnemyFactory : BaseFactory
{
    [SerializeField] int enemyCount;
    [SerializeField] float distanceBetweenEnemies;

    public override void Spawn(GameObject objToSpawn)
    {
        for (int i = 0; i < enemyCount; i++)
        {
            GameObject lastSpawnedEnemy = Instantiate(objToSpawn, this.gameObject.transform);
            lastSpawnedEnemy.transform.position += new Vector3(distanceBetweenEnemies * i, 0, 0);
        }
    }
}
