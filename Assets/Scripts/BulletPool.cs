using UnityEngine;
using UnityEngine.Pool;

public class BulletPool : Singleton<BulletPool>
{
    public int maxPoolSize;
    public int stackDefaultCapacity;
    public GameObject bulletPrefab;

    private IObjectPool<Bullet> _pool;
    public IObjectPool<Bullet> Pool
    {
        get
        {
            if (_pool == null)
            {
                _pool = new ObjectPool<Bullet>(CreatePooledItem, OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, true, stackDefaultCapacity, maxPoolSize);
            }

            return _pool;
        }
    }

    private Bullet CreatePooledItem()
    {
        Bullet spawnedBullet = Instantiate(bulletPrefab).GetComponent<Bullet>();
        spawnedBullet.Pool = this.Pool;
        return spawnedBullet;
    }

    void OnReturnedToPool(Bullet _bullet)
    {
        _bullet.gameObject.SetActive(false);
    }

    void OnTakeFromPool(Bullet _bullet)
    {
        _bullet.gameObject.SetActive(true);
    }

    void OnDestroyPoolObject(Bullet _bullet)
    {
        Destroy(_bullet.gameObject);
    }

}
