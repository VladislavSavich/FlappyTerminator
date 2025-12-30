using UnityEngine;

[RequireComponent(typeof(BulletMover))]
public class Shooter : MonoBehaviour
{
    [SerializeField] private BulletSpawner _spawner;
    [SerializeField] private float _offset = 1f;

    private Vector2 _firePoint;

    public void Shoot(Vector2 direction)
    {
        _firePoint = new Vector2(transform.position.x + _offset, transform.position.y);

        Bullet bullet = _spawner.SpawnObject(_firePoint);

        if (bullet != null)
        {
            if (bullet.TryGetComponent<BulletMover>(out BulletMover mover))
                mover.SetDirection(direction);
        }
    }
}
