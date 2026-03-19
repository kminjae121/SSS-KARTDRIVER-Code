using System.Collections;
using UnityEngine;

public class SheldCompo : MonoBehaviour
{
    [Header("SheldPrefabs")] 
    [SerializeField] private GameObject sheldPrefab;

    private Coroutine _sheldCoroutine;
    public bool isSheld { get; set; }
    
    public void SheldOn(float sheldTime)
    {
        if(isSheld)
            return;
        
        isSheld = true;
        
        _sheldCoroutine = StartCoroutine(PlayerSheld(sheldTime));
    }

    public void SheldOff()
    {
        isSheld = false;
        StopCoroutine(_sheldCoroutine); 
    }

    private IEnumerator PlayerSheld(float sheldTime)
    {
        sheldPrefab.SetActive(true);
        yield return new WaitForSeconds(sheldTime);
        sheldPrefab.SetActive(false);
        SheldOff();
    }
}
