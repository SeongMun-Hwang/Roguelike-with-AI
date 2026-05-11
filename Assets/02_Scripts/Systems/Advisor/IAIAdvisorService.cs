using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using AI.Analytics;
using UnityEngine;

namespace AI.Systems.Advisor
{
    public interface IAIAdvisorService
    {
        string GetAdvisorName();
        Task<string> RequestFeedbackAsync(PromptContext context);
    }

    [Serializable]
    public class PromptContext
    {
        public string personaPrompt;
        public PlayerSnapshot snapshot;
        public RunSummaryData summary;
        public List<GameEvent> recentEvents;

        [Serializable]
        private class JsonDataWrapper
        {
            public string role;
            public PlayerSnapshot status;
            public AnalysisData analysis;
            public List<string> recent_logs;
        }

        [Serializable]
        private class AnalysisData
        {
            public string style;
            public float aggression;
            public string fear_target;
            public string nemesis;
        }
        
        public string ToJsonPrompt()
        {
            var data = new JsonDataWrapper {
                role = personaPrompt,
                status = snapshot,
                analysis = new AnalysisData {
                    style = summary.DominantPlaystyle,
                    aggression = summary.Aggression,
                    fear_target = summary.FearTargetID,
                    nemesis = summary.NemesisID
                },
                recent_logs = recentEvents.Select(e => e.description).ToList()
            };
            return JsonUtility.ToJson(data);
        }
    }
}
