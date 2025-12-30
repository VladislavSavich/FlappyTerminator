using UnityEngine;

public class InputReader : MonoBehaviour
{
    private const KeyCode JumpKey = KeyCode.Space;
    private const KeyCode ShootKey = KeyCode.F;

    private bool _isJump;
    private bool _isShoot;

    private void Update()
    {
        if (Input.GetKeyDown(JumpKey))
            _isJump = true;

        if (Input.GetKeyDown(ShootKey))
            _isShoot = true;
    }

    public bool GetIsJump() 
    { 
        return GetBoolAsTrigger(ref _isJump);
    }
    public bool GetIsShoot() 
    {
        return GetBoolAsTrigger(ref _isShoot);
    }

    private bool GetBoolAsTrigger(ref bool value)
    {
        bool localValue = value;
        value = false;
        return localValue;
    }
}
