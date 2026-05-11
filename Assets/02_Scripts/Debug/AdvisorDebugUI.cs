using UnityEngine;
using TMPro;
using System.Text;

namespace AI.DebugTools
{
    public class AdvisorDebugUI : MonoBehaviour
    {
        public TextMeshProUGUI advisorDebugText;
        private string lastPrompt;
        private string lastResponse;
        private float lastLatency;

        private void OnEnable()
        {
            // Note: In a real scenario, we'd use an event or a direct reference from AdvisorManager
        }

        public void UpdateDebugInfo(string prompt, string response, float latency)
        {
            lastPrompt = prompt;
            lastResponse = response;
            lastLatency = latency;
            RefreshDisplay();
        }

        private void RefreshDisplay()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("<color=yellow>=== AI ADVISOR DEBUG ===</color>");
            sb.AppendLine($"<b>Latency:</b> {lastLatency:F2}s");
            sb.AppendLine($"<b>Last Response:</b> <color=green>\"{lastResponse}\"</color>");
            sb.AppendLine("\n<b>Raw Prompt Context:</b>");
            sb.AppendLine(lastPrompt);

            advisorDebugText.text = sb.ToString();
        }
    }
}
