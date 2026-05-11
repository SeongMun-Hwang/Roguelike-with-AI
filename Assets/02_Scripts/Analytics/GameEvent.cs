using System;
using System.Collections.Generic;
using UnityEngine;

namespace AI.Analytics
{
    public enum EventType
    {
        // Global/Lifecycle
        BossDefeated, PlayerDied, RoomCleared, NPCInteraction, SafeRoomEntered,
        
        // Movement & Exploration
        PlayerMovedArea, RoomEntered, PanicEscape, LongStayInArea, DangerZoneApproach,
        
        // Combat
        CombatStarted, CombatEnded, EnemyEncountered, EnemyKilled, DamageTaken, 
        Healed, SkillUsed, DodgedAttack, CriticalHit, TrapTriggered,
        
        // Abstract/Compressed
        RepeatedAction
    }

    [Serializable]
    public struct GameEvent
    {
        public EventType type;
        public string description;
        public float runTime;
        public int frameCount;
        public float value;
        public List<MetadataEntry> metadata; // Changed to List for Unity Serialization support

        public GameEvent(EventType type, string description, float value = 0, Dictionary<string, string> meta = null)
        {
            this.type = type;
            this.description = description;
            this.runTime = RunRecorder.Instance != null ? Time.time - RunRecorder.Instance.RunStartTime : Time.time;
            this.frameCount = Time.frameCount;
            this.value = value;
            this.metadata = new List<MetadataEntry>();
            if (meta != null)
            {
                foreach (var kvp in meta)
                {
                    this.metadata.Add(new MetadataEntry { key = kvp.Key, value = kvp.Value });
                }
            }
        }

        public string GetMetadata(string key)
        {
            return metadata?.Find(m => m.key == key).value;
        }
    }

    [Serializable]
    public struct MetadataEntry
    {
        public string key;
        public string value;
    }

    [Serializable]
    public class EnemyIndividualStats
    {
        public string enemyID;
        public int killCount;
        public int deathCountAgainst;
        public float totalDamageTaken;
        public int encounterCount;
        public float avgCombatDuration;
        
        public int healCountDuringEncounter;
        public int dodgeCountDuringEncounter;
        public int panicEscapeCount;
        public int combatEscapeCount;

        public float FearScore
        {
            get
            {
                if (encounterCount == 0) return 0;
                float score = (healCountDuringEncounter * 1.5f) + 
                              (panicEscapeCount * 2.0f) + 
                              (combatEscapeCount * 1.0f) + 
                              (dodgeCountDuringEncounter * 0.2f);
                if (killCount > deathCountAgainst + 1) score *= 0.5f;
                return score / encounterCount;
            }
        }
    }

    [Serializable]
    public struct PlayerSnapshot
    {
        public int hp;
        public int maxHp;
        public float hpPercent;
        public string weapon;
        public int floor;
        public int gold;
        public string currentRoom;
        public bool isInCombat;
        public int nearbyEnemies;
    }

    public static class EventBus
    {
        public static event Action<GameEvent> OnEventTriggered;
        public static void Publish(GameEvent gameEvent) => OnEventTriggered?.Invoke(gameEvent);
    }
}
