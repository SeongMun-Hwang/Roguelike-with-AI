using UnityEngine;
using AI.Analytics;
using System.Collections.Generic;

namespace AI.Gameplay
{
    public class HealthSystem : MonoBehaviour
    {
        public int maxHp = 100;
        public int currentHp;
        public bool isPlayer;
        public string entityID;

        private void Start()
        {
            currentHp = maxHp;
        }

        public void TakeDamage(int amount, string sourceID)
        {
            currentHp -= amount;
            
            var meta = new Dictionary<string, string> { 
                { "EnemyID", sourceID }, 
                { "HPPercent", ((float)currentHp/maxHp).ToString("F2") } 
            };
            
            if (isPlayer)
            {
                EventBus.Publish(new GameEvent(AI.Analytics.EventType.DamageTaken, $"Player took {amount} damage from {sourceID}", amount, meta));
                if (currentHp <= 0)
                {
                    EventBus.Publish(new GameEvent(AI.Analytics.EventType.PlayerDied, $"Player killed by {sourceID}", 0, meta));
                }
            }
            else
            {
                // For enemies, we record when they are killed
                if (currentHp <= 0)
                {
                    EventBus.Publish(new GameEvent(AI.Analytics.EventType.EnemyKilled, $"Killed {entityID}", 0, new Dictionary<string, string> { { "EnemyID", entityID } }));
                }
            }
        }

        public void Heal(int amount)
        {
            float prevPercent = (float)currentHp / maxHp;
            currentHp = Mathf.Min(currentHp + amount, maxHp);
            
            if (isPlayer)
            {
                var meta = new Dictionary<string, string> { { "HPPercent", prevPercent.ToString("F2") } };
                EventBus.Publish(new GameEvent(AI.Analytics.EventType.Healed, $"Player healed {amount}", amount, meta));
            }
        }
    }
}
