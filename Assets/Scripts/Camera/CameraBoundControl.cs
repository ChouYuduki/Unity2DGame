using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;


public class CameraBoundControl : MonoBehaviour
{
    [Header("Event Listen")]
    public VoidEventSO afterSceneLoadedEvent;

    private CinemachineConfiner2D confiner;

    private void Awake()
    {
        confiner = GetComponent<CinemachineConfiner2D>();
    }

    private void OnEnable()
    {
        afterSceneLoadedEvent.OnEventRaised += OnAfterSceneLoaded;
    }

    private void OnDisable()
    {
        afterSceneLoadedEvent.OnEventRaised -= OnAfterSceneLoaded;
    }

    private void GetMapBound()
    {
        var obj = GameObject.FindWithTag("Board");
        if(obj == null)
        {
            Debug.Log("Cannot find Bound!!!!");
            return;
        }
        confiner.m_BoundingShape2D = obj.GetComponent<Collider2D>();
        confiner.InvalidateCache();
    }

    void OnAfterSceneLoaded()
    {
        GetMapBound();
    }

}
