using System.Collections.Generic;
using UnityEngine;
using LandSword.CoreGame.Player;

namespace LandSword.CoreGame.Enemy
{
    /// <summary>
    /// Handles spawning enemies randomly in a circular radius around the player.
    /// </summary>
    public class EnemySpawner : MonoBehaviour
    {
        [Header("Spawn Settings")]
        [SerializeField] private GameObject _enemyPrefab;
        [SerializeField] private float _minSpawnRadius = 8f;
        [SerializeField] private float _maxSpawnRadius = 15f;
        [SerializeField] private float _spawnInterval = 3f;
        [SerializeField] private int _maxEnemies = 10;
        
        [Header("Collision Check")]
        [SerializeField] private LayerMask _obstacleLayerMask;
        [SerializeField] private float _obstacleCheckRadius = 0.5f;

        private Transform _playerTransform;
        private float _spawnTimer;
        private readonly List<GameObject> _spawnedEnemies = new List<GameObject>();

        /// <summary>
        /// Gets the current count of active enemies spawned by this spawner.
        /// </summary>
        public int ActiveEnemyCount => _spawnedEnemies.Count;

        /// <summary>
        /// Finds the player transform and initializes the spawn timer.
        /// </summary>
        private void Start()
        {
            PlayerEntity player = FindFirstObjectByType<PlayerEntity>();
            if (player != null)
            {
                _playerTransform = player.transform;
            }
            else
            {
                Debug.LogError("Player not found! EnemySpawner cannot function.");
                enabled = false;
                return;
            }

            _spawnTimer = _spawnInterval;
        }

        /// <summary>
        /// Handles the spawn timer and triggers enemy spawning at regular intervals.
        /// </summary>
        private void Update()
        {
            if (_playerTransform == null) return;

            // Clean up the list by removing destroyed enemies
            _spawnedEnemies.RemoveAll(enemy => enemy == null);

            _spawnTimer -= Time.deltaTime;
            if (_spawnTimer <= 0f && _spawnedEnemies.Count < _maxEnemies)
            {
                SpawnEnemy();
                _spawnTimer = _spawnInterval;
            }
        }

        /// <summary>
        /// Calculates a random position in the allowed radius and spawns an enemy if the position is clear.
        /// </summary>
        private void SpawnEnemy()
        {
            // Calculate a random angle and distance to get a perfect circular distribution
            float randomAngle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            float randomDistance = Random.Range(_minSpawnRadius, _maxSpawnRadius);
            
            Vector2 spawnOffset = new Vector2(Mathf.Cos(randomAngle), Mathf.Sin(randomAngle)) * randomDistance;
            Vector3 spawnPosition = _playerTransform.position + (Vector3)spawnOffset;

            // Ensure the spawn point does not overlap with obstacles (walls)
            if (Physics2D.OverlapCircle(spawnPosition, _obstacleCheckRadius, _obstacleLayerMask) != null)
            {
                return; // Skip spawning this time to avoid spawning inside walls
            }

            GameObject newEnemy = Instantiate(_enemyPrefab, spawnPosition, Quaternion.identity);
            _spawnedEnemies.Add(newEnemy);
        }

        /// <summary>
        /// Draws the minimum and maximum spawn radius in the editor for easier tuning.
        /// </summary>
        private void OnDrawGizmosSelected()
        {
            if (_playerTransform == null)
            {
                // Fallback for visualizing before the game starts
                PlayerEntity player = FindFirstObjectByType<PlayerEntity>();
                if (player != null) _playerTransform = player.transform;
                else return;
            }

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(_playerTransform.position, _minSpawnRadius);
            
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(_playerTransform.position, _maxSpawnRadius);
        }
    }
}