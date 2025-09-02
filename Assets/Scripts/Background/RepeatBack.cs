using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RepeatBack : MonoBehaviour
{
    private Transform _cameraPos;
    private Vector3 _lastCamPos;  // record last time where camera is
    private float textureSizeX;

    [SerializeField] private Vector2 moveFactor;

    void Start()
    {
        _cameraPos = Camera.main.transform;
        _lastCamPos = _cameraPos.position;
        Sprite sprite = this.GetComponent<SpriteRenderer>().sprite;
        textureSizeX = sprite.texture.width / sprite.pixelsPerUnit;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 deltaMovement = _cameraPos.position - _lastCamPos;
        transform.position = transform.position + 
            new Vector3(deltaMovement.x * moveFactor.x, deltaMovement.y * moveFactor.y);
        _lastCamPos = _cameraPos.position;

        if(_cameraPos.position.x - transform.position.x >= textureSizeX)
        {
            Vector3 newPosition = transform.position;
            newPosition.x = _cameraPos.position.x;
            //newPosition.y = _cameraPos.position.y; 
            transform.position = newPosition;
        }

    }
}
