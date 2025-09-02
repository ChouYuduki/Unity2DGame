using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Camera camObj;    // MainCamera
    public Transform target;   // Player obj

    Vector2 startPos;
    float startZ;
    float DistanceFromTar => transform.position.z - target.position.z;

    float clippingPlane => (camObj.transform.position.z + (DistanceFromTar > 0 ? camObj.farClipPlane : camObj.nearClipPlane));

    Vector2 movePos => (Vector2)camObj.transform.position - startPos;
    float paraFacotr => Mathf.Abs(DistanceFromTar) / clippingPlane;

    

    void Start()
    {
        startPos = transform.position;
        startZ = transform.localPosition.z;
        
    }
    void Update()
    {
        Vector2 newPos = startPos + movePos * paraFacotr;
        transform.position = new Vector3(newPos.x, newPos.y, startZ);
    }
}
