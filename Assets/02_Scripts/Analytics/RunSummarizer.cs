using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AI.Analytics
{
    [Serializable]
    public class RunSummaryData
    {
        public float Aggression;
        public int RoomsVisited;
        public float RecoveryRatio;
        public string DominantPlaystyle;
        public string NemesisID;
        public string FearTargetID;
        public List<string> Milestones = new List<string>();
        public List<string> EnemyStatsBrief = new List<string>();
    }

    public static class RunSummarizer
    {
        public static RunSummaryData CreateSummary(List<GameEvent> allEvents, PlayStats stats)
        {
            var data = new RunSummaryData
            {
                Aggression = stats.AggressionScore,
                RoomsVisited = stats.UniqueRoomsVisited,
                RecoveryRatio = stats.RecoveryDependence
            };

            // Nemesis & Fear from Tracker
            if (EnemyRelationshipTracker.Instance != null)
            {
                data.NemesisID = EnemyRelationshipTracker.Instance.GetNemesisID();
                data.FearTargetID = EnemyRelationshipTracker.Instance.GetFearTargetID();
                
                foreach (var enemy in EnemyRelationshipTracker.Instance.GetSummary())
                {
                    data.EnemyStatsBrief.Add($"{enemy.enemyID}: Kills={enemy.killCount}, Deaths={enemy.deathCountAgainst}, Fear={enemy.FearScore:F2}");
                }
            }

            data.DominantPlaystyle = stats.AggressionScore > 7 ? "Berserker" : "Tactician";

            data.Milestones = allEvents
                .Where(e => e.type == EventType.BossDefeated || e.type == EventType.PlayerDied || e.type == EventType.RoomCleared)
                .TakeLast(5)
                .Select(e => $"{e.description}")
                .ToList();

            return data;
        }

        public static string ToPromptText(RunSummaryData data)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("[Run Analysis]");
            sb.AppendLine($"- Style: {data.DominantPlaystyle}");
            sb.AppendLine($"- Nemesis: {data.NemesisID ?? "None"}");
            sb.AppendLine($"- Fear Target: {data.FearTargetID ?? "None"}");
            sb.AppendLine("- Enemy Relations: " + string.Join(" | ", data.EnemyStatsBrief.Take(3)));
            return sb.ToString();
        }
    }
}
