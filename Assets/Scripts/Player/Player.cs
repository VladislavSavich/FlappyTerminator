using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private PlayerMover _playerMover;
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private CollisionHandler _collisionHandler;
    [SerializeField] private Atacker _playerAtacker;

    public event Action GameOver;

    private void OnEnable()
    {
        _collisionHandler.CollisionDetected += PassAway;
    }

    private void OnDisable()
    {
        _collisionHandler.CollisionDetected -= PassAway;
    }

    private void Update()
    {
        _playerMover.Rotate();

        if (_inputReader.GetIsJump())
            _playerMover.Jump();

        if (_inputReader.GetIsShoot())
            _playerAtacker.Attack();
    }

    private void PassAway()
    {
        GameOver?.Invoke();
    }

    public void Reset()
    {
        _playerMover.Reset();
    }
}
