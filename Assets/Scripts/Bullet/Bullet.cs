using System;
using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private BulletMover _mover;

    private float _lifeTime = 2f;
    private Coroutine _lifeTimeCoroutine;

    public event Action<Bullet> BulletFlewAway;

    private void OnEnable()
    {
        if (_lifeTimeCoroutine != null)
            StopCoroutine(_lifeTimeCoroutine);

        _lifeTimeCoroutine = StartCoroutine(StartLifetime());
    }

    private void OnDisable()
    {
        if (_lifeTimeCoroutine != null)
        {
            StopCoroutine(_lifeTimeCoroutine);
            _lifeTimeCoroutine = null;
        }
    }

    private void Update()
    {
        _mover.MoveToDirection();
    }

    private IEnumerator StartLifetime()
    {
        var wait = new WaitForSeconds(_lifeTime);

        yield return wait;

        BulletFlewAway?.Invoke(this);
    }
}
