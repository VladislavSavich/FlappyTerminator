using UnityEngine;
using UnityEngine.Pool;

public class BulletSpawner : MonoBehaviour
{
    [SerializeField] private Bullet _prefab;
    [SerializeField] private int _poolCapacity = 8;
    [SerializeField] private int _poolMaxSize = 8;

    private ObjectPool<Bullet> Pool;

    private void Awake()
    {
        Pool = new ObjectPool<Bullet>(
        createFunc: () => Instantiate(_prefab),
        actionOnGet: (bullet) => ActionOnGet(bullet),
        actionOnRelease: (bullet) => bullet.gameObject.SetActive(false),
        actionOnDestroy: (bullet) => Destroy(bullet),
        collectionCheck: true,
        defaultCapacity: _poolCapacity,
        maxSize: _poolMaxSize);
    }

    private void ActionOnGet(Bullet bullet)
    {
        bullet.gameObject.SetActive(true);
        bullet.BulletFlewAway += ReleaseObject;
    }

    private void ReleaseObject(Bullet bullet)
    {
        bullet.BulletFlewAway -= ReleaseObject;
        Pool.Release(bullet);
    }

    public Bullet SpawnObject(Vector2 position)
    {
        if (Pool.CountActive < _poolMaxSize)
        {
            Bullet bullet = Pool.Get();
            bullet.transform.position = position;
            return bullet;
        }

        return null;
    }
}
