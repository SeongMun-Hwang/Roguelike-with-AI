using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace AI.Analytics
{
    public class RunRecorder : MonoBehaviour
    {
        public static RunRecorder Instance { get; private set; }
        public float RunStartTime { get; private set; }
        
        private Queue<GameEvent> recentEvents = new Queue<GameEvent>();
        private List<GameEvent> allEvents = new List<GameEvent>();
        
        [SerializeField] private float minMoveDistance = 5f;
        private Vector3 lastRecordedPos;

        private void Awake()
        {
            if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); StartNewRun(); }
            else Destroy(gameObject);
        }

        public void StartNewRun()
        {
            RunStartTime = Time.time;
            recentEvents.Clear();
            allEvents.Clear();
        }

        private void OnEnable() => EventBus.OnEventTriggered += RecordEvent;
        private void OnDisable() => EventBus.OnEventTriggered -= RecordEvent;

        private void RecordEvent(GameEvent gameEvent)
        {
            allEvents.Add(gameEvent);
            recentEvents.Enqueue(gameEvent);
            if (recentEvents.Count > 50) recentEvents.Dequeue();
        }

        public List<GameEvent> GetAllEvents() => allEvents;
        public List<GameEvent> GetRecentEvents() => recentEvents.ToList();

        // Call this from a PlayerMovement script
        public void TrackMovement(Vector3 currentPos, string roomID)
        {
            if (Vector3.Distance(currentPos, lastRecordedPos) > minMoveDistance)
            {
                EventBus.Publish(new GameEvent(EventType.PlayerMovedArea, "Player moved significant distance", 0, 
                    new Dictionary<string, string> { { "RoomID", roomID } }));
                lastRecordedPos = currentPos;
            }
        }
    }
}
