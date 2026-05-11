using System.Threading.Tasks;
using UnityEngine;

namespace AI.Systems.Advisor
{
    public class LocalLLMAdvisor : IAIAdvisorService
    {
        private OllamaConnector connector;
        private PersonaPreset persona;

        public LocalLLMAdvisor(PersonaPreset persona, string modelName = "gemma2:2b")
        {
            this.persona = persona;
            this.connector = new OllamaConnector(modelName);
        }

        public string GetAdvisorName() => persona.personaName;

        public async Task<string> RequestFeedbackAsync(PromptContext context)
        {
            float startTime = Time.realtimeSinceStartup;
            
            // Generate the monolithic optimized prompt for the local model
            string fullPrompt = PromptBuilder.BuildOptimizedPrompt(persona, context);

            Debug.Log($"[LocalLLM] Requesting feedback for model... (Context Size: {fullPrompt.Length} chars)");
            
            // We use the fullPrompt as the user message for better context integration in small models
            // The system prompt can be a minimal identity anchor
            string systemPrompt = $"You are {persona.personaName}. {persona.coreIdentity}";
            
            string response = await connector.SendChatRequestAsync(systemPrompt, fullPrompt);
            
            float latency = Time.realtimeSinceStartup - startTime;
            
            // Optional: Link to Debug UI if it exists in the scene
            var debugUI = Object.FindAnyObjectByType<AI.DebugTools.AdvisorDebugUI>();
            if (debugUI != null) debugUI.UpdateDebugInfo(fullPrompt, response, latency);
            
            if (!string.IsNullOrEmpty(response))
            {
                Debug.Log($"<color=green>[LocalLLM]</color> Response in {latency:F2}s: {response}");
                return response;
            }
            
            return "No response from records.";
        }
    }
}
