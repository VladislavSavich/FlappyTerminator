using System.Collections;
using UnityEngine;

public class Atacker : MonoBehaviour
{
    [SerializeField] private Shooter _shooter;
    [SerializeField] private float _attackCooldown = 4f;

    private bool _canAttack = true;
    private Coroutine _atackingCoroutine;

    private void OnEnable()
    {
        _atackingCoroutine = StartCoroutine(AttackCooldown());
    }

    private void OnDisable()
    {
        StopCoroutine(AttackCooldown());
        _atackingCoroutine = null;
    }

    public void Attack()
    {
        if (_canAttack)
        {
            _shooter.Shoot();
            StartCoroutine(AttackCooldown());
        }
    }

    private IEnumerator AttackCooldown()
    {
        _canAttack = false;
        yield return new WaitForSeconds(_attackCooldown);
        _canAttack = true;
    }
}
