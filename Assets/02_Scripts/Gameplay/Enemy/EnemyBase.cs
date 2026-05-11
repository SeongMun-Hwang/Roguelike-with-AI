using UnityEngine;
using AI.Analytics;
using System.Collections.Generic;

namespace AI.Gameplay.Enemy
{
    public abstract class EnemyBase : MonoBehaviour
    {
        public string enemyTypeID;
        public float detectionRange = 10f;
        public float attackRange = 2f;
        public float moveSpeed = 3f;
        public int damage = 5;

        protected Transform player;
        protected bool isPlayerDetected;
        protected bool isInCombat;

        protected virtual void Start()
        {
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
        }

        protected virtual void Update()
        {
            if (player == null) return;

            float dist = Vector3.Distance(transform.position, player.position);
            
            if (dist < detectionRange && !isPlayerDetected)
            {
                OnPlayerDetected();
            }
            else if (dist > detectionRange && isPlayerDetected)
            {
                OnPlayerLost();
            }

            if (isPlayerDetected)
            {
                Behavior();
            }
        }

        protected virtual void OnPlayerDetected()
        {
            isPlayerDetected = true;
            EventBus.Publish(new GameEvent(AI.Analytics.EventType.EnemyEncountered, $"Encountered {enemyTypeID}", 0, 
                new Dictionary<string, string> { { "EnemyID", enemyTypeID } }));
            
            EventBus.Publish(new GameEvent(AI.Analytics.EventType.CombatStarted, $"Started combat with {enemyTypeID}", 0, 
                new Dictionary<string, string> { { "EnemyID", enemyTypeID } }));
        }

        protected virtual void OnPlayerLost()
        {
            isPlayerDetected = false;
            EventBus.Publish(new GameEvent(AI.Analytics.EventType.CombatEnded, $"Lost sight of {enemyTypeID}", 0, 
                new Dictionary<string, string> { { "EnemyID", enemyTypeID } }));
        }

        protected abstract void Behavior();
    }

    public class ChargerEnemy : EnemyBase
    {
        protected override void Behavior()
        {
            transform.position = Vector3.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, player.position) < attackRange)
            {
                player.GetComponent<HealthSystem>()?.TakeDamage(damage, enemyTypeID);
            }
        }
    }

    public class RangedEnemy : EnemyBase
    {
        public float preferredDistance = 7f;
        protected override void Behavior()
        {
            float dist = Vector3.Distance(transform.position, player.position);
            if (dist < preferredDistance - 1f)
            {
                transform.position = Vector3.MoveTowards(transform.position, player.position, -moveSpeed * Time.deltaTime);
            }
            else if (dist > preferredDistance + 1f)
            {
                transform.position = Vector3.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
            }
            // Shoot logic would go here
        }
    }

    public class PoisonEnemy : EnemyBase
    {
        protected override void Behavior()
        {
            transform.position = Vector3.MoveTowards(transform.position, player.position, moveSpeed * 0.5f * Time.deltaTime);
            // Drop poison cloud logic
        }
    }

    public class StalkerEnemy : EnemyBase
    {
        protected override void Behavior()
        {
            // Only moves when player isn't looking, or moves very fast in bursts
            transform.position = Vector3.MoveTowards(transform.position, player.position, moveSpeed * 1.5f * Time.deltaTime);
        }
    }
}
