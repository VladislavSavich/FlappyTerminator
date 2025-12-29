using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private EnemyMover _enemyMover;
    [SerializeField] private Atacker _enemyAtacker;
    [SerializeField] private CollisionHandler _collisionHandler;

    public event Action<Enemy> Dead;

    private void OnEnable()
    {
        _collisionHandler.CollisionDetected += Die;
    }

    private void OnDisable()
    {
        _collisionHandler.CollisionDetected -= Die;
    }

    private void FixedUpdate()
    {
        _enemyMover.MoveToPoint();
        _enemyAtacker.Attack();
    }

    private void Die() => Dead?.Invoke(this);
}
