using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AI.Analytics
{
    public class PlayStats
    {
        public float AggressionScore; 
        public int UniqueRoomsVisited;
        public float RecoveryDependence;
        public int PanicHeals;
        public float LowHealthDuration;
        public float CombatFrequency;
    }

    public static class PlayAnalyzer
    {
        public static PlayStats Analyze(List<GameEvent> events)
        {
            PlayStats stats = new PlayStats();
            if (events == null || events.Count == 0) return stats;

            float totalRunTime = events.Last().runTime;

            // 1. Aggression & Combat Frequency
            int kills = events.Count(e => e.type == EventType.EnemyKilled);
            int combatEvents = events.Count(e => e.type == EventType.EnemyKilled || e.type == EventType.DamageTaken || e.type == EventType.SkillUsed);
            stats.CombatFrequency = totalRunTime > 0 ? combatEvents / (totalRunTime / 60f) : 0;
            
            // Aggression: Kills relative to damage taken frequency
            float damageFreq = events.Count(e => e.type == EventType.DamageTaken) / (totalRunTime / 60f + 0.1f);
            stats.AggressionScore = (kills / (damageFreq + 1f)) * (stats.CombatFrequency / 10f);

            // 2. Exploration (Distinct Rooms)
            stats.UniqueRoomsVisited = events
                .Where(e => e.type == EventType.RoomEntered)
                .Select(e => e.GetMetadata("RoomID"))
                .Where(id => !string.IsNullOrEmpty(id))
                .Distinct()
                .Count();

            // 3. Recovery & Panic
            var heals = events.Where(e => e.type == EventType.Healed).ToList();
            stats.RecoveryDependence = heals.Sum(h => h.value) / (events.Where(e => e.type == EventType.DamageTaken).Sum(d => d.value) + 1f);
            
            // Panic Heals
            stats.PanicHeals = heals.Count(h => {
                string hpPctStr = h.GetMetadata("HPPercent");
                return !string.IsNullOrEmpty(hpPctStr) && float.TryParse(hpPctStr, out float hpPct) && hpPct < 0.2f;
            });

            return stats;
        }
    }
}
