using UnityEngine;
using UnityEngine.Events;

namespace TheQuietMachine.Dungeon
{
    public class DungeonRoom : MonoBehaviour
    {
        [Header("Room Config")]
        [SerializeField] string roomName;
        [SerializeField] Transform playerSpawnPoint;
        [SerializeField] Transform[] enemySpawnPoints;

        [Header("Door Triggers")]
        [SerializeField] DoorTrigger entryDoor;
        [SerializeField] DoorTrigger exitDoor;

        [Header("Events")]
        public UnityEvent OnRoomEntered;
        public UnityEvent OnRoomCleared;

        int m_EnemyCount;
        bool m_IsCleared;

        public string RoomName => roomName;
        public Transform SpawnPoint => playerSpawnPoint;
        public bool IsCleared => m_IsCleared;

        public void RegisterEnemy()
        {
            m_EnemyCount++;
        }

        public void OnEnemyDefeated()
        {
            m_EnemyCount--;
            if (m_EnemyCount <= 0 && !m_IsCleared)
            {
                m_IsCleared = true;
                OnRoomCleared?.Invoke();
                if (exitDoor != null) exitDoor.Unlock();
            }
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                OnRoomEntered?.Invoke();
            }
        }
    }

    public class DoorTrigger : MonoBehaviour
    {
        [SerializeField] GameObject doorVisual;
        [SerializeField] Collider doorBlocker;
        bool m_IsLocked = true;

        public void Lock()
        {
            m_IsLocked = true;
            if (doorVisual != null) doorVisual.SetActive(true);
            if (doorBlocker != null) doorBlocker.enabled = true;
        }

        public void Unlock()
        {
            m_IsLocked = false;
            if (doorVisual != null) doorVisual.SetActive(false);
            if (doorBlocker != null) doorBlocker.enabled = false;
        }

        void OnTriggerEnter(Collider other)
        {
            if (!m_IsLocked && other.CompareTag("Player"))
            {
                Unlock();
            }
        }
    }
}
