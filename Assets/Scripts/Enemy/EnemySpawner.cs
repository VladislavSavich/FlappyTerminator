using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;

public class EnemySpawner : Spawner<Enemy>
{
    [SerializeField] private ScoreCounter _scoreCounter;
    [SerializeField] private float _spawnPointX = 3.1f;
    [SerializeField] private float _maxSpawnPointY = 6;
    [SerializeField] private float _minSpawnPointY = -4;
    [SerializeField] private Transform _object;

    private WaitForSeconds _respawnTime = new WaitForSeconds(2);
    private List<Enemy> _activeEnemies;
    private Coroutine _respawnCoroutine;

    protected override void ActionOnGet(Enemy enemy)
    {
        enemy.gameObject.SetActive(true);
        enemy.Dead += ReleaseObject;
    }

    protected override void ActionOnRelease(Enemy enemy)
    {
        enemy.gameObject.SetActive(false);
        enemy.Dead -= ReleaseObject;
        _activeEnemies.Remove(enemy);
    }

    private void Start()
    {
        _activeEnemies = new List<Enemy>();

        for (int i = 0; i < PoolCapacity; i++)
        {
            SpawnObject();
        }

        _respawnCoroutine = StartCoroutine(SpawnEnemyRoutine());
    }

    protected override void ReleaseObject(Enemy enemy)
    {
        Pool.Release(enemy);
        _scoreCounter.Add();
    }

    private IEnumerator SpawnEnemyRoutine()
    {
        while (enabled)
        {
            yield return _respawnTime;

            SpawnObject();
        }
    }

    private void SpawnObject()
    {
        if (Pool.CountActive < PoolMaxSize)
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

        for (int i = 0; i < PoolCapacity; i++)
        {
            SpawnObject();
        }

        _respawnCoroutine = StartCoroutine(SpawnEnemyRoutine());
    }
}
