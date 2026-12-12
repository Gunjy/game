using System;
using UnityEngine;

public class PlayerBody : MonoBehaviour
{
    public Transform playerScrew;
    
    public Action collisionHandler;

    private Rigidbody _playerPhysics;
    

    void Start()
    {
        _playerPhysics = GetComponent<Rigidbody>();
        _playerPhysics.freezeRotation = true;
    }
    private void OnCollisionEnter()
    {
        collisionHandler.Invoke();
    }
}
