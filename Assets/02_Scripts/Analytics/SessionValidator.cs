using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace AI.Analytics
{
    public static class SessionValidator
    {
        public static string GenerateReport(List<GameEvent> events, RunSummaryData summary)
        {
            float totalEvents = events.Count;
            float semanticEvents = events.Count(e => e.type != EventType.PlayerMovedArea);
            
            float aggressionConfidence = Mathf.Clamp01(events.Count(e => e.type == EventType.CombatStarted) / 5f);
            float fearConfidence = Mathf.Clamp01(events.Count(e => e.type == EventType.PanicEscape || e.type == EventType.Healed) / 10f);

            return $"=== SESSION VALIDATION REPORT ===\n" +
                   $"- Total Events: {totalEvents}\n" +
                   $"- Semantic Density: {(semanticEvents / totalEvents):P1}\n" +
                   $"- Aggression Confidence: {aggressionConfidence:P1}\n" +
                   $"- Fear Detection Confidence: {fearConfidence:P1}\n" +
                   $"- Dominant Style: {summary.DominantPlaystyle}\n" +
                   $"- Most Feared: {summary.FearTargetID ?? "None"}";
        }
    }
}
