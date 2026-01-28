using UnityEngine;

namespace Player
{
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement Settings")]
        public float moveSpeed = 5f;
        public float energyConsumptionRate = 1f; // Energy consumed per second
        
        [Header("Components")]
        private Rigidbody2D rb;
        private Animator animator;
        private PlayerStats playerStats;
        
        private Vector2 movement;
        private bool isMoving = false;
        
        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
            playerStats = GetComponent<PlayerStats>();
        }
        
        void Update()
        {
            // Get input from keyboard or touch
            movement.x = Input.GetAxisRaw("Horizontal");
            movement.y = Input.GetAxisRaw("Vertical");
            
            // Normalize movement to prevent faster diagonal movement
            movement = movement.normalized;
            
            // Check if player is moving
            isMoving = movement.magnitude > 0.1f;
            
            // Update animator
            if (animator)
            {
                animator.SetBool("IsMoving", isMoving);
                animator.SetFloat("Horizontal", movement.x);
                animator.SetFloat("Vertical", movement.y);
            }
        }
        
        void FixedUpdate()
        {
            // Move the player
            rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
            
            // Consume energy if moving
            if (isMoving && playerStats)
            {
                playerStats.ConsumeEnergy(energyConsumptionRate * Time.fixedDeltaTime);
            }
        }
        
        // Method to teleport player to specific location (for zone transitions)
        public void TeleportToPosition(Vector3 position)
        {
            transform.position = position;
        }
        
        // Get current movement direction (for interactions)
        public Vector2 GetMovementDirection()
        {
            return movement.normalized;
        }
        
        public bool IsMoving()
        {
            return isMoving;
        }
    }
}