using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]
public class EnemyMover : MonoBehaviour
{
    [SerializeField] private Vector2[] _patrolPoints;
    [SerializeField] private float _speed;

    private int _pointIndex = 0;
    private Vector2 _currentPoint;
    private Rigidbody2D _rigidbody;
    private Collider2D _collider;

    public float DirectionY { get; private set; }

    private void Start()
    {
        _currentPoint = _patrolPoints[_pointIndex];
    }

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _collider = GetComponent<CapsuleCollider2D>();
    }

    public void MoveToPoint()
    {
        DirectionY = Mathf.Sign(_currentPoint.y - transform.localPosition.y);
        _rigidbody.velocity = new Vector2(_rigidbody.velocity.x, DirectionY * _speed);

        if (Mathf.Abs(transform.localPosition.y - _currentPoint.y) < 0.1f)
        {
            _pointIndex = (_pointIndex == 1) ? 0 : 1;
            _currentPoint = _patrolPoints[_pointIndex];
        }
    }
}
