using System;
using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    public event Action CollisionDetected;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<Land>(out _) || collision.gameObject.TryGetComponent<Bullet>(out _))
            CollisionDetected?.Invoke();
    }
}
