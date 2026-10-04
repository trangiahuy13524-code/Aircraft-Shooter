using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    private const int DEFAULT_MAX_RETAINED_SIZE = 32;
    [SerializeField, Min(1)] private int maxRetainedSizePerPrefab = DEFAULT_MAX_RETAINED_SIZE;

    private readonly Dictionary<Poolable, Queue<Poolable>> availableObjects =
        new Dictionary<Poolable, Queue<Poolable>>();

    public static ObjectPool Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public T Spawn<T>(T prefab, Vector3 position, Quaternion rotation, ObjectTag tag, Ship orgShip) where T : Poolable
    {
        prefab.gameObject.SetActive(false);
        Queue<Poolable> prefabPool = GetOrCreatePool(prefab);
        TryGetPoolableInQueue(prefabPool, out Poolable poolable);
        if (poolable == null)
        {
            poolable = CreatePoolable(prefab);
        }
        prefab.gameObject.SetActive(true);

        poolable.objectTag = tag;
        poolable.orgShip = orgShip;
        poolable.transform.SetParent(null);
        poolable.transform.SetPositionAndRotation(position, rotation);
        poolable.inPool = false;
        poolable.PrepareForSpawn();
        poolable.gameObject.SetActive(true);

        return (T)poolable;
    }

    void TryGetPoolableInQueue(Queue<Poolable> prefabPool, out Poolable poolable)
    {
        poolable = null;
        while (prefabPool.Count > 0)
        {
            poolable = prefabPool.Dequeue();
            if (poolable != null)
            {
                return;
            }
        }
    }

    public void Release(Poolable poolable)
    {
        if (poolable.inPool)
            return;

        //Debug.Log(poolable);
        Poolable prefab = poolable.Prefab;
        Queue<Poolable> prefabPool = availableObjects[prefab];

        poolable.inPool = true;
        poolable.PrepareForPool();
        poolable.gameObject.SetActive(false);
        poolable.transform.SetParent(transform);

        if (prefabPool.Count < maxRetainedSizePerPrefab)
        {
            prefabPool.Enqueue(poolable);
            return;
        }

        Destroy(poolable.gameObject);
    }

    private Queue<Poolable> GetOrCreatePool<T>(T prefab) where T : Poolable
    {
        if (availableObjects.TryGetValue(prefab, out Queue<Poolable> prefabPool))
        {
            return prefabPool;
        }

        prefabPool = new Queue<Poolable>();
        availableObjects.Add(prefab, prefabPool);

        return prefabPool;
    }

    private Poolable CreatePoolable<T>(T prefab) where T : Poolable
    {
        Poolable poolable = Instantiate(prefab, transform);
        poolable.AssignPool(this);
        poolable.Prefab = prefab;

        return poolable;
    }
}
