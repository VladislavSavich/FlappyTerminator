using UnityEngine;

public class Shooter : MonoBehaviour
{
    [SerializeField] private BulletSpawner _spawner;
    [SerializeField] private Transform _objectTransform;
    [SerializeField] private bool _moveRight = true;
    [SerializeField] private float _offset = 1f;

    private Vector2 _firePoint;

    public void Shoot()
    {
        _firePoint = new Vector2(transform.position.x + _offset, transform.position.y);

        Bullet bullet = _spawner.SpawnObject(_firePoint);

        Vector2 direction = (_moveRight ? _objectTransform.right : Vector2.left);

        if (bullet != null)
        {
            BulletMover mover = bullet.GetComponent<BulletMover>();
            mover.SetDirection(direction);
        }
    }
}
