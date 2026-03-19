using System;
using System.Collections;
using System.Linq;
using UnityEngine;

public class shelObject : MonoBehaviour
{
 
    private Rigidbody _rbCompo;
    [Header("Settings")]
    [SerializeField] private float _shootSpeed;

    [SerializeField] private float _shootTimeing;
    [SerializeField] private Vector3 _bombSize;

    [SerializeField] private LayerMask _whatIsEnemy;    
    [SerializeField] private LayerMask _detectedObjects;    
    private void Awake()
    {
        _rbCompo = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        _rbCompo.AddForce(transform.forward * _shootSpeed, ForceMode.Impulse);
    }

    private void OnCollisionEnter(Collision other)
    {
        if (((1 << other.gameObject.layer) & _whatIsEnemy) != 0)
        {
            print("맞음");
            gameObject.SetActive(false);
        }
        else if(((1 << other.gameObject.layer) & _detectedObjects) != 0)
        {
            
            Vector3 inDirection = _rbCompo.linearVelocity;
            Vector3 normal = other.contacts[0].normal;
            Vector3 reflectDir = Vector3.Reflect(inDirection, normal);

            _rbCompo.linearVelocity = reflectDir.normalized * _shootSpeed;
        }
    }
}
