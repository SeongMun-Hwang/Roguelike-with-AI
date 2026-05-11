using UnityEngine;
using AI.Analytics;
using AI.Systems.Advisor;
using AI.UI;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace AI.Systems
{
    public class AdvisorManager : MonoBehaviour
    {
        public enum AdvisorType { RuleBased, LocalLLM }
        public AdvisorType advisorType = AdvisorType.RuleBased;
        public string ollamaModel = "gemma2:2b";

        public PersonaPreset currentPersona;
        private IAIAdvisorService advisorService;
        
        [SerializeField] private float minInterval = 20f;
        private float lastMessageTime;

        private void Start()
        {
            if (advisorType == AdvisorType.LocalLLM)
                advisorService = new LocalLLMAdvisor(currentPersona, ollamaModel);
            else
                advisorService = new RuleBasedAdvisor();
        }

        private void OnEnable() => EventBus.OnEventTriggered += OnEvent;
        private void OnDisable() => EventBus.OnEventTriggered -= OnEvent;

        private void OnEvent(GameEvent e)
        {
            // Triggers for feedback
            if (e.type == AI.Analytics.EventType.RoomCleared || 
                e.type == AI.Analytics.EventType.PlayerDied || 
                e.type == AI.Analytics.EventType.BossDefeated)
            {
                TriggerFeedback();
            }
        }

        private async void TriggerFeedback()
        {
            if (Time.time < lastMessageTime + minInterval) return;

            var allEvents = RunRecorder.Instance.GetAllEvents();
            var stats = PlayAnalyzer.Analyze(allEvents);
            var summary = RunSummarizer.CreateSummary(allEvents, stats);

            // Construct Context
            var compressed = RepeatedBehaviorCompressor.Compress(allEvents);
            PromptContext context = new PromptContext
            {
                personaPrompt = currentPersona.coreIdentity,
                snapshot = new PlayerSnapshot { hp = 100, maxHp = 100, hpPercent = 1f }, // Placeholder, should link to actual player health
                summary = summary,
                recentEvents = compressed.Skip(Mathf.Max(0, compressed.Count - 5)).ToList()
            };

            string feedback = await advisorService.RequestFeedbackAsync(context);
            
            if (!string.IsNullOrEmpty(feedback))
            {
                DialogueUI.Instance.ShowMessage(currentPersona.personaName, feedback, currentPersona.themeColor);
                lastMessageTime = Time.time;
            }
        }
    }

    public class RuleBasedAdvisor : IAIAdvisorService
    {
        public string GetAdvisorName() => "Rule-Based Advisor";

        public Task<string> RequestFeedbackAsync(PromptContext context)
        {
            string response = "";
            if (context.summary.FearTargetID != null)
                response = $"You're still shivering because of that {context.summary.FearTargetID}, aren't you?";
            else if (context.summary.Aggression > 8)
                response = "Blood everywhere... your aggression is something else.";
            else
                response = "Safe for now. Don't let your guard down.";

            return Task.FromResult(response);
        }
    }
}
