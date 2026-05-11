using UnityEngine;
using AI.Analytics;
using System.Collections.Generic;
using System.Linq;

namespace AI.Systems
{
    public class MockAdvisorSystem : MonoBehaviour
    {
        private void OnEnable() => EventBus.OnEventTriggered += OnEvent;
        private void OnDisable() => EventBus.OnEventTriggered -= OnEvent;

        private void OnEvent(GameEvent e)
        {
            // Rule-based feedback triggers
            if (e.type == AI.Analytics.EventType.RoomCleared)
            {
                GiveFeedback();
            }
            else if (e.type == AI.Analytics.EventType.PlayerDied)
            {
                Debug.Log("<color=red>[Advisor]</color> That was a pathetic end. Try dodging next time.");
            }
        }

        public void GiveFeedback()
        {
            var events = RunRecorder.Instance.GetAllEvents();
            var stats = PlayAnalyzer.Analyze(events);
            var summary = RunSummarizer.CreateSummary(events, stats);

            string feedback = "[Advisor] ";

            if (summary.FearTargetID != null)
            {
                feedback += $"I noticed you keep running away from {summary.FearTargetID}. Are you scared?";
            }
            else if (summary.Aggression > 8)
            {
                feedback += "You fight like a beast. Your aggression is commendable.";
            }
            else if (summary.RecoveryRatio > 1.0f)
            {
                feedback += "You rely on those potions far too much. Learn to avoid getting hit.";
            }
            else
            {
                feedback += "Keep moving. There's more to explore.";
            }

            Debug.Log("<color=yellow>[Advisor]</color> " + feedback);
        }
    }
}
