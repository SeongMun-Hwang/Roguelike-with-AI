using System.Collections.Generic;
using System.Text;
using System.Linq;
using AI.Analytics;

namespace AI.Systems.Advisor
{
    public static class PromptBuilder
    {
        public static string BuildOptimizedPrompt(PersonaPreset persona, PromptContext context)
        {
            StringBuilder sb = new StringBuilder();
            
            // 1. Core Identity & Personality
            sb.AppendLine("### IDENTITY ###");
            sb.AppendLine($"- Role: {persona.coreIdentity}");
            sb.AppendLine($"- Personality: {persona.personalitySummary}");
            sb.AppendLine($"- Tone: {persona.speechTone}");
            sb.AppendLine($"- Bias: Sarcasm({persona.sarcasm}), Empathy({persona.empathy}), Aggression({persona.aggressiveness}), Curiosity({persona.curiosity})");
            sb.AppendLine();

            // 2. Rules & Constraints
            sb.AppendLine("### RULES ###");
            sb.AppendLine($"- Speaking Rules: {persona.speakingRules}");
            sb.AppendLine($"- Forbidden: {persona.forbiddenBehaviors}");
            sb.AppendLine($"- Constraint: Max {persona.maxSentences} sentences. Be extremely concise.");
            if (!persona.allowQuestions) sb.AppendLine("- Rule: Never ask the player questions.");
            sb.AppendLine();

            // 3. Structured Gameplay Data
            sb.AppendLine("### GAME DATA (JSON) ###");
            sb.AppendLine("{");
            sb.AppendLine($"  \"player\": {{ \"hp_pct\": {context.snapshot.hpPercent:F2}, \"floor\": {context.snapshot.floor}, \"combat\": {context.snapshot.isInCombat.ToString().ToLower()} }},");
            sb.AppendLine($"  \"analysis\": {{ \"style\": \"{context.summary.DominantPlaystyle}\", \"aggression\": {context.summary.Aggression:F1} }},");
            
            if (persona.reactsToFear && !string.IsNullOrEmpty(context.summary.FearTargetID))
                sb.AppendLine($"  \"fear_target\": \"{context.summary.FearTargetID}\",");
            
            if (!string.IsNullOrEmpty(context.summary.NemesisID))
                sb.AppendLine($"  \"nemesis\": \"{context.summary.NemesisID}\",");

            var recent = context.recentEvents.TakeLast(5).Select(e => e.description).ToList();
            sb.AppendLine($"  \"recent_events\": [\"{string.Join("\", \"", recent)}\"]");
            sb.AppendLine("}");
            
            // 4. Few-shot Examples
            if (persona.exampleResponses != null && persona.exampleResponses.Count > 0)
            {
                sb.AppendLine("\n### EXAMPLES ###");
                foreach (var example in persona.exampleResponses)
                {
                    sb.AppendLine($"- \"{example}\"");
                }
            }

            sb.AppendLine("\n### TASK ###");
            sb.AppendLine("Provide a short reaction to the game data in character.");
            
            return sb.ToString();
        }
    }
}
