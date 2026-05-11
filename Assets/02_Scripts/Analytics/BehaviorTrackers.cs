using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace AI.Analytics
{
    public class EnemyRelationshipTracker : MonoBehaviour
    {
        public static EnemyRelationshipTracker Instance { get; private set; }
        private Dictionary<string, EnemyIndividualStats> enemyStats = new Dictionary<string, EnemyIndividualStats>();

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        private void OnEnable() => EventBus.OnEventTriggered += OnEvent;
        private void OnDisable() => EventBus.OnEventTriggered -= OnEvent;

        private void OnEvent(GameEvent e)
        {
            string id = e.GetMetadata("EnemyID");
            if (string.IsNullOrEmpty(id)) return;

            if (!enemyStats.ContainsKey(id)) enemyStats[id] = new EnemyIndividualStats { enemyID = id };
            var stats = enemyStats[id];

            switch (e.type)
            {
                case EventType.EnemyKilled: stats.killCount++; break;
                case EventType.PlayerDied: stats.deathCountAgainst++; break;
                case EventType.EnemyEncountered: stats.encounterCount++; break;
                case EventType.DamageTaken: stats.totalDamageTaken += e.value; break;
                case EventType.Healed: stats.healCountDuringEncounter++; break;
                case EventType.DodgedAttack: stats.dodgeCountDuringEncounter++; break;
                case EventType.PanicEscape: stats.panicEscapeCount++; break;
                case EventType.CombatEnded: stats.combatEscapeCount++; break;
            }
        }

        public List<EnemyIndividualStats> GetSummary() => enemyStats.Values.ToList();
        
        public string GetNemesisID() => enemyStats.OrderByDescending(s => s.Value.deathCountAgainst).FirstOrDefault().Key;
        public string GetFearTargetID() => enemyStats.OrderByDescending(s => s.Value.FearScore).FirstOrDefault().Key;
    }

    public static class RepeatedBehaviorCompressor
    {
        public static List<GameEvent> Compress(List<GameEvent> events)
        {
            if (events.Count < 5) return events;

            List<GameEvent> compressed = new List<GameEvent>();
            Dictionary<string, int> actionCounts = new Dictionary<string, int>();

            for (int i = 0; i < events.Count; i++)
            {
                var e = events[i];
                if (e.type == AI.Analytics.EventType.SkillUsed)
                {
                    string skill = e.GetMetadata("SkillID") ?? "Unknown";
                    actionCounts[skill] = actionCounts.GetValueOrDefault(skill) + 1;
                    
                    if (actionCounts[skill] == 3) // Group every 3 repeated skills
                    {
                        compressed.Add(new GameEvent(AI.Analytics.EventType.RepeatedAction, $"Player repeatedly used {skill} magic"));
                    }
                    else if (actionCounts[skill] < 3)
                    {
                        compressed.Add(e);
                    }
                }
                else
                {
                    compressed.Add(e);
                }
            }
            return compressed;
        }
    }
}
