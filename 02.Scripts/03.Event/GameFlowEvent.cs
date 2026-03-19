using KMJ._02.Scripts._00.Core;
using UnityEngine;

namespace KMJ._02.Scripts._03.Event
{
    public static class GameFlowEvent
    {
        public static GameStartEvent gameStartEvent = new GameStartEvent();
        public static GameEndEvent gameEndEvent = new GameEndEvent();
        public static GameCloseingEvnet gameCloseingEvnet = new GameCloseingEvnet();
    }

    public class GameStartEvent : GameEvent
    {
        public bool isStart;

        public GameStartEvent Initializer(bool isStart)
        {
            this.isStart = isStart;
            return this;
        }
        
    }

    public class GameEndEvent : GameEvent
    {
        public bool isEnd;

        public GameEndEvent Initializer(bool isStart)
        {
            this.isEnd = isStart;
            return this;
        }
    }

    public class GameCloseingEvnet : GameEvent
    {
        public bool isClose;

        public GameCloseingEvnet Initializer(bool isClose)
        {
            this.isClose = isClose; 
            return this;
        }
    }

}