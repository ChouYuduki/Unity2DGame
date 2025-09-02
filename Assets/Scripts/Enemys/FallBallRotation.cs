using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallBallRotation : MonoBehaviour
{
    public float speed = 50.0f;
    public bool randomizeStartRotation;

    private void Update()
    {
        var rot = transform.localRotation.eulerAngles;
        rot.z += Time.deltaTime * speed;
        transform.localRotation = Quaternion.Euler(rot);
    }
}
