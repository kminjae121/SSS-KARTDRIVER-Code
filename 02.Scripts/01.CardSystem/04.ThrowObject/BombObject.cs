using System.Collections;
using System.Linq;
using UnityEngine;

public class BombObject : MonoBehaviour
{
 
    private Rigidbody _rbCompo;
    [Header("Settings")]
    [SerializeField] private float _shootSpeed;

    [SerializeField] private float _shootTimeing;
    [SerializeField] private Vector3 _bombSize;
    private void Awake()
    {
        _rbCompo = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        _rbCompo.AddForce(transform.forward * _shootSpeed, ForceMode.Impulse);

        StartCoroutine(Bomb(_shootTimeing));    
    }

    private IEnumerator Bomb(float Time)
    {
        yield return new WaitForSeconds(Time);
        Collider[] Collider = Physics.OverlapBox(transform.position,_bombSize,Quaternion.identity);
        
        Collider.ToList().ForEach(Obj => print("맞음"));
    }
}