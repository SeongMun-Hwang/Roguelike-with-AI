using UnityEngine;
using TMPro;
using AI.Analytics;
using System.Text;
using System.Linq;

namespace AI.DebugTools
{
    public class DebugViewerUI : MonoBehaviour
    {
        public TextMeshProUGUI debugText;
        public float updateInterval = 0.5f;
        private float nextUpdateTime;

        private void Update()
        {
            if (Time.time > nextUpdateTime)
            {
                UpdateDisplay();
                nextUpdateTime = Time.time + updateInterval;
            }
        }

        private void UpdateDisplay()
        {
            if (RunRecorder.Instance == null) return;

            var allEvents = RunRecorder.Instance.GetAllEvents();
            var stats = PlayAnalyzer.Analyze(allEvents);
            var summary = RunSummarizer.CreateSummary(allEvents, stats);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("<color=yellow>=== ANALYTICS DEBUG VIEWER ===</color>");
            sb.AppendLine($"<b>Aggression:</b> {summary.Aggression:F2}");
            sb.AppendLine($"<b>Recovery Ratio:</b> {summary.RecoveryRatio:F2}");
            sb.AppendLine($"<b>Rooms Visited:</b> {summary.RoomsVisited}");
            sb.AppendLine($"<b>Dominant Style:</b> {summary.DominantPlaystyle}");
            sb.AppendLine($"<b>Fear Target:</b> {summary.FearTargetID ?? "None"}");
            sb.AppendLine($"<b>Nemesis:</b> {summary.NemesisID ?? "None"}");
            
            sb.AppendLine("\n<color=cyan><b>Enemy Relations:</b></color>");
            foreach (var relation in summary.EnemyStatsBrief.Take(3))
            {
                sb.AppendLine($"- {relation}");
            }

            sb.AppendLine("\n<color=orange><b>Recent Semantic Events:</b></color>");
            var recent = allEvents.TakeLast(5);
            foreach (var e in recent)
            {
                sb.AppendLine($"[{e.runTime:F1}s] {e.type}");
            }

            debugText.text = sb.ToString();
        }
    }
}
