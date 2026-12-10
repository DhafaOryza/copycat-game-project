// using System.Collections.Generic;
// using UnityEngine;

// public class EnemyTurnTester : MonoBehaviour
// {
//     [Header("Dependencies")]
//     [SerializeField] private PlayerMovement playerMovement;

//     [Header("Active Enemies in Scene")]
//     [Tooltip("Daftar Enemy yang akan mengambil giliran secara bergantian.")]
//     [SerializeField] private List<EnemyAIController> enemies = new List<EnemyAIController>();

//     private void OnEnable()
//     {
//         if (playerMovement != null)
//         {
//             playerMovement.OnPlayerMoved += HandlePlayerMoved;
//         }
//     }

//     private void OnDisable()
//     {
//         if (playerMovement != null)
//         {
//             playerMovement.OnPlayerMoved -= HandlePlayerMoved;
//         }
//     }

//     /// <summary>
//     /// Dipicu HANYA ketika Player berhasil berpindah petak.
//     /// </summary>
//     private void HandlePlayerMoved(GridCoordinate previousCoordinate, GridCoordinate newCoordinate)
//     {
//         ExecuteEnemyTurns(newCoordinate);
//     }

//     /// <summary>
//     /// Menjalankan giliran untuk seluruh musuh yang aktif secara sekuensial.
//     /// </summary>
//     private void ExecuteEnemyTurns(GridCoordinate playerTargetCoordinate)
//     {
//         // Loop sekuensial memastikan Enemy A selesai melangkah dan memperbarui 
//         // OccupancyManager sebelum Enemy B mulai berpikir (mencegah tabrakan petak).
//         for (int i = 0; i < enemies.Count; i++)
//         {
//             EnemyAIController enemy = enemies[i];

//             if (enemy == null) continue;

//             // Jangan jalankan giliran jika GameObject nonaktif
//             if (!enemy.gameObject.activeInHierarchy) continue;

//             // Jangan jalankan jika enemy sudah mati
//             EnemyBaseEntity baseEntity = enemy.GetComponent<EnemyBaseEntity>();
//             if (baseEntity != null && baseEntity.IsDead) continue;

//             // Eksekusi 1 giliran untuk Enemy ini
//             enemy.TakeTurn(playerTargetCoordinate);
//         }
//     }

//     /// <summary>
//     /// Helper publik jika ingin mendaftarkan enemy secara dinamis di masa depan.
//     /// </summary>
//     public void RegisterEnemy(EnemyAIController enemy)
//     {
//         if (enemy != null && !enemies.Contains(enemy))
//         {
//             enemies.Add(enemy);
//         }
//     }

//     /// <summary>
//     /// Helper publik untuk menghapus enemy dari antrean giliran.
//     /// </summary>
//     public void UnregisterEnemy(EnemyAIController enemy)
//     {
//         if (enemy != null)
//         {
//             enemies.Remove(enemy);
//         }
//     }
// }