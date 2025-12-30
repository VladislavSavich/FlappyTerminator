using UnityEngine;

public class PlayerTracker : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private float _offset;

    private Vector3 _position;

    private void Start()
    {
        _position = transform.position;
    }

    private void LateUpdate()
    {
        _position.x = _player.transform.position.x + _offset;
        transform.position = _position;
    }
}
