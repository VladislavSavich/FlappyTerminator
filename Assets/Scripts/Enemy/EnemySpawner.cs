using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Enemy _enemyPrefab;
    [SerializeField] private ScoreCounter _scoreCounter;
    [SerializeField] private int _poolCapacity = 2;
    [SerializeField] private int _poolMaxSize = 2;
    [SerializeField] private float _respawnTime = 2f;
    [SerializeField] private float _spawnPointX = 3.1f;
    [SerializeField] private float _maxSpawnPointY = 6;
    [SerializeField] private float _minSpawnPointY = -4;
    [SerializeField] private Transform _object;

    private ObjectPool<Enemy> Pool;
    private List<Enemy> _activeEnemies;
    private Coroutine _respawnCoroutine;

    private void Awake()
    {
        Pool = new ObjectPool<Enemy>(
        createFunc: () => Instantiate(_enemyPrefab),
        actionOnGet: (enemy) => ActionOnGet(enemy),
        actionOnRelease: (enemy) => ActionOnRelease(enemy),
        actionOnDestroy: (enemy) => Destroy(enemy),
        collectionCheck: true,
        defaultCapacity: _poolCapacity,
        maxSize: _poolMaxSize);

        _activeEnemies = new List<Enemy>();
    }

    private void ActionOnGet(Enemy enemy)
    {
        enemy.gameObject.SetActive(true);
        enemy.Dead += ReleaseObject;
    }

    private void ActionOnRelease(Enemy enemy)
    {
        enemy.gameObject.SetActive(false);
        enemy.Dead -= ReleaseObject;
        _activeEnemies.Remove(enemy);
    }

    private void Start()
    {
        for (int i = 0; i < _poolCapacity; i++)
        {
            SpawnObject();
        }

        _respawnCoroutine = StartCoroutine(RespawnEnemy());
    }

    private void ReleaseObject(Enemy enemy)
    {
        Pool.Release(enemy);
        _scoreCounter.Add();
    }

    private IEnumerator RespawnEnemy()
    {
        while (enabled)
        {
            yield return new WaitForSeconds(_respawnTime);

            SpawnObject();
        }
    }

    private void SpawnObject()
    {
        if (Pool.CountActive < _poolMaxSize)
        {
            Enemy enemy = Pool.Get();
            _activeEnemies.Add(enemy);
            enemy.transform.SetParent(_object);

            enemy.transform.localPosition = GenerateRandomPosition();
            enemy.transform.localRotation = Quaternion.identity;
        }
    }

    private Vector2 GenerateRandomPosition()
    {
        float y = Random.Range(_minSpawnPointY, _maxSpawnPointY);

        return new Vector2(_spawnPointX, y);
    }

    private void ReleaseAllActiveObjects()
    {
        if (_respawnCoroutine != null)
        {
            StopCoroutine(_respawnCoroutine);
            _respawnCoroutine = null;
        }

        for (int i = 0; i < _activeEnemies.Count; i++)
        {
            Enemy enemy = _activeEnemies[i];

            if (enemy != null && enemy.gameObject.activeSelf)
            {
                Pool.Release(enemy);
            }
        }
    }

    public void Reset()
    {
        ReleaseAllActiveObjects();
        _scoreCounter.Reset();

        for (int i = 0; i < _poolCapacity; i++)
        {
            SpawnObject();
        }

        _respawnCoroutine = StartCoroutine(RespawnEnemy());
    }
}
