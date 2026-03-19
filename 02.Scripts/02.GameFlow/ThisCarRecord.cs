using System;
using System.Collections;
using System.Timers;
using KMJ._02.Scripts._00.Core;
using KMJ._02.Scripts._03.Event;
using UnityEngine;

public class ThisCarRecord : MonoBehaviour
{
    private float _currentTime;
    private bool _isRunning;

    private Coroutine _timerCoroutine;

    private int _currentlap;
    [SerializeField] private GameEventChannelSO gameStartEventChannel;

    private void Awake()
    {
        gameStartEventChannel.AddListener<GameStartEvent>(HandleStartRace);
    }

    private void HandleStartRace(GameStartEvent evt)
    {
        if (evt.isStart)
        {
            _isRunning = true;
            StartTimer();   
        }
    }
    
    public void EnterEndLine()
    {
        _currentlap += 1;
        
        if (_currentlap == 3)
        {
            StopCoroutine(_timerCoroutine);
            _isRunning = false;
        
            GameManager.Instance.RecordTime(_currentTime);   
        }
    }

    public void StartTimer()
    {
        _timerCoroutine = StartCoroutine(Timer());
    }

    private IEnumerator Timer()
    {
        while (_isRunning)
        {
            yield return new WaitForSeconds(0.1f);
            _currentTime += 0.1f;
        }
    }
}
