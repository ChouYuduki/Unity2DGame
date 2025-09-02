using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Weapon
{
    public Transform weaponTrans;
    public AbstractProjectile projectilePrefab;
    public float horizontalForce = 5.0f;
    public float verticalForce = 4.0f;
}
