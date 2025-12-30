using System.Collections;
using UnityEngine;

public class Atacker : MonoBehaviour
{
    [SerializeField] private Shooter _shooter;
    [SerializeField] private Transform _objectTransform;
    [SerializeField] private float _attackCooldown = 4f;
    [SerializeField] private bool _moveRight = true;

    private bool _canAttack = true;
    private Coroutine _atackingCoroutine;

    private void OnEnable()
    {
        _atackingCoroutine = StartCoroutine(AttackCooldown());
    }

    private void OnDisable()
    {
        StopCoroutine(AttackCooldown());

        if (_atackingCoroutine != null)
            StopCoroutine(_atackingCoroutine);
    }

    public void Attack()
    {
        if (_canAttack)
        {
            _shooter.Shoot(_objectTransform.right);

            if (_atackingCoroutine != null)
                _atackingCoroutine = StartCoroutine(AttackCooldown());
        }
    }

    private IEnumerator AttackCooldown()
    {
        _canAttack = false;
        yield return new WaitForSeconds(_attackCooldown);
        _canAttack = true;
    }
}
