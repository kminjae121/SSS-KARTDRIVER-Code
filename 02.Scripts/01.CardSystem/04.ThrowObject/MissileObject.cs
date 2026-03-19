using System;
using UnityEngine;

public class MissileObject : MonoBehaviour
{
    private Transform _targetObject;

    [SerializeField] private float speed;

    [SerializeField] private LayerMask _targetLayer;

    private void Start()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (((1 << other.gameObject.layer) & _targetLayer) != 0)
        {
            print("너 맞음");
        }
    }
}
