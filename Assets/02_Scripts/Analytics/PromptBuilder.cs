using System.Text;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AI.Analytics
{
    public static class PromptBuilder
    {
        public static string Build(
            string systemPrompt, 
            PlayerSnapshot snapshot, 
            RunSummaryData summary, 
            List<GameEvent> recentEvents)
        {
            StringBuilder sb = new StringBuilder();

            // 1. System Prompt (The Persona)
            sb.AppendLine("### ROLE ###");
            sb.AppendLine(systemPrompt);
            sb.AppendLine();

            // 2. Current Status (Snapshot)
            sb.AppendLine("### CURRENT STATUS ###");
            sb.AppendLine($"- HP: {snapshot.hp}/{snapshot.maxHp} ({snapshot.hpPercent:P0})");
            sb.AppendLine($"- Floor: {snapshot.floor} ({snapshot.currentRoom})");
            sb.AppendLine($"- Weapon: {snapshot.weapon}");
            sb.AppendLine($"- Gold: {snapshot.gold}");
            sb.AppendLine($"- Enemies Nearby: {snapshot.nearbyEnemies}");
            sb.AppendLine();

            // 3. Overall Performance (Summary)
            sb.AppendLine(RunSummarizer.ToPromptText(summary));
            sb.AppendLine();

            // 4. Very Recent Context
            sb.AppendLine("### RECENT LOGS ###");
            var logs = recentEvents.Skip(Mathf.Max(0, recentEvents.Count - 10)).ToList();
            foreach (var e in logs) // Last 10 events for immediate context
            {
                sb.AppendLine($"[{e.runTime:F1}s] {e.description}");
            }

            sb.AppendLine("\n### INSTRUCTION ###");
            sb.AppendLine("Based on the data above, give a short advice or comment to the player in your persona.");

            return sb.ToString();
        }
    }
}
