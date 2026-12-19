using UnityEngine;

public abstract class BaseFactory : MonoBehaviour
{
    [SerializeField] GameObject objToSpawn;

    void Start()
    {
        Spawn(objToSpawn);
    }

    public abstract void Spawn(GameObject objToSpawn);
}
