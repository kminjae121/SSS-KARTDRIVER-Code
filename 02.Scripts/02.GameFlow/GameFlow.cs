using System;
using System.Collections;
using System.Linq;
using KMJ._02.Scripts._00.Core;
using KMJ._02.Scripts._03.Event;
using UnityEngine;

public class GameFlow : MonoBehaviour
{
    private bool _isGameStart = false;

    [SerializeField] private int waitTime;
    private int endCountdown = 0;

    private Coroutine _timerCoroutine;
    private Coroutine _endTimerCoroutine;

    public static GameFlow Instance;

    [SerializeField] private GameEventChannelSO _startChannel;
    [SerializeField] private GameEventChannelSO _endChannel;
    
    
    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        GameStart();
    }

    public void GameStart()
    {
        _isGameStart = true;
        
        endCountdown = 0;

        if (_timerCoroutine != null)
            StopCoroutine(_timerCoroutine);
        
        var startEvt = GameFlowEvent.gameStartEvent.Initializer(true);
        _startChannel.RaiseEvent(startEvt);
    }

    public void StartEndCountdown()
    {
        if (!_isGameStart) return; 

        _isGameStart = false;

        if (_endTimerCoroutine != null)
            StopCoroutine(_endTimerCoroutine);

        _endTimerCoroutine = StartCoroutine(EndTimer());
    }

    public bool GetGameEnd() => _isGameStart;
    
    private IEnumerator EndTimer()
    {
        endCountdown = 0;
        while (endCountdown < 10)
        {
            yield return new WaitForSeconds(1f);
            endCountdown++;
        }

        _isGameStart = false;
        
        var endEvent = GameFlowEvent.gameEndEvent.Initializer(true);
        _endChannel.RaiseEvent(endEvent);
    }
    
}