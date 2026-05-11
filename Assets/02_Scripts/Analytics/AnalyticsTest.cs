using UnityEngine;
using AI.Analytics;
using System.Collections.Generic;

namespace AI.Analytics.Tests
{
    public class AnalyticsTest : MonoBehaviour
    {
        [ContextMenu("Simulate Behavioral Run")]
        public void SimulateBehavioralRun()
        {
            // Setup Trackers if not exists
            if (RunRecorder.Instance == null) new GameObject("RunRecorder").AddComponent<RunRecorder>();
            if (EnemyRelationshipTracker.Instance == null) new GameObject("EnemyTracker").AddComponent<EnemyRelationshipTracker>();

            RunRecorder.Instance.StartNewRun();

            // 1. Simulate "Spiders" Nemesis & Fear
            string enemy = "Spider_Stalker";
            for(int i=0; i<3; i++) {
                EventBus.Publish(new GameEvent(AI.Analytics.EventType.EnemyEncountered, "Met a Spider", 0, new Dictionary<string, string>{{ "EnemyID", enemy }}));
                EventBus.Publish(new GameEvent(AI.Analytics.EventType.DamageTaken, "Bitten by Spider", 10, new Dictionary<string, string>{{ "EnemyID", enemy }}));
                EventBus.Publish(new GameEvent(AI.Analytics.EventType.Healed, "Panic Potion", 15, new Dictionary<string, string>{{ "EnemyID", enemy }, {"HPPercent", "0.1"}}));
                EventBus.Publish(new GameEvent(AI.Analytics.EventType.PanicEscape, "Ran away from Spider", 0, new Dictionary<string, string>{{ "EnemyID", enemy }}));
            }
            EventBus.Publish(new GameEvent(AI.Analytics.EventType.PlayerDied, "Killed by Spider", 0, new Dictionary<string, string>{{ "EnemyID", enemy }}));

            // 2. Simulate Repetitive Behavior
            for(int i=0; i<5; i++) {
                EventBus.Publish(new GameEvent(AI.Analytics.EventType.SkillUsed, "Cast Fireball", 0, new Dictionary<string, string>{{ "SkillID", "Fireball" }}));
            }

            // 3. Compress & Build Prompt
            var allEvents = RunRecorder.Instance.GetAllEvents();
            var compressedEvents = RepeatedBehaviorCompressor.Compress(allEvents);
            var stats = PlayAnalyzer.Analyze(allEvents);
            var summaryData = RunSummarizer.CreateSummary(allEvents, stats);

            PlayerSnapshot snapshot = new PlayerSnapshot {
                hp = 10, maxHp = 100, hpPercent = 0.1f, currentRoom = "Dark Web Chamber", isInCombat = false
            };

            string fullPrompt = PromptBuilder.Build("You are a cynical recorder.", snapshot, summaryData, compressedEvents);
            Debug.Log("<color=yellow>Behavioral Prompt:</color>\n" + fullPrompt);
        }
    }
}
