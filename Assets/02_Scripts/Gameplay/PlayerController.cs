using UnityEngine;
using UnityEngine.InputSystem;
using AI.Analytics;
using System.Collections.Generic;

namespace AI.Gameplay
{
    public class PlayerController : MonoBehaviour
    {
        public float moveSpeed = 5f;
        public float dodgeForce = 10f;
        public float attackRange = 1.5f;
        public int attackDamage = 10;

        private Rigidbody2D rb;
        private Vector2 moveInput;
        private float lastDodgeTime;
        public float dodgeCooldown = 1f;

        private string currentRoomID = "Starting_Room";

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            // New Input System direct polling
            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                moveInput.x = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
                moveInput.y = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);

                if (keyboard.spaceKey.wasPressedThisFrame && Time.time > lastDodgeTime + dodgeCooldown)
                {
                    Dodge();
                }
            }

            var mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                Attack();
            }

            // Track movement for analytics
            if (RunRecorder.Instance != null)
            {
                RunRecorder.Instance.TrackMovement(transform.position, currentRoomID);
            }
        }

        private void FixedUpdate()
        {
            rb.linearVelocity = moveInput.normalized * moveSpeed;
        }

        private void Dodge()
        {
            rb.AddForce(moveInput.normalized * dodgeForce, ForceMode2D.Impulse);
            lastDodgeTime = Time.time;
            
            EventBus.Publish(new GameEvent(AI.Analytics.EventType.DodgedAttack, "Player performed a dodge"));
            
            // If in low HP, might be a PanicEscape
            var health = GetComponent<HealthSystem>();
            if (health != null && (float)health.currentHp / health.maxHp < 0.3f)
            {
                EventBus.Publish(new GameEvent(AI.Analytics.EventType.PanicEscape, "Player panic dodged with low HP"));
            }
        }

        private void Attack()
        {
            EventBus.Publish(new GameEvent(AI.Analytics.EventType.SkillUsed, "Player performed Basic Attack", 0, 
                new Dictionary<string, string> { { "SkillID", "Basic_Attack" } }));

            // Spherecast or overlap for combat
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRange);
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Enemy"))
                {
                    var enemyHealth = hit.GetComponent<HealthSystem>();
                    if (enemyHealth != null)
                    {
                        enemyHealth.TakeDamage(attackDamage, "Player");
                    }
                }
            }
        }

        public void SetRoom(string roomID)
        {
            currentRoomID = roomID;
            EventBus.Publish(new GameEvent(AI.Analytics.EventType.RoomEntered, $"Entered {roomID}", 0, 
                new Dictionary<string, string> { { "RoomID", roomID } }));
        }
    }
}
