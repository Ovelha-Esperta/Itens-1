using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpPool : ObjectPooling
{
    public static PowerUpPool _powerUp;

    protected override void Awake()
    {
        _powerUp = this;

    }
}
