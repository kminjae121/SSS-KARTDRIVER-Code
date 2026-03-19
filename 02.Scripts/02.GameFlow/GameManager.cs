using System.Collections.Generic;
using System.Linq;
using KMJ._02.Scripts._00.Core;
using KMJ._02.Scripts._03.Event;
using UnityEditor;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private List<ThisCarRecord> _cars;

    private float[] _recordTime = new float[6];

    public static GameManager Instance;

    private int _recordSize = 0;

    [SerializeField] private GameEventChannelSO _startChannel;

    private void Awake()
    {
        Instance = this;
        _startChannel.AddListener<GameStartEvent>(HandleGameStart);        
    }

    private void HandleGameStart(GameStartEvent evt)
    {
        if (evt.isStart)
        {
            _recordTime.ToList().Clear();
        
            _recordSize = 0;
        }
    }


    public void RecordTime(float time)
    {
        if (_recordSize == 0)
        {
            GameFlow.Instance.StartEndCountdown();
        }
        
        _recordTime[_recordSize] = time;
        
        _recordSize++;
    }
}
